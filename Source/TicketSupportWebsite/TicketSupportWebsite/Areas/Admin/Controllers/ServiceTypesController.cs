// Areas/Admin/Controllers/ServiceTypesController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketSupportWebsite.Data;
using TicketSupportWebsite.Models.Entities;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ServiceTypesController : Controller
{
    private readonly ApplicationDbContext _context;

    public ServiceTypesController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index() => View(await _context.ServiceTypes.OrderBy(s => s.ServiceTypeID).ToListAsync());

   // CREATE - GET modal (bấm Add)
[HttpGet]
public IActionResult CreateModal() => PartialView("_ServiceTypeForm", new ServiceType());

// CREATE - POST Ajax (bấm Save)
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> CreateModal(ServiceType model)
{
    if (!ModelState.IsValid)
    {
        return PartialView("_ServiceTypeForm", model);
    }

    model.CreatedAt = DateTime.Now;
    _context.ServiceTypes.Add(model);
    await _context.SaveChangesAsync();
    return Json(new { success = true, message = "Created successfully!" });
}

// EDIT - GET modal (bấm Edit)
[HttpGet]
public async Task<IActionResult> EditModal(int id)
{
    var item = await _context.ServiceTypes.FindAsync(id);
    if (item == null) return NotFound();
    return PartialView("_ServiceTypeForm", item);
}

// EDIT - POST Ajax (bấm Save)
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> EditModal(int id, ServiceType model)
{
    if (id != model.ServiceTypeID) return NotFound();

    if (!ModelState.IsValid)
    {
        return PartialView("_ServiceTypeForm", model);
    }

    _context.Update(model);
    await _context.SaveChangesAsync();
    return Json(new { success = true, message = "Updated successfully!" });
}

    // DELETE - POST Ajax
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.ServiceTypes.FindAsync(id);
        if (item != null)
        {
            _context.ServiceTypes.Remove(item);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
        return Json(new { success = false });
    }
}