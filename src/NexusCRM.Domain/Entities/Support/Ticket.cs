using NexusCRM.Domain.Common;
using NexusCRM.Domain.Enums;

namespace NexusCRM.Domain.Entities;

public class Ticket : BaseEntity, ITenantEntity, ISoftDeletable
{
    public Guid CompanyId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid? ContactId { get; set; }
    public Guid? AssignedToUserId { get; set; }

    public string TicketNumber { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Category { get; set; }
    public TicketStatus Status { get; set; } = TicketStatus.Open;
    public TicketPriority Priority { get; set; } = TicketPriority.Medium;
    public DateTime? SlaDueAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public DateTime? ClosedAt { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    public Company? Company { get; set; }
    public Customer? Customer { get; set; }
    public Contact? Contact { get; set; }
    public ICollection<TicketComment> Comments { get; set; } = new List<TicketComment>();
}

public class TicketComment : BaseEntity
{
    public Guid TicketId { get; set; }
    public Guid AuthorUserId { get; set; }
    public string Body { get; set; } = string.Empty;
    public bool IsInternal { get; set; }

    public Ticket? Ticket { get; set; }
}