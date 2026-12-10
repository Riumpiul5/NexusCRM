using NexusCRM.Domain.Common;
using NexusCRM.Domain.Enums;

namespace NexusCRM.Domain.Entities;

public class AiConversation : BaseEntity, ITenantEntity
{
    public Guid CompanyId { get; set; }
    public Guid UserId { get; set; }
    public string Title { get; set; } = "Percakapan Baru";
    public string? ContextType { get; set; }      // "Lead" | "Customer" | "Opportunity" | null
    public Guid? ContextId { get; set; }

    public Company? Company { get; set; }
    public ICollection<AiMessage> Messages { get; set; } = new List<AiMessage>();
}

public class AiMessage : BaseEntity
{
    public Guid ConversationId { get; set; }
    public AiMessageRole Role { get; set; }
    public string Content { get; set; } = string.Empty;
    public string? Model { get; set; }
    public int? TokenCount { get; set; }

    public AiConversation? Conversation { get; set; }
}