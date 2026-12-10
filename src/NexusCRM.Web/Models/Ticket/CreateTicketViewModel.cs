using System.ComponentModel.DataAnnotations;
using NexusCRM.Domain.Enums;

namespace NexusCRM.Web.Models.Ticket;

public class CreateTicketViewModel
{
    [Required(ErrorMessage = "Customer wajib dipilih.")]
    public Guid CustomerId { get; set; }

    [Required(ErrorMessage = "Subjek tiket wajib diisi.")]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Deskripsi keluhan wajib diisi.")]
    public string Description { get; set; } = string.Empty;

    public TicketPriority Priority { get; set; } = TicketPriority.Medium;
}