using Microsoft.EntityFrameworkCore;
using NexusCRM.Application.Common.Interfaces;
using NexusCRM.Application.Common.Models;
using NexusCRM.Domain.Entities;
using NexusCRM.Domain.Enums;
using NexusCRM.Infrastructure.Persistence;

namespace NexusCRM.Infrastructure.Services;

public class OpportunityService(NexusCrmDbContext db, ITenantProvider tenantProvider) : IOpportunityService
{
    public async Task<List<KanbanColumnDto>> GetKanbanBoardAsync(CancellationToken ct = default)
    {
        // 1. Ambil semua stage yang ada di company ini
        var stages = await db.PipelineStages
            .AsNoTracking()
            .OrderBy(s => s.Order)
            .ToListAsync(ct);

        // 2. Ambil semua opportunity yang statusnya Open
        var opportunities = await db.Opportunities
            .AsNoTracking()
            .Include(o => o.Customer)
            .Where(o => o.Status == OpportunityStatus.Open)
            .Select(o => new OpportunityDto
            {
                Id = o.Id,
                Name = o.Name,
                CustomerId = o.CustomerId,
                CustomerName = o.Customer != null ? o.Customer.Name : "-",
                PipelineStageId = o.PipelineStageId,
                Amount = o.Amount,
                ExpectedCloseDate = o.ExpectedCloseDate,
                Status = o.Status
            })
            .ToListAsync(ct);

        // 3. Gabungkan ke dalam Kolom Kanban
        var board = new List<KanbanColumnDto>();
        foreach (var stage in stages)
        {
            board.Add(new KanbanColumnDto
            {
                StageId = stage.Id,
                StageName = stage.Name,
                Order = stage.Order,
                IsWon = stage.IsWon,
                IsLost = stage.IsLost,
                Opportunities = opportunities.Where(o => o.PipelineStageId == stage.Id).ToList()
            });
        }

        return board;
    }

    public async Task<OpportunityDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await db.Opportunities
            .AsNoTracking()
            .Where(o => o.Id == id)
            .Select(o => new OpportunityDto
            {
                Id = o.Id,
                Name = o.Name,
                CustomerId = o.CustomerId,
                PipelineStageId = o.PipelineStageId,
                Amount = o.Amount,
                ExpectedCloseDate = o.ExpectedCloseDate,
                Status = o.Status
            })
            .FirstOrDefaultAsync(ct);
    }

    public async Task<Guid> CreateAsync(CreateOpportunityDto dto, CancellationToken ct = default)
    {
        var companyId = tenantProvider.GetCompanyId() 
            ?? throw new InvalidOperationException("Operasi ini membutuhkan konteks Company.");

        var opportunity = new Opportunity
        {
            CompanyId = companyId,
            Name = dto.Name,
            CustomerId = dto.CustomerId,
            PipelineStageId = dto.PipelineStageId,
            Amount = dto.Amount,
             ExpectedCloseDate = ConvertToUtc(dto.ExpectedCloseDate),
            Status = OpportunityStatus.Open,
            OwnerUserId = tenantProvider.GetUserId()
        };

        db.Opportunities.Add(opportunity);
        await db.SaveChangesAsync(ct);
        return opportunity.Id;
    }

    public async Task UpdateAsync(UpdateOpportunityDto dto, CancellationToken ct = default)
    {
        var opp = await db.Opportunities.FirstOrDefaultAsync(o => o.Id == dto.Id, ct)
            ?? throw new KeyNotFoundException("Opportunity tidak ditemukan.");

        opp.Name = dto.Name;
        opp.Amount = dto.Amount;
        opp.ExpectedCloseDate = ConvertToUtc(dto.ExpectedCloseDate);

        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateStageAsync(Guid opportunityId, Guid newStageId, CancellationToken ct = default)
    {
        var opp = await db.Opportunities.FirstOrDefaultAsync(o => o.Id == opportunityId, ct)
            ?? throw new KeyNotFoundException("Opportunity tidak ditemukan.");

        var stage = await db.PipelineStages.FirstOrDefaultAsync(s => s.Id == newStageId, ct)
            ?? throw new KeyNotFoundException("Stage tidak ditemukan.");

        opp.PipelineStageId = newStageId;

        // Logika otomatis jika stage baru adalah Won atau Lost
        if (stage.IsWon)
        {
            opp.Status = OpportunityStatus.Won;
            opp.ClosedAt = DateTime.UtcNow;
        }
        else if (stage.IsLost)
        {
            opp.Status = OpportunityStatus.Lost;
            opp.ClosedAt = DateTime.UtcNow;
        }
        else
        {
            opp.Status = OpportunityStatus.Open;
            opp.ClosedAt = null;
        }

        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var opp = await db.Opportunities.FirstOrDefaultAsync(o => o.Id == id, ct)
            ?? throw new KeyNotFoundException("Opportunity tidak ditemukan.");

        db.Opportunities.Remove(opp);
        await db.SaveChangesAsync(ct);
    }

    private static DateTime? ConvertToUtc(DateTime? dateTime)
    {
        if (!dateTime.HasValue) return null;
        
        // Jika Unspecified, anggap sebagai waktu UTC (karena input date dari browser tidak membawa timezone)
        if (dateTime.Value.Kind == DateTimeKind.Unspecified)
        {
            return DateTime.SpecifyKind(dateTime.Value, DateTimeKind.Utc);
        }
        
        // Jika Local, konversi ke UTC
        if (dateTime.Value.Kind == DateTimeKind.Local)
        {
            return dateTime.Value.ToUniversalTime();
        }

        return dateTime.Value;
    }

}