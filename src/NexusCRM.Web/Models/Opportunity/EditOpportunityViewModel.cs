using System.ComponentModel.DataAnnotations;

namespace NexusCRM.Web.Models.Opportunity;

public class EditOpportunityViewModel
{
    public Guid Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public decimal Amount { get; set; }

    public DateTime? ExpectedCloseDate { get; set; }
}