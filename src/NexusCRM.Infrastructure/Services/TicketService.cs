using Microsoft.EntityFrameworkCore;
using NexusCRM.Application.Common.Interfaces;
using NexusCRM.Application.Common.Models;
using NexusCRM.Domain.Entities;
using NexusCRM.Domain.Enums;
using NexusCRM.Infrastructure.Persistence;

namespace NexusCRM.Infrastructure.Services;

public class TicketService(NexusCrmDbContext db, ITenantProvider tenantProvider) : ITicketService
{
    public async Task<PagedResult<TicketDto>> GetPagedAsync(string? search, TicketStatus? status, int page, int pageSize, CancellationToken ct = default)
    {
        IQueryable<Ticket> query = db.Tickets.AsNoTracking().Include(t => t.Customer);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(t => t.Subject.ToLower().Contains(term) || t.TicketNumber.ToLower().Contains(term));
        }

        if (status.HasValue) query = query.Where(t => t.Status == status.Value);

        var total = await query.CountAsync(ct);
        var items = await query.OrderByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(t => new TicketDto
            {
                Id = t.Id,
                TicketNumber = t.TicketNumber,
                CustomerName = t.Customer != null ? t.Customer.Name : "-",
                Subject = t.Subject,
                Status = t.Status,
                Priority = t.Priority,
                CreatedAt = t.CreatedAt
            }).ToListAsync(ct);

        return new PagedResult<TicketDto> { Items = items, TotalCount = total, Page = page, PageSize = pageSize };
    }

    public async Task<TicketDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var t = await db.Tickets.AsNoTracking()
            .Include(x => x.Customer)
            .Include(x => x.Comments)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (t == null) return null;

        var userIds = t.Comments.Select(c => c.AuthorUserId).Distinct().ToList();
        var users = await db.Users.Where(u => userIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id, u => u.FullName, ct);

        return new TicketDto
        {
            Id = t.Id,
            TicketNumber = t.TicketNumber,
            CustomerName = t.Customer?.Name ?? "-",
            Subject = t.Subject,
            Description = t.Description,
            Status = t.Status,
            Priority = t.Priority,
            CreatedAt = t.CreatedAt,
            Comments = t.Comments.OrderBy(c => c.CreatedAt).Select(c => new TicketCommentDto
            {
                Id = c.Id,
                AuthorName = users.TryGetValue(c.AuthorUserId, out var name) ? name : "User",
                Body = c.Body,
                IsInternal = c.IsInternal,
                CreatedAt = c.CreatedAt
            }).ToList()
        };
    }

    public async Task<Guid> CreateAsync(CreateTicketDto dto, CancellationToken ct = default)
    {
        var companyId = tenantProvider.GetCompanyId() ?? throw new InvalidOperationException("Butuh Company Context.");
        
        var count = await db.Tickets.CountAsync(t => t.CompanyId == companyId, ct);
        var number = $"TKT-{DateTime.UtcNow:yyyyMM}-{(count + 1):D4}";

        var ticket = new Ticket
        {
            CompanyId = companyId,
            CustomerId = dto.CustomerId,
            TicketNumber = number,
            Subject = dto.Subject,
            Description = dto.Description,
            Priority = dto.Priority,
            Status = TicketStatus.Open,
            AssignedToUserId = tenantProvider.GetUserId()
        };

        db.Tickets.Add(ticket);
        await db.SaveChangesAsync(ct);
        return ticket.Id;
    }

    public async Task AddCommentAsync(Guid ticketId, string body, bool isInternal, CancellationToken ct = default)
    {
        var userId = tenantProvider.GetUserId() ?? throw new InvalidOperationException("Butuh User Context.");
        var ticket = await db.Tickets.FirstOrDefaultAsync(t => t.Id == ticketId, ct) ?? throw new KeyNotFoundException();
        
        // Jika tiket statusnya Resolved, buka kembali jadi InProgress saat ada komentar baru
        if (ticket.Status == TicketStatus.Resolved || ticket.Status == TicketStatus.Closed)
            ticket.Status = TicketStatus.InProgress;

        db.TicketComments.Add(new TicketComment
        {
            TicketId = ticketId,
            AuthorUserId = userId,
            Body = body,
            IsInternal = isInternal
        });

        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateStatusAsync(Guid id, TicketStatus status, CancellationToken ct = default)
    {
        var ticket = await db.Tickets.FirstOrDefaultAsync(x => x.Id == id, ct) ?? throw new KeyNotFoundException();
        ticket.Status = status;
        
        if (status == TicketStatus.Resolved) ticket.ResolvedAt = DateTime.UtcNow;
        if (status == TicketStatus.Closed) ticket.ClosedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);
    }
}