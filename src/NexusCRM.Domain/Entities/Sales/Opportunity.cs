using NexusCRM.Domain.Common;
using NexusCRM.Domain.Enums;

namespace NexusCRM.Domain.Entities;

public class PipelineStage : BaseEntity, ITenantEntity
{
    public Guid CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Order { get; set; }
    public int Probability { get; set; }          // 0..100
    public bool IsWon { get; set; }
    public bool IsLost { get; set; }
    public string? ColorHex { get; set; }

    public Company? Company { get; set; }
}

public class Opportunity : BaseEntity, ITenantEntity, ISoftDeletable
{
    public Guid CompanyId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid PipelineStageId { get; set; }
    public Guid? LeadId { get; set; }
    public Guid? OwnerUserId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Amount { get; set; }
    public DateTime? ExpectedCloseDate { get; set; }
    public OpportunityStatus Status { get; set; } = OpportunityStatus.Open;
    public DateTime? ClosedAt { get; set; }
    public string? LostReason { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    public Company? Company { get; set; }
    public Customer? Customer { get; set; }
    public PipelineStage? PipelineStage { get; set; }
}