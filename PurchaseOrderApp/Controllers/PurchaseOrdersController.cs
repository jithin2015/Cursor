using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PurchaseOrderApp.Data;
using PurchaseOrderApp.Models;

namespace PurchaseOrderApp.Controllers
{
    public class PurchaseOrdersController : Controller
    {
        private readonly AppDbContext _context;

        public PurchaseOrdersController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var orders = await _context.PurchaseOrders
                .Include(p => p.Lines)
                .OrderByDescending(p => p.OrderDate)
                .ToListAsync();
            return View(orders);
        }

        public IActionResult Create()
        {
            var model = new PurchaseOrder
            {
                OrderDate = DateTime.UtcNow.Date,
                Status = PurchaseOrderStatus.Draft,
                Lines = new List<PurchaseOrderLine> { new PurchaseOrderLine { Quantity = 1 } }
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PurchaseOrder po)
        {
            if (po.Lines != null)
            {
                po.TotalAmount = po.Lines.Sum(l => l.Quantity * l.UnitPrice);
            }

            if (!ModelState.IsValid)
            {
                return View(po);
            }

            // Generate a simple incremental number if not provided
            if (string.IsNullOrWhiteSpace(po.Number))
            {
                var next = (await _context.PurchaseOrders.CountAsync()) + 1;
                po.Number = $"PO-{next:00000}";
            }

            _context.Add(po);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var po = await _context.PurchaseOrders.Include(p => p.Lines).FirstOrDefaultAsync(p => p.Id == id);
            if (po == null) return NotFound();
            return View(po);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PurchaseOrder po)
        {
            if (id != po.Id) return BadRequest();

            if (po.Lines != null)
            {
                po.TotalAmount = po.Lines.Sum(l => l.Quantity * l.UnitPrice);
            }

            if (!ModelState.IsValid)
            {
                return View(po);
            }

            // Update graph
            var existing = await _context.PurchaseOrders.Include(p => p.Lines).FirstOrDefaultAsync(p => p.Id == id);
            if (existing == null) return NotFound();

            existing.SupplierName = po.SupplierName;
            existing.OrderDate = po.OrderDate;
            existing.Status = po.Status;

            // Sync lines
            // Remove deleted lines
            var lineIds = po.Lines?.Where(l => l.Id != 0).Select(l => l.Id).ToHashSet() ?? new HashSet<int>();
            foreach (var line in existing.Lines.Where(l => !lineIds.Contains(l.Id)).ToList())
            {
                _context.PurchaseOrderLines.Remove(line);
            }
            // Add/update lines
            existing.Lines ??= new List<PurchaseOrderLine>();
            if (po.Lines != null)
            {
                foreach (var line in po.Lines)
                {
                    var target = existing.Lines.FirstOrDefault(l => l.Id == line.Id);
                    if (target == null)
                    {
                        existing.Lines.Add(new PurchaseOrderLine
                        {
                            ItemName = line.ItemName,
                            Quantity = line.Quantity,
                            UnitPrice = line.UnitPrice
                        });
                    }
                    else
                    {
                        target.ItemName = line.ItemName;
                        target.Quantity = line.Quantity;
                        target.UnitPrice = line.UnitPrice;
                    }
                }
            }

            existing.TotalAmount = po.TotalAmount;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var po = await _context.PurchaseOrders.Include(p => p.Lines).FirstOrDefaultAsync(p => p.Id == id);
            if (po == null) return NotFound();
            return View(po);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var po = await _context.PurchaseOrders.FirstOrDefaultAsync(p => p.Id == id);
            if (po == null) return NotFound();
            return View(po);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var po = await _context.PurchaseOrders.Include(p => p.Lines).FirstOrDefaultAsync(p => p.Id == id);
            if (po == null) return NotFound();
            _context.PurchaseOrders.Remove(po);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}