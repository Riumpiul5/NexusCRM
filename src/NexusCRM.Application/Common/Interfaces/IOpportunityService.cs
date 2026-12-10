using NexusCRM.Application.Common.Models;

namespace NexusCRM.Application.Common.Interfaces;

public interface IOpportunityService
{
    Task<List<KanbanColumnDto>> GetKanbanBoardAsync(CancellationToken ct = default);
    Task<OpportunityDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Guid> CreateAsync(CreateOpportunityDto dto, CancellationToken ct = default);
    Task UpdateAsync(UpdateOpportunityDto dto, CancellationToken ct = default);
    Task UpdateStageAsync(Guid opportunityId, Guid newStageId, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}