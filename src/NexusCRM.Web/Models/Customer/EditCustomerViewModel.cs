using System.ComponentModel.DataAnnotations;
using NexusCRM.Domain.Enums;

namespace NexusCRM.Web.Models.Customer;

public class EditCustomerViewModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Nama Customer wajib diisi.")]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? Code { get; set; }

    [EmailAddress]
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Industry { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    
    public CustomerStatus Status { get; set; }
}