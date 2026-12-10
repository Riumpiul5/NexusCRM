using System.ComponentModel.DataAnnotations;

namespace NexusCRM.Web.Models.Customer;

public class CreateCustomerViewModel
{
    [Required(ErrorMessage = "Nama Customer wajib diisi.")]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? Code { get; set; }

    [EmailAddress(ErrorMessage = "Format email tidak valid.")]
    public string? Email { get; set; }

    [Phone(ErrorMessage = "Format nomor telepon tidak valid.")]
    public string? Phone { get; set; }

    public string? Industry { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
}