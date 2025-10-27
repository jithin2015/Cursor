using System.ComponentModel.DataAnnotations;

namespace PurchaseOrderApp.Models;

public class Supplier
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [StringLength(200)]
    public string? ContactName { get; set; }

    [EmailAddress]
    public string? Email { get; set; }

    [StringLength(50)]
    public string? Phone { get; set; }

    public ICollection<PurchaseOrder>? PurchaseOrders { get; set; }
}
