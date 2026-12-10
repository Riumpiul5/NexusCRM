using System.ComponentModel.DataAnnotations;

namespace NexusCRM.Web.Models.Opportunity;

public class CreateOpportunityViewModel
{
    [Required(ErrorMessage = "Nama peluang wajib diisi.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Customer wajib dipilih.")]
    public Guid CustomerId { get; set; }

    [Required(ErrorMessage = "Stage wajib dipilih.")]
    public Guid PipelineStageId { get; set; }

    [Required(ErrorMessage = "Nilai estimasi wajib diisi.")]
    [Range(0, double.MaxValue, ErrorMessage = "Nilai tidak boleh negatif.")]
    public decimal Amount { get; set; }

    public DateTime? ExpectedCloseDate { get; set; }
}