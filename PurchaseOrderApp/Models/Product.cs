using System.ComponentModel.DataAnnotations;

namespace PurchaseOrderApp.Models;

public class Product
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Sku { get; set; } = string.Empty;

    [Range(0, 999999999999.99)]
    public decimal UnitPrice { get; set; }

    public ICollection<PurchaseOrderItem>? PurchaseOrderItems { get; set; }
}
