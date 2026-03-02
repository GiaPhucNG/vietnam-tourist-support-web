// Areas/Agent/Controllers/TicketsController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketSupportWebsite.Data;
using TicketSupportWebsite.Models.Entities;

namespace TicketSupportWebsite.Areas.Agent.Controllers
{
    [Area("Agent")]
    [Authorize(Roles = "Agent")]
    public class TicketsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public TicketsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Agent/Tickets
        public async Task<IActionResult> Index(
            string search = "",
            string filter = "all",
            string priority = "all",
            string view = "available") // available | my
        {
            System.Diagnostics.Debug.WriteLine($"VIEW = {view} | USER ID = {_userManager.GetUserId(User)}");

            var currentUser = await _userManager.GetUserAsync(User);
            var currentUserId = currentUser.Id;

            var query = _context.Tickets
                .Include(t => t.Agent)
                .Include(t => t.Category)
                .Include(t => t.Priority)
                .Include(t => t.Status)
                .AsQueryable();

            // Chọn danh sách theo tab
            if (view == "my")
            {
                query = query.Where(t => t.AgentId == currentUserId);
            }
            else // available + cả ticket của mình (để không bị mất khi đang làm)
            {
                query = query.Where(t =>
                    (t.AgentId == null && t.StatusID == 1) || // chưa ai nhận + đang Open
                    t.AgentId == currentUserId);             // hoặc của mình
            }

            // Tìm kiếm
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim().ToLower();
                query = query.Where(t =>
                    t.TicketCode.ToLower().Contains(search) ||
                    t.CustomerName.ToLower().Contains(search) ||
                    t.CustomerEmail.ToLower().Contains(search) ||
                    t.Subject.ToLower().Contains(search));
            }

            // Lọc theo Status
            if (filter != "all" && int.TryParse(filter, out int statusId))
                query = query.Where(t => t.StatusID == statusId);

            // Lọc theo Priority
            if (priority != "all" && int.TryParse(priority, out int prioId))
                query = query.Where(t => t.PriorityID == prioId);

            var tickets = await query
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            // Dữ liệu cho dropdown + badge
            ViewBag.AllStatuses = await _context.TicketStatuses.OrderBy(s => s.StatusID).ToListAsync();
            ViewBag.AllPriorities = await _context.TicketPriorities.OrderBy(p => p.PriorityID).ToListAsync();

            // Đếm cho badge
            ViewBag.MyTicketCount = await _context.Tickets.CountAsync(t => t.AgentId == currentUserId);
            ViewBag.AvailableCount = await _context.Tickets.CountAsync(t => t.AgentId == null && t.StatusID == 1);

            // Giữ lại các param để tab không bị mất khi reload
            ViewBag.Search = search;
            ViewBag.Filter = filter;
            ViewBag.Priority = priority;
            ViewBag.View = view;
            ViewBag.CurrentUserId = currentUserId;

            //// DEBUG – BẬT LÊN ĐỂ XEM SỰ THẬT
            //System.Diagnostics.Debug.WriteLine("=== TICKET DEBUG START ===");
            //System.Diagnostics.Debug.WriteLine($"Current UserId từ Identity: {currentUserId}");
            //System.Diagnostics.Debug.WriteLine($"Tab hiện tại (view): {view}");
            //System.Diagnostics.Debug.WriteLine($"Tổng số ticket được query ra: {tickets.Count}");

            //if (tickets.Any())
            //{
            //    foreach (var t in tickets)
            //    {
            //        System.Diagnostics.Debug.WriteLine($"→ #{t.TicketCode} | AgentId = [{t.AgentId}] | StatusID = {t.StatusID} | Agent tên = {t.Agent?.FullName ?? "NULL"}");
            //    }
            //}
            //else
            //{
            //    System.Diagnostics.Debug.WriteLine("→ KHÔNG CÓ TICKET NÀO TRONG LIST!");
            //}
            //System.Diagnostics.Debug.WriteLine("=== TICKET DEBUG END ===\n");

            return View(tickets);
        }

        // POST: Take ticket
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Take(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);

            if (ticket == null || ticket.AgentId != null || ticket.StatusID != 1)
            {
                return Json(new { success = false, message = "Ticket không thể nhận nữa!" });
            }

            var user = await _userManager.GetUserAsync(User);
            ticket.AgentId = user.Id;
            ticket.StatusID = 2;
            ticket.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = "Ticket taken successfully!",
                agentName = user.FullName ?? "You"
            });
        }

        // POST: Update Status + Comment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int ticketId, int statusId, string? comment)
        {
            try
            {
                var currentUser = await _userManager.GetUserAsync(User);
                if (currentUser == null)
                    return Json(new { success = false, message = "User not found!" });

                var ticket = await _context.Tickets
                    .FirstOrDefaultAsync(t => t.TicketID == ticketId && t.AgentId == currentUser.Id);

                if (ticket == null)
                    return Json(new { success = false, message = "Ticket not found or not yours!" });

                // === KIỂM TRA STATUS CÓ TỒN TẠI KHÔNG ===
                var statusExists = await _context.TicketStatuses.AnyAsync(s => s.StatusID == statusId);
                if (!statusExists)
                {
                    return Json(new { success = false, message = $"Invalid status ID: {statusId}" });
                }

                ticket.StatusID = statusId;
                ticket.UpdatedAt = DateTime.UtcNow;

                string newCommentHtml = string.Empty;
                if (!string.IsNullOrWhiteSpace(comment))
                {
                    comment = comment.Trim();
                    var safeComment = System.Web.HttpUtility.HtmlEncode(comment).Replace("\n", "<br>");

                    var newComment = new Comment
                    {
                        TicketID = ticketId,
                        CommentText = comment,                    // ← chắc chắn không null
                        CommentedAt = DateTime.UtcNow,
                        CommentedBy = currentUser.Id
                    };
                    _context.Comments.Add(newComment);

                    newCommentHtml = $@"<div class='d-flex gap-3 mb-3 align-items-start'>
                    <img src='{currentUser.Avatar ?? "/images/default-avatar.png"}' class='rounded-circle' width='40' height='40'>
                    <div class='flex-grow-1'>
                            <div class='d-flex align-items-center gap-2 mb-1'>
                                <strong>{System.Web.HttpUtility.HtmlEncode(currentUser.FullName)}</strong>
                                <span class='badge bg-primary text-white'>Agent</span>
                            </div>
                                <small class='text-muted'>Just now</small>
                            <div class='bg-light rounded-3 p-3 mt-2 border-start border-primary border-4'>
                                <p class='mb-0' style='white-space: pre-wrap;'>{safeComment}</p>
                            </div>
                        </div>
                    </div>";
                }

                await _context.SaveChangesAsync();

                // Lấy tên status + class màu (an toàn)
                var status = await _context.TicketStatuses.FirstOrDefaultAsync(s => s.StatusID == statusId);
                var statusName = status?.StatusName ?? "Unknown";

                var statusClass = statusId switch
                {
                    1 => "bg-info text-dark",
                    2 => "bg-primary",
                    3 => "bg-warning text-dark",
                    4 => "bg-success",
                    5 => "bg-secondary",
                    _ => "bg-light text-dark"
                };

                return Json(new
                {
                    success = true,
                    message = "Updated successfully!",
                    statusName,
                    statusClass,
                    newComment = newCommentHtml,
                    redirectUrl = "/Agent/Tickets?view=my"   // CHẮC CHẮN KHÔNG BAO GIỜ NULL!!!
                });
            }
            catch (Exception ex)
            {
                // TRẢ VỀ LỖI CHI TIẾT ĐỂ BIẾT CHÍNH XÁC
                return Json(new { success = false, message = "Server error: " + ex.Message });
            }
        }

        // GET: Details
        public async Task<IActionResult> Details(int id)
        {
            var ticket = await _context.Tickets
                .Include(t => t.Agent)
                .Include(t => t.CreatedBy)
                .Include(t => t.Category)
                .Include(t => t.Priority)
                .Include(t => t.Status)
                .Include(t => t.Attachments)
                .Include(t => t.Comments!).ThenInclude(c => c.Commenter)
                .FirstOrDefaultAsync(t => t.TicketID == id);

            if (ticket == null) return NotFound();

            var currentUser = await _userManager.GetUserAsync(User);
            if (ticket.AgentId != null && ticket.AgentId != currentUser.Id)
                return Forbid();

            // DÒNG NÀY LÀ "THẦN DƯỢC" – THIẾU NÓ LÀ KHÔNG LƯU ĐƯỢC!!!
            ViewBag.AllStatuses = await _context.TicketStatuses.OrderBy(s => s.StatusID).ToListAsync();

            return View(ticket);
        }

        // POST: Close ticket
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Close(int id,
            string view = "my", string search = "", string filter = "all", string priority = "all")
        {
            var ticket = await _context.Tickets
                .FirstOrDefaultAsync(t => t.TicketID == id && t.AgentId == _userManager.GetUserId(User));

            if (ticket == null)
            {
                TempData["Error"] = "Ticket not found or not assigned to you!";
                return RedirectToAction(nameof(Index));
            }

            ticket.StatusID = 5; // Closed
            ticket.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Ticket #{ticket.TicketCode} has been closed!";
            return RedirectToAction(nameof(Index), new { view, search, filter, priority });
        }

        // POST: Add Comment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int ticketId, string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                TempData["Error"] = "Please enter your comment!";
                return RedirectToAction("Details", new { id = ticketId });
            }

            var userId = _userManager.GetUserId(User); // ← đây là string (ví dụ: "28d179bd-...")

            _context.Comments.Add(new Comment
            {
                TicketID = ticketId,
                CommentText = content.Trim(),
                CommentedAt = DateTime.UtcNow,
                CommentedBy = userId   // ← ĐÚNG: gán thẳng string, KHÔNG int.Parse!!!
            });

            await _context.SaveChangesAsync();
            TempData["Success"] = "Added comment!";
            return RedirectToAction("Details", new { id = ticketId });
        }
    }
}