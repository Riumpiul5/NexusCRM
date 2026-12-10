namespace NexusCRM.Application.Common.Models;

public class AiChatRequestDto
{
    public string Message { get; set; } = string.Empty;
    public string? ContextType { get; set; } // "Lead", "Customer", "Opportunity"
    public Guid? ContextId { get; set; }
}

public class AiChatResponseDto
{
    public string Reply { get; set; } = string.Empty;
    public Guid ConversationId { get; set; }
}