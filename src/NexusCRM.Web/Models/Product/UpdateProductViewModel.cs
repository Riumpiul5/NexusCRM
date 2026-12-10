using System.ComponentModel.DataAnnotations;

namespace NexusCRM.Web.Models.Product;

public class UpdateProductViewModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "SKU wajib diisi.")]
    [MaxLength(50)]
    public string Sku { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nama Produk wajib diisi.")]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Harga wajib diisi.")]
    [Range(0, double.MaxValue, ErrorMessage = "Harga tidak boleh negatif.")]
    public decimal UnitPrice { get; set; }

    [Required(ErrorMessage = "Pajak wajib diisi.")]
    [Range(0, 100, ErrorMessage = "Pajak maksimal 100%.")]
    public decimal TaxRate { get; set; }

    public bool IsActive { get; set; }
}