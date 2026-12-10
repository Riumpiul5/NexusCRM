using System.ComponentModel.DataAnnotations;

namespace NexusCRM.Web.Models.Lead;

public class CreateLeadViewModel
{
    [Required(ErrorMessage = "Nama depan wajib diisi.")]
    public string FirstName { get; set; } = string.Empty;
    public string? LastName { get; set; }
    public string? CompanyName { get; set; }
    public string? JobTitle { get; set; }

    [EmailAddress(ErrorMessage = "Format email tidak valid.")]
    public string? Email { get; set; }
    public string? Phone { get; set; }
    
    public Guid? LeadSourceId { get; set; }
    public decimal EstimatedValue { get; set; }
    public string? Notes { get; set; }
}