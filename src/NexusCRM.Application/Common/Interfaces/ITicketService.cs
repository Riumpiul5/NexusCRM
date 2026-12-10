using NexusCRM.Application.Common.Models;

namespace NexusCRM.Application.Common.Interfaces;

public interface ITicketService
{
    Task<PagedResult<TicketDto>> GetPagedAsync(string? search, Domain.Enums.TicketStatus? status, int page, int pageSize, CancellationToken ct = default);
    Task<TicketDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Guid> CreateAsync(CreateTicketDto dto, CancellationToken ct = default);
    Task AddCommentAsync(Guid ticketId, string body, bool isInternal, CancellationToken ct = default);
    Task UpdateStatusAsync(Guid id, Domain.Enums.TicketStatus status, CancellationToken ct = default);
}