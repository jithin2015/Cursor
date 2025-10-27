using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PurchaseOrderApp.Models;

public class PurchaseOrder
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string OrderNumber { get; set; } = string.Empty;

    [Required]
    public int SupplierId { get; set; }

    public Supplier? Supplier { get; set; }

    [DataType(DataType.Date)]
    public DateTime OrderDate { get; set; } = DateTime.UtcNow.Date;

    public PurchaseOrderStatus Status { get; set; } = PurchaseOrderStatus.Draft;

    public ICollection<PurchaseOrderItem> Items { get; set; } = new List<PurchaseOrderItem>();

    [NotMapped]
    public decimal TotalAmount => Items?.Sum(i => i.LineTotal) ?? 0m;
}

public class PurchaseOrderItem
{
    public int Id { get; set; }

    public int PurchaseOrderId { get; set; }
    public PurchaseOrder? PurchaseOrder { get; set; }

    [Required]
    public int ProductId { get; set; }

    public Product? Product { get; set; }

    [Range(0.01, 999999999999.99)]
    public decimal Quantity { get; set; }

    [Range(0, 999999999999.99)]
    public decimal UnitPrice { get; set; }

    [NotMapped]
    public decimal LineTotal => Math.Round(Quantity * UnitPrice, 2);
}

public enum PurchaseOrderStatus
{
    Draft = 0,
    Submitted = 1,
    Approved = 2,
    Received = 3,
    Cancelled = 4
}
