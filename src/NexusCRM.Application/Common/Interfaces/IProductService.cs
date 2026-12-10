using NexusCRM.Application.Common.Models;

namespace NexusCRM.Application.Common.Interfaces;

public interface IProductService
{
    Task<PagedResult<ProductDto>> GetPagedAsync(string? search, int page, int pageSize, CancellationToken ct = default);
    Task<List<ProductDto>> GetAllActiveAsync(CancellationToken ct = default);
    Task<Guid> CreateAsync(CreateProductDto dto, CancellationToken ct = default);
    Task UpdateAsync(UpdateProductDto dto, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task<ProductDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
}