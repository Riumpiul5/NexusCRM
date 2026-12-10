using Microsoft.EntityFrameworkCore;
using NexusCRM.Application.Common.Interfaces;
using NexusCRM.Application.Common.Models;
using NexusCRM.Domain.Entities;
using NexusCRM.Domain.Enums;
using NexusCRM.Infrastructure.Persistence;

namespace NexusCRM.Infrastructure.Services;

public class QuotationService(NexusCrmDbContext db, ITenantProvider tenantProvider) : IQuotationService
{
    public async Task<PagedResult<QuotationDto>> GetPagedAsync(string? search, int page, int pageSize, CancellationToken ct = default)
    {
        IQueryable<Quotation> query = db.Quotations.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(q => q.QuotationNumber.ToLower().Contains(term) ||
                                     (q.Customer != null && q.Customer.Name.ToLower().Contains(term)));
        }

        query = query.Include(q => q.Customer);

        var total = await query.CountAsync(ct);
        var items = await query.OrderByDescending(q => q.CreatedAt)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(q => new QuotationDto
            {
                Id = q.Id,
                QuotationNumber = q.QuotationNumber,
                CustomerName = q.Customer != null ? q.Customer.Name : "-",
                IssueDate = q.IssueDate,
                ValidUntil = q.ValidUntil,
                TotalAmount = q.TotalAmount,
                Status = q.Status
            }).ToListAsync(ct);

        return new PagedResult<QuotationDto> { Items = items, TotalCount = total, Page = page, PageSize = pageSize };
    }

    public async Task<QuotationDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var q = await db.Quotations.AsNoTracking()
            .Include(x => x.Customer)
            .Include(x => x.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (q == null) return null;

        return new QuotationDto
        {
            Id = q.Id,
            QuotationNumber = q.QuotationNumber,
            CustomerName = q.Customer?.Name ?? "-",
            IssueDate = q.IssueDate,
            ValidUntil = q.ValidUntil,
            TotalAmount = q.TotalAmount,
            Status = q.Status,
            Items = q.Items.Select(i => new QuotationItemDto
            {
                Id = i.Id,
                ProductName = i.Product?.Name ?? i.Description,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                DiscountPercent = i.DiscountPercent,
                TaxRate = i.TaxRate,
                LineTotal = i.LineTotal
            }).ToList()
        };
    }

    public async Task<Guid> CreateAsync(CreateQuotationDto dto, CancellationToken ct = default)
    {
        var companyId = tenantProvider.GetCompanyId() ?? throw new InvalidOperationException("Butuh Company Context.");
        
        // 1. Generate Nomor Quotation: QUO-YYYYMM-XXXX
        var count = await db.Quotations.CountAsync(q => q.CompanyId == companyId, ct);
        var number = $"QUO-{DateTime.UtcNow:yyyyMM}-{(count + 1):D4}";

        // 2. Inisialisasi Header
        var quotation = new Quotation
        {
             
            CompanyId = companyId,
            CustomerId = dto.CustomerId,
            CreatedByUserId = tenantProvider.GetUserId() ?? throw new InvalidOperationException("User context is required."),
            QuotationNumber = number,
            IssueDate = DateTime.UtcNow,
            ValidUntil = dto.ValidUntil,
            Notes = dto.Notes,
            Status = QuotationStatus.Draft
        };

        // 3. Kalkulasi Server-Side (Mencegah manipulasi client)
        decimal subTotal = 0;
        decimal taxTotal = 0;

        foreach (var itemDto in dto.Items)
        {
            var lineGross = itemDto.Quantity * itemDto.UnitPrice;
            var lineDiscount = lineGross * (itemDto.DiscountPercent / 100);
            var lineNet = lineGross - lineDiscount;
            var lineTax = lineNet * (itemDto.TaxRate / 100);
            var lineTotal = lineNet + lineTax;

            quotation.Items.Add(new QuotationItem
            {
                ProductId = itemDto.ProductId,
                Description = "Produk Item",
                Quantity = itemDto.Quantity,
                UnitPrice = itemDto.UnitPrice,
                DiscountPercent = itemDto.DiscountPercent,
                TaxRate = itemDto.TaxRate,
                LineTotal = lineTotal
            });

            subTotal += lineGross;
            taxTotal += lineTax;
        }

        quotation.Subtotal = subTotal;
        quotation.DiscountAmount = dto.GlobalDiscountAmount;
        quotation.TaxAmount = taxTotal;
        quotation.TotalAmount = (subTotal - dto.GlobalDiscountAmount) + taxTotal;

        db.Quotations.Add(quotation);
        await db.SaveChangesAsync(ct);
        return quotation.Id;
    }

    public async Task UpdateStatusAsync(Guid id, QuotationStatus status, CancellationToken ct = default)
    {
        var q = await db.Quotations.FirstOrDefaultAsync(x => x.Id == id, ct) ?? throw new KeyNotFoundException();
        q.Status = status;
        await db.SaveChangesAsync(ct);
    }
}