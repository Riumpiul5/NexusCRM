using NexusCRM.Domain.Common;
using NexusCRM.Domain.Enums;

namespace NexusCRM.Domain.Entities;

public class SalesOrder : BaseEntity, ITenantEntity, ISoftDeletable
{
    public Guid CompanyId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid? QuotationId { get; set; }
    public Guid? CreatedByUserId { get; set; }

    public string OrderNumber { get; set; } = string.Empty;
    public SalesOrderStatus Status { get; set; } = SalesOrderStatus.Draft;
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public DateTime? DeliveryDate { get; set; }
    public string? Notes { get; set; }

    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    public Company? Company { get; set; }
    public Customer? Customer { get; set; }
    public Quotation? Quotation { get; set; }
    public ICollection<SalesOrderItem> Items { get; set; } = new List<SalesOrderItem>();
}

public class SalesOrderItem : BaseEntity
{
    public Guid SalesOrderId { get; set; }
    public Guid? ProductId { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal TaxRate { get; set; }
    public decimal LineTotal { get; set; }

    public SalesOrder? SalesOrder { get; set; }
    public Product? Product { get; set; }
}