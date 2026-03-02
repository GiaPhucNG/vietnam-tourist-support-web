// File: Controllers/TicketsController.cs (đã sửa hoàn chỉnh – copy đè nguyên file)
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MimeKit;
using System.Configuration;
using TicketSupportWebsite.Data;
using TicketSupportWebsite.Models.Entities;

namespace TicketSupportWebsite.Controllers
{
    public class TicketsController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _env;

        public TicketsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IWebHostEnvironment env, IConfiguration configuration)
        {
            _context = context;
            _userManager = userManager;
            _env = env;
            _configuration = configuration;
        }

        // GET: /Tickets/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewData["CategoryID"] = new SelectList(_context.TicketCategories, "CategoryID", "CategoryName");
            ViewData["PriorityID"] = new SelectList(_context.TicketPriorities, "PriorityID", "PriorityName");
            ViewData["ServiceID"] = new SelectList(_context.Services, "ServiceID", "ServiceName");

            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                ViewBag.FullName = user.FullName ?? user.UserName;
                ViewBag.Email = user.Email;
                ViewBag.Phone = user.PhoneNumber;
            }

            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Ticket ticket, List<IFormFile>? AttachmentFiles)
        {
            // ============ DEBUG THÔNG TIN FORM ============
            System.Diagnostics.Debug.WriteLine("=== DEBUG FORM VALUES ===");
            System.Diagnostics.Debug.WriteLine($"CategoryID: {ticket.CategoryID}");
            System.Diagnostics.Debug.WriteLine($"PriorityID: {ticket.PriorityID}");
            System.Diagnostics.Debug.WriteLine($"StatusID: {ticket.StatusID}");
            System.Diagnostics.Debug.WriteLine($"Subject: {ticket.Subject}");
            System.Diagnostics.Debug.WriteLine($"Description: {ticket.Description}");
            System.Diagnostics.Debug.WriteLine("==========================");

            // ============ 1. XỬ LÝ THÔNG TIN KHÁCH HÀNG ============
            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                ticket.CustomerName = !string.IsNullOrWhiteSpace(user.FullName) ? user.FullName
                                     : !string.IsNullOrWhiteSpace(user.Email) ? user.Email
                                     : user.UserName ?? "Unknown User";

                ticket.CustomerEmail = user.Email ?? "no-reply@vis.com";
                ticket.CustomerPhone = user.PhoneNumber;
                ticket.CreatedById = user.Id;
            }
            else
            {
                ticket.CustomerName ??= "Guest";
                ticket.CustomerEmail ??= "no-reply@vis.com";
            }

            // ============ 2. GÁN CÁC GIÁ TRỊ BẮT BUỘC TRƯỚC KHI VALIDATE ============
            ticket.StatusID = 1;                    // 1 = Open/New
            ticket.CreatedAt = DateTime.UtcNow;
            ticket.UpdatedAt = DateTime.UtcNow;

            // ============ 3. TỰ ĐỘNG TẠO TICKETCODE NGAY TẠI ĐÂY ============
            if (string.IsNullOrWhiteSpace(ticket.TicketCode) || !ticket.TicketCode.StartsWith("VIS-"))
            {
                var year = DateTime.Now.Year;
                var lastCode = await _context.Tickets
                    .Where(t => t.CreatedAt.Year == year)
                    .OrderByDescending(t => t.TicketID)
                    .Select(t => t.TicketCode)
                    .FirstOrDefaultAsync();

                int nextNumber = 1;
                if (!string.IsNullOrEmpty(lastCode))
                {
                    var parts = lastCode.Split('-');
                    if (parts.Length == 3 && int.TryParse(parts[2], out int num)) nextNumber = num + 1;
                }
                ticket.TicketCode = $"VIS-{year}-{nextNumber:D4}"; 
            }
                // ============ 4. Repopulate dropdown khi có lỗi ============
                void PopulateDropdowns()
            {
                ViewData["CategoryID"] = new SelectList(_context.TicketCategories, "CategoryID", "CategoryName", ticket.CategoryID);
                ViewData["PriorityID"] = new SelectList(_context.TicketPriorities, "PriorityID", "PriorityName", ticket.PriorityID);
                ViewData["ServiceID"] = new SelectList(_context.Services, "ServiceID", "ServiceName", ticket.ServiceID);
            }

            // ============ 5. Kiểm tra validation ============
            if (!ModelState.IsValid)
            {
                foreach (var err in ModelState)
                {
                    foreach (var e in err.Value.Errors)
                    {
                        System.Diagnostics.Debug.WriteLine($"MODEL_ERROR: {err.Key} = {e.ErrorMessage}");
                    }
                }

                PopulateDropdowns();
                return View(ticket);
            }

            try
            {
                // Lưu ticket vào DB
                _context.Tickets.Add(ticket);
                await _context.SaveChangesAsync();

                // ============ 6. XỬ LÝ FILE ĐÍNH KÈM ============
                if (AttachmentFiles != null && AttachmentFiles.Count > 0)
                {
                    var uploadFolder = Path.Combine(_env.WebRootPath, "uploads", "attachments");
                    Directory.CreateDirectory(uploadFolder);

                    foreach (var file in AttachmentFiles)
                    {
                        if (file.Length > 0 && file.Length <= 10 * 1024 * 1024) // max 10MB
                        {
                            var uniqueFileName = Guid.NewGuid() + "_" + Path.GetFileName(file.FileName);
                            var filePath = Path.Combine(uploadFolder, uniqueFileName);

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            var attachment = new Attachment
                            {
                                TicketID = ticket.TicketID,
                                FileName = file.FileName,
                                FilePath = "/uploads/attachments/" + uniqueFileName,
                                UploadedAt = DateTime.Now,
                                UploadedBy = User.Identity?.Name ?? ticket.CustomerEmail
                            };
                            _context.Attachments.Add(attachment);
                        }
                    }
                    await _context.SaveChangesAsync();
                }

                // ============ 7. Gửi email xác nhận ============
                await SendConfirmationEmailAsync(ticket);

                // ============ 8. Chuyển đến trang cảm ơn ============
                return RedirectToAction("ThankYou", new { code = ticket.TicketCode, email = ticket.CustomerEmail });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Fail created! Error: {ex.Message}");
                if (ex.InnerException != null)
                    ModelState.AddModelError("", $"Details: {ex.InnerException.Message}");

                PopulateDropdowns();
                return View(ticket);
            }
        }

        // GET: ThankYou
        [HttpGet]
        public IActionResult ThankYou(string code, string email = "")
        {
            ViewBag.TicketCode = code ?? "VIS-2025-0000";
            ViewBag.CustomerEmail = email;
            return View();
        }

        // Gửi email xác nhận
        private async Task SendConfirmationEmailAsync(Ticket ticket)
        {
            try
            {
                // Build full path to email template
                var templatePath = Path.Combine(_env.WebRootPath, "email_templates", "ticket_confirmation.html");

                if (!System.IO.File.Exists(templatePath))
                {
                    System.Diagnostics.Debug.WriteLine("EMAIL TEMPLATE NOT FOUND!");
                    System.Diagnostics.Debug.WriteLine($"Expected path: {templatePath}");
                    return;
                }

                var template = await System.IO.File.ReadAllTextAsync(templatePath);

                // Generate tracking link (e.g. https://yoursite.com/Tickets/Track?code=VIS-2025-0005)
                var trackUrl = Url.Action("Track", "Tickets", new { code = ticket.TicketCode }, Request.Scheme) ?? "#";

                var emailBody = template
                    .Replace("{{CustomerName}}", string.IsNullOrEmpty(ticket.CustomerName) ? "Customer" : ticket.CustomerName)
                    .Replace("{{TicketCode}}", ticket.TicketCode)
                    .Replace("{{Subject}}", ticket.Subject ?? "No subject")
                    .Replace("{{CreatedDate}}", ticket.CreatedAt.AddHours(7).ToString("dd-MM-yyyy HH:mm"))
                    .Replace("{{TrackUrl}}", trackUrl);

                var message = new MimeMessage();
                message.From.Add(MailboxAddress.Parse("nallycute201@gmail.com"));
                message.To.Add(MailboxAddress.Parse(ticket.CustomerEmail));
                message.Subject = $"[Ticket #{ticket.TicketCode}] Your support request has been received";

                var builder = new BodyBuilder { HtmlBody = emailBody };

                // Attach files if any
                var attachments = await _context.Attachments
                    .Where(a => a.TicketID == ticket.TicketID)
                    .ToListAsync();

                foreach (var att in attachments)
                {
                    var fullPath = Path.Combine(_env.WebRootPath, att.FilePath.TrimStart('/'));
                    if (System.IO.File.Exists(fullPath))
                        builder.Attachments.Add(fullPath);
                }

                message.Body = builder.ToMessageBody();

                using var client = new SmtpClient();

                await client.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.Auto);

                // App Password here
                await client.AuthenticateAsync("nallycute201@gmail.com", "firw isrg eujl ebst");

                await client.SendAsync(message);
                await client.DisconnectAsync(true);

                System.Diagnostics.Debug.WriteLine($"EMAIL SENT SUCCESSFULLY to {ticket.CustomerEmail}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("=== EMAIL SEND FAILED ===");
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
                if (ex.InnerException != null)
                    System.Diagnostics.Debug.WriteLine($"Details: {ex.InnerException.Message}");
                System.Diagnostics.Debug.WriteLine(ex.StackTrace);
            }
        }

        [HttpGet]
        public async Task<JsonResult> GenerateCode()
        {
            var year = DateTime.Now.Year;

            var lastCode = await _context.Tickets
                .Where(t => t.CreatedAt.Year == year)
                .OrderByDescending(t => t.TicketID)
                .Select(t => t.TicketCode)
                .FirstOrDefaultAsync();

            int nextNumber = 1;
            if (!string.IsNullOrEmpty(lastCode) && lastCode.StartsWith($"VIS-{year}-"))
            {
                var parts = lastCode.Split('-');
                if (parts.Length == 3 && int.TryParse(parts[2], out int num))
                    nextNumber = num + 1;
            }

            var newCode = $"VIS-{year}-{nextNumber:D4}";
            return Json(new { ticketCode = newCode });
        }

        // GET Track ticket status
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Track(string code)
        {
            // Nếu chưa nhập mã → hiện form nhập mã
            if (string.IsNullOrWhiteSpace(code))
            {
                return View();
            }

            // Tìm ticket theo mã (mã là duy nhất → không cần email)
            var ticket = await _context.Tickets
                .Include(t => t.Category)
                .Include(t => t.Priority)
                .Include(t => t.Status)
                .Include(t => t.Comments)
                .Include(t => t.Attachments)
                .FirstOrDefaultAsync(t => t.TicketCode == code.Trim().ToUpper());

            if (ticket == null)
            {
                ViewBag.Error = "Not found your ticket. Please enter your ticket code again!";
                return View();
            }

            ViewBag.Ticket = ticket;
            return View();
        }
    }
}
