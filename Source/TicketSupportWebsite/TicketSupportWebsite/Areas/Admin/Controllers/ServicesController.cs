// Areas/Admin/Controllers/ServicesController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketSupportWebsite.Data;
using TicketSupportWebsite.Models.Entities;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ServicesController : Controller
{
    private readonly ApplicationDbContext _context;
    public ServicesController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        ViewBag.ServiceTypes = await _context.ServiceTypes
            .OrderBy(st => st.ServiceTypeName)
            .Select(st => new { st.ServiceTypeID, st.ServiceTypeName })
            .ToListAsync();

        var services = _context.Services
            .Include(s => s.ServiceType)
            .OrderByDescending(s => s.ServiceID); // mới nhất lên đầu

        return View(await services.ToListAsync());
    }

    [HttpGet("get/{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var s = await _context.Services
            .Select(x => new { x.ServiceID, x.ServiceName, x.ServiceTypeID, x.Description })
            .FirstOrDefaultAsync(x => x.ServiceID == id);

        return Json(s);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(Service service)
    {
        if (!ModelState.IsValid) return BadRequest();

        if (service.ServiceID == 0)
        {
            service.CreatedAt = DateTime.Now;
            _context.Add(service);
            TempData["Success"] = "Service created successfully!";
        }
        else
        {
            _context.Update(service);
            TempData["Success"] = "Service updated successfully!";
        }
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("delete/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var s = await _context.Services.FindAsync(id);
        if (s != null)
        {
            _context.Services.Remove(s);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Service deleted successfully!";
        }
        return RedirectToAction(nameof(Index));
    }

    // Detail
    [HttpGet("details-partial/{id}")]
    public async Task<IActionResult> DetailsPartial(int id)
    {
        var s = await _context.Services
            .Include(x => x.ServiceType)
            .FirstOrDefaultAsync(x => x.ServiceID == id);

        if (s == null) return NotFound();

        return PartialView("_ServiceDetailsPartial", s); 
    }
}