using Microsoft.EntityFrameworkCore;
using PurchaseOrderApp.Models;

namespace PurchaseOrderApp.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(ApplicationDbContext db)
    {
        // Ensure lookup data present
        if (!await db.Suppliers.AnyAsync())
        {
            db.Suppliers.AddRange(
                new Supplier { Name = "Acme Supplies", ContactName = "Jane Smith", Email = "sales@acme.example", Phone = "+1-555-0101" },
                new Supplier { Name = "Global Traders", ContactName = "John Doe", Email = "contact@globaltraders.example", Phone = "+1-555-0102" }
            );
        }
        if (!await db.Products.AnyAsync())
        {
            db.Products.AddRange(
                new Product { Name = "Paper A4 (500 sheets)", Sku = "PAPR-A4", UnitPrice = 5.50m },
                new Product { Name = "Ink Cartridge", Sku = "INK-001", UnitPrice = 35.00m },
                new Product { Name = "Stapler", Sku = "STPL-100", UnitPrice = 12.75m }
            );
        }

        await db.SaveChangesAsync();
    }
}
