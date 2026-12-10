using NexusCRM.Application.Common.Models;

namespace NexusCRM.Application.Common.Interfaces;

public interface IReportService
{
    Task<List<SalesReportDto>> GetSalesPerformanceAsync(CancellationToken ct = default);
}