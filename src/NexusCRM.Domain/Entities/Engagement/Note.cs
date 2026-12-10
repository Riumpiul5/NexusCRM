using NexusCRM.Domain.Common;

namespace NexusCRM.Domain.Entities;

public class Note : BaseEntity, ITenantEntity, ISoftDeletable
{
    public Guid CompanyId { get; set; }
    public Guid CreatedByUserId { get; set; }

    public string Content { get; set; } = string.Empty;

    public Guid? CustomerId { get; set; }
    public Guid? LeadId { get; set; }
    public Guid? OpportunityId { get; set; }
    public Guid? TicketId { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    public Company? Company { get; set; }
    public Customer? Customer { get; set; }
}