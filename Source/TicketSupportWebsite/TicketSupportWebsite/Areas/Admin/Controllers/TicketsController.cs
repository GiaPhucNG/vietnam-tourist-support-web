using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketSupportWebsite.Data;
using TicketSupportWebsite.Models.Entities;

namespace TicketSupportWebsite.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class TicketsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public TicketsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var tickets = _context.Tickets
                .Include(t => t.Category)
                .Include(t => t.Priority)
                .Include(t => t.Status)
                .Include(t => t.Service)
                .Include(t => t.Agent)
                .Include(t => t.CreatedBy)
                .OrderByDescending(t => t.CreatedAt);

            return View(await tickets.ToListAsync());
        }

        public async Task<IActionResult> ExportExcel()
        {
            var tickets = await _context.Tickets
                .Include(t => t.Category)
                .Include(t => t.Priority)
                .Include(t => t.Status)
                .Include(t => t.Service)
                .Include(t => t.Agent)
                .AsNoTracking()
                .Select(t => new
                 {
                     Code = t.TicketCode,
                     Customer = t.CustomerName,
                     Email = t.CustomerEmail,
                     Phone = t.CustomerPhone != null ? t.CustomerPhone : "",
                     Category = t.Category != null ? t.Category.CategoryName : "N/A",
                     Priority = t.Priority != null ? t.Priority.PriorityName : "N/A",
                     Status = t.Status != null ? t.Status.StatusName : "N/A",
                     Service = t.Service != null ? t.Service.ServiceName : "N/A",
                     Agent = t.Agent != null ? t.Agent.FullName : "Unassigned",
                     Created = t.CreatedAt.ToString("dd-MM-yyyy HH:mm"),
                     Updated = t.UpdatedAt.HasValue
                        ? t.UpdatedAt.Value.ToString("dd-MM-yyyy HH:mm")
                        : ""
                 })
                .ToListAsync();
            using var workbook = new ClosedXML.Excel.XLWorkbook();
            var ws = workbook.Worksheets.Add("Tickets");

            // Tiêu đề báo cáo
            ws.Cell(1, 1).Value = $"TICKETS REPORT - {DateTime.Now:dd/MM/yyyy}";
            ws.Range("A1:K1").Merge();
            ws.Cell(1, 1).Style
                .Font.SetBold().Font.SetFontSize(16)
                .Alignment.SetHorizontal(ClosedXML.Excel.XLAlignmentHorizontalValues.Center);

            // Header tiếng Anh đẹp (dòng 2)
            var headers = new[]
            {
                "Ticket Code", "Customer", "Email", "Phone", "Category",
                "Priority", "Status", "Service", "Agent", "Created", "Updated"
            };

            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cell(2, i + 1).Value = headers[i];
            }

            // Định dạng header cực đẹp
            var headerRange = ws.Range("A2:K2");
            headerRange.Style
                .Font.SetBold()
                .Font.SetFontColor(ClosedXML.Excel.XLColor.Black)
                .Fill.SetBackgroundColor(ClosedXML.Excel.XLColor.FromArgb(220, 230, 241)) // xanh nhạt
                .Alignment.SetHorizontal(ClosedXML.Excel.XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(ClosedXML.Excel.XLAlignmentVerticalValues.Center);

            ws.Row(2).Height = 28;

            // Chèn dữ liệu từ dòng 3
            if (tickets.Any())
            {
                ws.Cell(3, 1).InsertData(tickets, false);
            }

            // Tự động điều chỉnh độ rộng cột
            ws.Columns().AdjustToContents();

            // Đóng băng 2 dòng đầu (tiêu đề + header)
            ws.SheetView.FreezeRows(2);

            // Tạo file
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var bytes = stream.ToArray();

            return File(bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Tickets_Report_{DateTime.Now:dd/MM/yyyy}.xlsx");
        }

        [HttpGet("/Admin/Tickets/details-partial/{id:int}")]
        public async Task<IActionResult> DetailsPartial(int id)
        {
            var ticket = await _context.Tickets
                .Include(t => t.Category).Include(t => t.Priority).Include(t => t.Status)
                .Include(t => t.Service).Include(t => t.Agent).Include(t => t.CreatedBy)
                .Include(t => t.Comments!).ThenInclude(c => c.Commenter)
                .FirstOrDefaultAsync(t => t.TicketID == id);

            if (ticket == null) return NotFound("Ticket not found");

            return PartialView("_TicketDetailPartial", ticket);
        }

        [HttpGet("/Admin/Tickets/edit-partial/{id:int}")]
        public async Task<IActionResult> EditPartial(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null) return NotFound();

            ViewBag.StatusList = await _context.TicketStatuses.OrderBy(s => s.StatusID).ToListAsync();

            var agentsAndAdmins = new List<ApplicationUser>();
            agentsAndAdmins.AddRange(await _userManager.GetUsersInRoleAsync("Agent"));
            agentsAndAdmins.AddRange(await _userManager.GetUsersInRoleAsync("Admin"));
            ViewBag.AgentList = agentsAndAdmins.DistinctBy(u => u.Id).OrderBy(u => u.FullName).ToList();

            return PartialView("_TicketEditPartial", ticket);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateTicket(int ticketId, int statusId, string? agentId, string? commentContent)
        {
            var ticket = await _context.Tickets.FindAsync(ticketId);
            if (ticket == null)
                return Json(new { success = false, message = "Ticket not found" });

            ticket.StatusID = statusId;
            ticket.AgentId = string.IsNullOrEmpty(agentId) || agentId == "unassign" ? null : agentId;
            ticket.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            if (!string.IsNullOrWhiteSpace(commentContent))
            {
                var currentUser = await _userManager.GetUserAsync(User);
                _context.Comments.Add(new Comment
                {
                    TicketID = ticketId,
                    CommentText = commentContent,
                    CommentedAt = DateTime.UtcNow,
                    CommentedBy = currentUser.Id // ← ĐÚNG KIỂU int
                });
                await _context.SaveChangesAsync();
            }

            return Json(new { success = true, message = $"Ticket #{ticket.TicketCode} updated successfully!" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ticket = await _context.Tickets
                .Include(t => t.Comments)
                .Include(t => t.Attachments)
                .FirstOrDefaultAsync(t => t.TicketID == id);

            if (ticket == null)
                return Json(new { success = false, message = "Ticket not found" });

            _context.Comments.RemoveRange(ticket.Comments ?? Enumerable.Empty<Comment>());
            _context.Attachments.RemoveRange(ticket.Attachments ?? Enumerable.Empty<Attachment>());
            _context.Tickets.Remove(ticket);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Ticket deleted successfully!" });
        }
    }
}