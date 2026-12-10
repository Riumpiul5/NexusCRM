using Microsoft.EntityFrameworkCore;
using NexusCRM.Application.Common.Interfaces;
using NexusCRM.Application.Common.Models;
using NexusCRM.Domain.Enums;
using NexusCRM.Infrastructure.Persistence;

namespace NexusCRM.Infrastructure.Services;

public class ReportService(NexusCrmDbContext db, ITenantProvider tenantProvider) : IReportService
{
    public async Task<List<SalesReportDto>> GetSalesPerformanceAsync(CancellationToken ct = default)
    {
        var companyId = tenantProvider.GetCompanyId() ?? throw new InvalidOperationException("Butuh Company Context.");

        // Ambil semua user (Sales/Manager) di company ini
        var users = await db.Users
            .Where(u => u.CompanyId == companyId)
            .ToListAsync(ct);

        var reports = new List<SalesReportDto>();

        foreach (var user in users)
        {
            var leadsCount = await db.Leads.CountAsync(l => l.OwnerUserId == user.Id, ct);
            
            var opps = await db.Opportunities
                .Where(o => o.OwnerUserId == user.Id)
                .ToListAsync(ct);

            var won = opps.Where(o => o.Status == OpportunityStatus.Won).ToList();
            var open = opps.Where(o => o.Status == OpportunityStatus.Open).ToList();

            reports.Add(new SalesReportDto
            {
                SalesName = user.FullName,
                TotalLeads = leadsCount,
                OpenPipelineValue = open.Sum(o => o.Amount),
                WonDealsCount = won.Count,
                WonRevenue = won.Sum(o => o.Amount)
            });
        }

        return reports.OrderByDescending(r => r.WonRevenue).ToList();
    }
}