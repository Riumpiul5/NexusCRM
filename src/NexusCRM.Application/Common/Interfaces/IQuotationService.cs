using NexusCRM.Application.Common.Models;

namespace NexusCRM.Application.Common.Interfaces;

public interface IQuotationService
{
    Task<PagedResult<QuotationDto>> GetPagedAsync(string? search, int page, int pageSize, CancellationToken ct = default);
    Task<QuotationDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Guid> CreateAsync(CreateQuotationDto dto, CancellationToken ct = default);
    Task UpdateStatusAsync(Guid id, Domain.Enums.QuotationStatus status, CancellationToken ct = default);
}