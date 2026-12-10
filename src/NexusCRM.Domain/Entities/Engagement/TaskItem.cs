using NexusCRM.Domain.Common;
using NexusCRM.Domain.Enums;

namespace NexusCRM.Domain.Entities;

public class TaskItem : BaseEntity, ITenantEntity, ISoftDeletable
{
    public Guid CompanyId { get; set; }
    public Guid AssignedToUserId { get; set; }

    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public NexusCRM.Domain.Enums.TaskStatus Status { get; set; } = NexusCRM.Domain.Enums.TaskStatus.Pending;
    public DateTime? CompletedAt { get; set; }

    public Guid? CustomerId { get; set; }
    public Guid? LeadId { get; set; }
    public Guid? OpportunityId { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    public Company? Company { get; set; }
    public Customer? Customer { get; set; }
}