using Microsoft.EntityFrameworkCore;
using PurchaseOrderApp.Models;

namespace PurchaseOrderApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
        public DbSet<PurchaseOrderLine> PurchaseOrderLines => Set<PurchaseOrderLine>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PurchaseOrder>(entity =>
            {
                entity.Property(p => p.TotalAmount).HasColumnType("decimal(18,2)");
                entity.HasIndex(p => p.Number).IsUnique();
            });

            modelBuilder.Entity<PurchaseOrderLine>(entity =>
            {
                entity.Property(l => l.UnitPrice).HasColumnType("decimal(18,2)");
                entity.HasOne(l => l.PurchaseOrder)
                      .WithMany(p => p.Lines)
                      .HasForeignKey(l => l.PurchaseOrderId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}