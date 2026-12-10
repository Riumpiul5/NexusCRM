using Microsoft.EntityFrameworkCore;
using NexusCRM.Application.Common.Interfaces;
using NexusCRM.Application.Common.Models;
using NexusCRM.Domain.Entities;
using NexusCRM.Domain.Enums;
using NexusCRM.Infrastructure.Persistence;

namespace NexusCRM.Infrastructure.Services;

public class LeadService(NexusCrmDbContext db, ITenantProvider tenantProvider) : ILeadService
{
    public async Task<PagedResult<LeadDto>> GetPagedAsync(string? search, LeadStatus? status, int page, int pageSize, CancellationToken ct = default)
    {
        var query = db.Leads.AsNoTracking().Include(l => l.LeadSource).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(l => l.FirstName.ToLower().Contains(term) || 
                                     (l.LastName != null && l.LastName.ToLower().Contains(term)) ||
                                     (l.CompanyName != null && l.CompanyName.ToLower().Contains(term)) ||
                                     (l.Email != null && l.Email.ToLower().Contains(term)));
        }

        if (status.HasValue)
        {
            query = query.Where(l => l.Status == status.Value);
        }

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(l => l.Score)
            .ThenByDescending(l => l.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(l => new LeadDto
            {
                Id = l.Id,
                FullName = l.FirstName + (string.IsNullOrEmpty(l.LastName) ? "" : " " + l.LastName),
                CompanyName = l.CompanyName,
                Email = l.Email,
                Phone = l.Phone,
                Status = l.Status,
                Score = l.Score,
                Rating = l.Rating,
                EstimatedValue = l.EstimatedValue,
                LeadSourceId = l.LeadSourceId,
                LeadSourceName = l.LeadSource != null ? l.LeadSource.Name : null,
                CreatedAt = l.CreatedAt
            })
            .ToListAsync(ct);

        return new PagedResult<LeadDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<LeadDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await db.Leads
            .AsNoTracking()
            .Where(l => l.Id == id)
            .Select(l => new LeadDto
            {
                Id = l.Id,
                FullName = l.FirstName + (string.IsNullOrEmpty(l.LastName) ? "" : " " + l.LastName),
                CompanyName = l.CompanyName,
                Email = l.Email,
                Phone = l.Phone,
                Status = l.Status,
                Score = l.Score,
                Rating = l.Rating,
                EstimatedValue = l.EstimatedValue,
                LeadSourceId = l.LeadSourceId
            })
            .FirstOrDefaultAsync(ct);
    }

    public async Task<Guid> CreateAsync(CreateLeadDto dto, CancellationToken ct = default)
    {
        var companyId = tenantProvider.GetCompanyId() 
            ?? throw new InvalidOperationException("Operasi ini membutuhkan konteks Company.");

        var lead = new Lead
        {
            CompanyId = companyId,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            CompanyName = dto.CompanyName,
            JobTitle = dto.JobTitle,
            Email = dto.Email,
            Phone = dto.Phone,
            LeadSourceId = dto.LeadSourceId,
            EstimatedValue = dto.EstimatedValue,
            Notes = dto.Notes,
            OwnerUserId = tenantProvider.GetUserId()
        };

        CalculateScore(lead);

        db.Leads.Add(lead);
        await db.SaveChangesAsync(ct);
        return lead.Id;
    }

    public async Task UpdateAsync(UpdateLeadDto dto, CancellationToken ct = default)
    {
        var lead = await db.Leads.FirstOrDefaultAsync(l => l.Id == dto.Id, ct)
            ?? throw new KeyNotFoundException("Lead tidak ditemukan.");

        lead.FirstName = dto.FirstName;
        lead.LastName = dto.LastName;
        lead.CompanyName = dto.CompanyName;
        lead.JobTitle = dto.JobTitle;
        lead.Email = dto.Email;
        lead.Phone = dto.Phone;
        lead.LeadSourceId = dto.LeadSourceId;
        lead.EstimatedValue = dto.EstimatedValue;
        lead.Status = dto.Status;
        lead.Notes = dto.Notes;

        CalculateScore(lead);

        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var lead = await db.Leads.FirstOrDefaultAsync(l => l.Id == id, ct)
            ?? throw new KeyNotFoundException("Lead tidak ditemukan.");

        db.Leads.Remove(lead);
        await db.SaveChangesAsync(ct);
    }

    public async Task<List<LeadSourceDto>> GetLeadSourcesAsync(CancellationToken ct = default)
    {
        return await db.LeadSources
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .Select(s => new LeadSourceDto { Id = s.Id, Name = s.Name })
            .ToListAsync(ct);
    }

    /// <summary>
    /// Mengubah Lead menjadi Customer dan Opportunity dalam satu transaksi.
    /// </summary>
    public async Task ConvertToCustomerAsync(Guid leadId, CancellationToken ct = default)
    {
        var companyId = tenantProvider.GetCompanyId() 
            ?? throw new InvalidOperationException("Operasi ini membutuhkan konteks Company.");

        var lead = await db.Leads.FirstOrDefaultAsync(l => l.Id == leadId, ct)
            ?? throw new KeyNotFoundException("Lead tidak ditemukan.");

        if (lead.Status == LeadStatus.Converted)
            throw new InvalidOperationException("Lead ini sudah dikonversi sebelumnya.");

        // Ambil stage pipeline pertama (Prospecting) untuk Opportunity baru
        var firstStage = await db.PipelineStages
            .Where(p => p.CompanyId == companyId)
            .OrderBy(p => p.Order)
            .FirstOrDefaultAsync(ct)
            ?? throw new InvalidOperationException("Pipeline stage belum dikonfigurasi untuk company ini.");

        using var transaction = await db.Database.BeginTransactionAsync(ct);
        try
        {
            // 1. Buat Customer
            var customer = new Customer
            {
                CompanyId = companyId,
                Name = !string.IsNullOrWhiteSpace(lead.CompanyName) ? lead.CompanyName : $"{lead.FirstName} {lead.LastName}".Trim(),
                Email = lead.Email,
                Phone = lead.Phone,
                Status = CustomerStatus.Active,
                OwnerUserId = tenantProvider.GetUserId()
            };
            db.Customers.Add(customer);
            await db.SaveChangesAsync(ct); // Simpan untuk mendapatkan CustomerId

            // 2. Buat Opportunity
            var opportunity = new Opportunity
            {
                CompanyId = companyId,
                CustomerId = customer.Id,
                PipelineStageId = firstStage.Id,
                LeadId = lead.Id,
                Name = $"Peluang dari {customer.Name}",
                Amount = lead.EstimatedValue,
                ExpectedCloseDate = DateTime.UtcNow.AddDays(30), // Default 30 hari
                Status = OpportunityStatus.Open,
                OwnerUserId = tenantProvider.GetUserId()
            };
            db.Opportunities.Add(opportunity);
            await db.SaveChangesAsync(ct);

            // 3. Update Lead
            lead.Status = LeadStatus.Converted;
            lead.ConvertedCustomerId = customer.Id;
            lead.ConvertedOpportunityId = opportunity.Id;
            lead.ConvertedAt = DateTime.UtcNow;
            
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch (Exception)
        {
            await transaction.RollbackAsync(ct);
            throw;
        }
    }

    /// <summary>
    /// Algoritma Penilaian Lead (0-100)
    /// </summary>
    private static void CalculateScore(Lead lead)
    {
        var score = 0;

        // 1. Kelengkapan Data (Max 60)
        if (!string.IsNullOrWhiteSpace(lead.Email)) score += 20;
        if (!string.IsNullOrWhiteSpace(lead.Phone)) score += 20;
        if (!string.IsNullOrWhiteSpace(lead.CompanyName)) score += 20;

        // 2. Nilai Estimasi (Max 40)
        if (lead.EstimatedValue > 50_000_000) score += 40;
        else if (lead.EstimatedValue > 10_000_000) score += 30;
        else if (lead.EstimatedValue > 1_000_000) score += 20;
        else if (lead.EstimatedValue > 0) score += 10;

        lead.Score = Math.Min(score, 100); // Maksimal 100

        // 3. Tentukan Rating
        lead.Rating = lead.Score switch
        {
            >= 80 => LeadRating.Hot,
            >= 50 => LeadRating.Warm,
            _ => LeadRating.Cold
        };
    }
}