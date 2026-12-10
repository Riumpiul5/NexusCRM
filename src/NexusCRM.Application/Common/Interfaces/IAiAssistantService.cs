using NexusCRM.Application.Common.Models;

namespace NexusCRM.Application.Common.Interfaces;

public interface IAiAssistantService
{
    Task<AiChatResponseDto> ChatAsync(AiChatRequestDto request, CancellationToken ct = default);
}