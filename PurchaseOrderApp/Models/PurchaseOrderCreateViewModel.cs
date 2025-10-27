using System.ComponentModel.DataAnnotations;

namespace PurchaseOrderApp.Models;

public class PurchaseOrderCreateViewModel
{
    [Required]
    public int SupplierId { get; set; }

    [DataType(DataType.Date)]
    public DateTime OrderDate { get; set; } = DateTime.UtcNow.Date;

    public List<PurchaseOrderItemInput> Items { get; set; } = new();
}

public class PurchaseOrderItemInput
{
    [Required]
    public int ProductId { get; set; }

    [Range(0.01, 999999999999.99)]
    public decimal Quantity { get; set; }

    [Range(0, 999999999999.99)]
    public decimal? UnitPrice { get; set; }
}
