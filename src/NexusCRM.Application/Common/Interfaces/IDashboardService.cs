using NexusCRM.Application.Common.Models;

namespace NexusCRM.Application.Common.Interfaces;

public interface IDashboardService
{
    Task<DashboardDto> GetDashboardDataAsync(int daysPeriod, bool isSalesOnly, CancellationToken ct = default);
}