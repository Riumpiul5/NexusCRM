using NexusCRM.Application.Common.Models;
using NexusCRM.Domain.Enums;

namespace NexusCRM.Application.Common.Interfaces;

public interface ILeadService
{
    Task<PagedResult<LeadDto>> GetPagedAsync(string? search, LeadStatus? status, int page, int pageSize, CancellationToken ct = default);
    Task<LeadDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Guid> CreateAsync(CreateLeadDto dto, CancellationToken ct = default);
    Task UpdateAsync(UpdateLeadDto dto, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task ConvertToCustomerAsync(Guid leadId, CancellationToken ct = default);
    Task<List<LeadSourceDto>> GetLeadSourcesAsync(CancellationToken ct = default);
}

public class LeadSourceDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}