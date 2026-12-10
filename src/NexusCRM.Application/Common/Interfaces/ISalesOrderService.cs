using NexusCRM.Application.Common.Models;

namespace NexusCRM.Application.Common.Interfaces;

public interface ISalesOrderService
{
    Task<PagedResult<SalesOrderDto>> GetPagedAsync(string? search, int page, int pageSize, CancellationToken ct = default);
    Task<SalesOrderDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Guid> CreateFromQuotationAsync(Guid quotationId, CancellationToken ct = default);
    Task UpdateStatusAsync(Guid id, Domain.Enums.SalesOrderStatus status, CancellationToken ct = default);
}