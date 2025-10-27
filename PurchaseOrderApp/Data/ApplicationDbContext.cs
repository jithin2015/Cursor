using Microsoft.EntityFrameworkCore;
using PurchaseOrderApp.Models;

namespace PurchaseOrderApp.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<PurchaseOrderItem> PurchaseOrderItems => Set<PurchaseOrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>()
            .Property(p => p.UnitPrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<PurchaseOrderItem>()
            .Property(i => i.UnitPrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<PurchaseOrderItem>()
            .Property(i => i.Quantity)
            .HasPrecision(18, 2);

        // Seed sample suppliers and products
        modelBuilder.Entity<Supplier>().HasData(
            new Supplier { Id = 1, Name = "Acme Supplies", ContactName = "Jane Smith", Email = "sales@acme.example", Phone = "+1-555-0101" },
            new Supplier { Id = 2, Name = "Global Traders", ContactName = "John Doe", Email = "contact@globaltraders.example", Phone = "+1-555-0102" }
        );

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Paper A4 (500 sheets)", Sku = "PAPR-A4", UnitPrice = 5.50m },
            new Product { Id = 2, Name = "Ink Cartridge", Sku = "INK-001", UnitPrice = 35.00m },
            new Product { Id = 3, Name = "Stapler", Sku = "STPL-100", UnitPrice = 12.75m }
        );
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                "Server=localhost,1433;Database=PurchaseOrderDb;User Id=sa;Password=Your_password123;TrustServerCertificate=True;");
        }
    }
}
