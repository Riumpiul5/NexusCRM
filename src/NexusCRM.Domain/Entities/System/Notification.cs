using NexusCRM.Domain.Common;
using NexusCRM.Domain.Enums;

namespace NexusCRM.Domain.Entities;

public class Notification : BaseEntity, ITenantEntity
{
    public Guid CompanyId { get; set; }
    public Guid UserId { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationType Type { get; set; } = NotificationType.Info;
    public string? LinkUrl { get; set; }
    public string? RelatedEntityType { get; set; }
    public Guid? RelatedEntityId { get; set; }
    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }

    public Company? Company { get; set; }
}