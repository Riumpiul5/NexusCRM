using NexusCRM.Domain.Common;

namespace NexusCRM.Domain.Entities;

public class Company : BaseEntity, ISoftDeletable
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Website { get; set; }
    public string? Address { get; set; }
    public string? LogoUrl { get; set; }
    public string Currency { get; set; } = "IDR";
    public string TimeZone { get; set; } = "Asia/Jakarta";
    public bool IsActive { get; set; } = true;

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    public ICollection<Customer> Customers { get; set; } = new List<Customer>();
    public ICollection<Lead> Leads { get; set; } = new List<Lead>();
    public ICollection<Opportunity> Opportunities { get; set; } = new List<Opportunity>();
    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}