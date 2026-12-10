using NexusCRM.Domain.Common;
using NexusCRM.Domain.Enums;

namespace NexusCRM.Domain.Entities;

public class Activity : BaseEntity, ITenantEntity
{
    public Guid CompanyId { get; set; }
    public Guid OwnerUserId { get; set; }

    public ActivityType Type { get; set; } = ActivityType.Call;
    public string Subject { get; set; } = string.Empty;
    public string? Description { get; set; }

    public Guid? CustomerId { get; set; }
    public Guid? ContactId { get; set; }
    public Guid? LeadId { get; set; }
    public Guid? OpportunityId { get; set; }
    public Guid? TicketId { get; set; }

    public DateTime StartAt { get; set; } = DateTime.UtcNow;
    public DateTime? EndAt { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime? CompletedAt { get; set; }

    public Company? Company { get; set; }
    public Customer? Customer { get; set; }
    public Lead? Lead { get; set; }
    public Opportunity? Opportunity { get; set; }
}