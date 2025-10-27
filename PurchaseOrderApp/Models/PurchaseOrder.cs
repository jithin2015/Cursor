using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PurchaseOrderApp.Models
{
    public enum PurchaseOrderStatus
    {
        Draft = 0,
        Submitted = 1,
        Approved = 2,
        Received = 3,
        Cancelled = 4
    }

    public class PurchaseOrder
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Number { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string SupplierName { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime OrderDate { get; set; } = DateTime.UtcNow.Date;

        [Required]
        public PurchaseOrderStatus Status { get; set; } = PurchaseOrderStatus.Draft;

        [Range(0, 999999999999.99)]
        public decimal TotalAmount { get; set; }

        public ICollection<PurchaseOrderLine> Lines { get; set; } = new List<PurchaseOrderLine>();
    }
}