using Microsoft.AspNetCore.Identity;

namespace NexusCRM.Domain.Entities.Identity;

public class ApplicationUser : IdentityUser<Guid>
{
    /// <summary>Null hanya untuk SuperAdmin (lintas tenant).</summary>
    public Guid? CompanyId { get; set; }

    public string FullName { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? LastLoginAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public Company? Company { get; set; }
}