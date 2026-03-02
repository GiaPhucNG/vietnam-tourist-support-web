// Areas/Admin/Controllers/PrioritiesController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketSupportWebsite.Data;
using TicketSupportWebsite.Models.Entities;

namespace TicketSupportWebsite.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PrioritiesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PrioritiesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.TicketPriorities.ToListAsync());
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TicketPriority priority)
        {
            if (ModelState.IsValid)
            {
                priority.CreatedAt = DateTime.Now;
                _context.Add(priority);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Thêm mức độ ưu tiên thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(priority);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var priority = await _context.TicketPriorities.FindAsync(id);
            if (priority == null) return NotFound();
            return View(priority);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TicketPriority priority)
        {
            if (id != priority.PriorityID) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(priority);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Cập nhật thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PriorityExists(priority.PriorityID)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(priority);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var priority = await _context.TicketPriorities.FirstOrDefaultAsync(m => m.PriorityID == id);
            if (priority == null) return NotFound();
            return View(priority);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var priority = await _context.TicketPriorities.FindAsync(id);
            if (priority != null)
            {
                _context.TicketPriorities.Remove(priority);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Xóa mức độ ưu tiên thành công!";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool PriorityExists(int id) => _context.TicketPriorities.Any(e => e.PriorityID == id);
    }
}