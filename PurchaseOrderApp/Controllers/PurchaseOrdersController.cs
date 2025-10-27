using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PurchaseOrderApp.Data;
using PurchaseOrderApp.Models;

namespace PurchaseOrderApp.Controllers;

public class PurchaseOrdersController : Controller
{
    private readonly ApplicationDbContext _db;

    public PurchaseOrdersController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var orders = await _db.PurchaseOrders
            .Include(p => p.Supplier)
            .Include(p => p.Items)
            .OrderByDescending(p => p.Id)
            .ToListAsync();
        return View(orders);
    }

    public async Task<IActionResult> Create()
    {
        await PopulateLookupsAsync();
        var vm = new PurchaseOrderCreateViewModel
        {
            Items = new List<PurchaseOrderItemInput>
            {
                new PurchaseOrderItemInput { Quantity = 1 },
                new PurchaseOrderItemInput { Quantity = 1 }
            }
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PurchaseOrderCreateViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            await PopulateLookupsAsync();
            return View(vm);
        }

        // Generate OrderNumber as simple timestamp-based code
        var order = new PurchaseOrder
        {
            SupplierId = vm.SupplierId,
            OrderDate = vm.OrderDate,
            OrderNumber = $"PO-{DateTime.UtcNow:yyyyMMddHHmmss}",
            Status = PurchaseOrderStatus.Submitted
        };

        foreach (var item in vm.Items.Where(i => i.ProductId > 0 && i.Quantity > 0))
        {
            var product = await _db.Products.FindAsync(item.ProductId);
            if (product is null) continue;
            var unitPrice = item.UnitPrice ?? product.UnitPrice;
            order.Items.Add(new PurchaseOrderItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                UnitPrice = unitPrice
            });
        }

        if (order.Items.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Please add at least one valid item.");
            await PopulateLookupsAsync();
            return View(vm);
        }

        _db.PurchaseOrders.Add(order);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateLookupsAsync()
    {
        ViewBag.Suppliers = new SelectList(await _db.Suppliers.OrderBy(s => s.Name).ToListAsync(), "Id", "Name");
        ViewBag.Products = new SelectList(await _db.Products.OrderBy(p => p.Name).ToListAsync(), "Id", "Name");
    }
}
