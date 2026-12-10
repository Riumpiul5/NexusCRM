using System.ComponentModel.DataAnnotations;
using NexusCRM.Domain.Enums;

namespace NexusCRM.Web.Models.Lead;

public class EditLeadViewModel
{
    public Guid Id { get; set; }
    
    [Required]
    public string FirstName { get; set; } = string.Empty;
    public string? LastName { get; set; }
    public string? CompanyName { get; set; }
    public string? JobTitle { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public Guid? LeadSourceId { get; set; }
    public decimal EstimatedValue { get; set; }
    public LeadStatus Status { get; set; }
    public string? Notes { get; set; }
}