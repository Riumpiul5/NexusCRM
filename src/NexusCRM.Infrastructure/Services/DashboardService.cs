using Microsoft.EntityFrameworkCore;
using NexusCRM.Application.Common.Interfaces;
using NexusCRM.Application.Common.Models;
using NexusCRM.Domain.Enums;
using NexusCRM.Infrastructure.Persistence;

namespace NexusCRM.Infrastructure.Services;

public class DashboardService(NexusCrmDbContext db, ITenantProvider tenantProvider) : IDashboardService
{
    public async Task<DashboardDto> GetDashboardDataAsync(int daysPeriod, bool isSalesOnly, CancellationToken ct = default)
    {
        var startDate = DateTime.UtcNow.AddDays(-daysPeriod);
        var userId = tenantProvider.GetUserId();

        // Base Queries (dengan filter role jika Sales)
        var oppQuery = db.Opportunities.AsNoTracking().Where(o => o.CreatedAt >= startDate || o.ClosedAt >= startDate);
        var leadQuery = db.Leads.AsNoTracking().Where(l => l.CreatedAt >= startDate);

        if (isSalesOnly && userId.HasValue)
        {
            oppQuery = oppQuery.Where(o => o.OwnerUserId == userId);
            leadQuery = leadQuery.Where(l => l.OwnerUserId == userId);
        }

        var dto = new DashboardDto();

        // 1. KPI
        var wonOpps = await oppQuery.Where(o => o.Status == OpportunityStatus.Won).ToListAsync(ct);
        var lostOpps = await oppQuery.Where(o => o.Status == OpportunityStatus.Lost).ToListAsync(ct);
        var openOpps = await oppQuery.Where(o => o.Status == OpportunityStatus.Open).ToListAsync(ct);

        dto.Kpi.TotalRevenue = wonOpps.Sum(o => o.Amount);
        dto.Kpi.PipelineValue = openOpps.Sum(o => o.Amount);
        dto.Kpi.TotalLeads = await leadQuery.CountAsync(ct);
        
        var totalClosed = wonOpps.Count + lostOpps.Count;
        dto.Kpi.WinRatePercent = totalClosed > 0 ? Math.Round((decimal)wonOpps.Count / totalClosed * 100, 1) : 0;

        // 2. Revenue Trend (Group by Month)
        // Ambil data won dalam 6 bulan terakhir terlepas dari filter daysPeriod untuk konteks tren
        var sixMonthsAgo = DateTime.UtcNow.AddMonths(-5);
        var trendQuery = db.Opportunities.AsNoTracking()
            .Where(o => o.Status == OpportunityStatus.Won && o.ClosedAt >= sixMonthsAgo);
        
        if (isSalesOnly && userId.HasValue) trendQuery = trendQuery.Where(o => o.OwnerUserId == userId);

        var revenueData = await trendQuery
            .GroupBy(o => new { o.ClosedAt!.Value.Year, o.ClosedAt!.Value.Month })
            .Select(g => new { g.Key.Year, g.Key.Month, Total = g.Sum(o => o.Amount) })
            .ToListAsync(ct);

        for (int i = 5; i >= 0; i--)
        {
            var date = DateTime.UtcNow.AddMonths(-i);
            var data = revenueData.FirstOrDefault(x => x.Year == date.Year && x.Month == date.Month);
            dto.RevenueTrend.Add(new ChartDataDto
            {
                Label = date.ToString("MMM yyyy"),
                Value = data?.Total ?? 0
            });
        }

        // 3. Pipeline Value per Stage
        var stages = await db.PipelineStages.AsNoTracking().OrderBy(s => s.Order).ToListAsync(ct);
        var pipelineData = openOpps
            .GroupBy(o => o.PipelineStageId)
            .Select(g => new { StageId = g.Key, Total = g.Sum(o => o.Amount) })
            .ToList();

        foreach (var stage in stages)
        {
            var data = pipelineData.FirstOrDefault(x => x.StageId == stage.Id);
            dto.PipelineValue.Add(new ChartDataDto { Label = stage.Name, Value = data?.Total ?? 0 });
        }

        // 4. Leads by Source
        var leadsData = await leadQuery
            .Include(l => l.LeadSource)
            .GroupBy(l => l.LeadSource != null ? l.LeadSource.Name : "Unknown")
            .Select(g => new { Source = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        dto.LeadsBySource = leadsData.Select(x => new ChartDataDto { Label = x.Source, Value = x.Count }).ToList();

        return dto;
    }
}