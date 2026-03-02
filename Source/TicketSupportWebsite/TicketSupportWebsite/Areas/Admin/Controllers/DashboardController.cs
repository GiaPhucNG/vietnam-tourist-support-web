using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketSupportWebsite.Data;

namespace TicketSupportWebsite.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Thống kê cơ bản
            ViewBag.TotalTickets = await _context.Tickets.CountAsync();
            ViewBag.OpenTickets = await _context.Tickets.CountAsync(t => t.StatusID == 1);
            ViewBag.InProgress = await _context.Tickets.CountAsync(t => t.StatusID == 2);
            ViewBag.Resolved = await _context.Tickets.CountAsync(t => t.StatusID == 3);
            ViewBag.Closed = await _context.Tickets.CountAsync(t => t.StatusID == 4);
            ViewBag.TotalUsers = await _context.Users.CountAsync();

            // 1. Ticket theo 7 ngày gần nhất
            var last7Days = Enumerable.Range(0, 7)
                .Select(i => DateTime.Today.AddDays(-i))
                .Reverse()
                .ToList();

            var ticketsByDay = await _context.Tickets
                .Where(t => t.CreatedAt >= DateTime.Today.AddDays(-7))
                .GroupBy(t => t.CreatedAt.Date)
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .ToListAsync();

            ViewBag.DaysLabels = last7Days.Select(d => d.ToString("dd/MM")).ToArray();
            ViewBag.DaysData = last7Days.Select(d => ticketsByDay.FirstOrDefault(x => x.Date == d)?.Count ?? 0).ToArray();

            // 2. Ticket theo 12 tháng gần nhất
            var last12Months = Enumerable.Range(0, 12)
                .Select(i => DateTime.Today.AddMonths(-i))
                .Reverse()
                .ToList();

            var ticketsByMonth = await _context.Tickets
                .Where(t => t.CreatedAt >= DateTime.Today.AddMonths(-12))
                .GroupBy(t => new { t.CreatedAt.Year, t.CreatedAt.Month })
                .Select(g => new { Year = g.Key.Year, Month = g.Key.Month, Count = g.Count() })
                .ToListAsync();

            ViewBag.MonthsLabels = last12Months.Select(m => m.ToString("MM/yyyy")).ToArray();
            ViewBag.MonthsData = last12Months.Select(m => ticketsByMonth
                .FirstOrDefault(x => x.Year == m.Year && x.Month == m.Month)?.Count ?? 0).ToArray();

            // 3. Ticket theo trạng thái (Pie Chart)
            var statusCounts = await _context.Tickets
                .GroupBy(t => t.Status.StatusName)
                .Select(g => new { Status = g.Key ?? "Unknown", Count = g.Count() })
                .ToListAsync();

            ViewBag.StatusLabels = statusCounts.Select(s => s.Status).ToArray();
            ViewBag.StatusData = statusCounts.Select(s => s.Count).ToArray();

            return View();
        }

        public async Task<IActionResult> ExportReportExcel()
        {
            try
            {
                // Thống kê cơ bản
                var totalTickets = await _context.Tickets.CountAsync();
                var open = await _context.Tickets.CountAsync(t => t.StatusID == 1);
                var inProgress = await _context.Tickets.CountAsync(t => t.StatusID == 2);
                var resolved = await _context.Tickets.CountAsync(t => t.StatusID == 3);
                var closed = await _context.Tickets.CountAsync(t => t.StatusID == 4);

                // 7 ngày gần nhất
                var last7Days = Enumerable.Range(0, 7).Select(i => DateTime.Today.AddDays(-i)).Reverse().ToList();
                var ticketsByDay = await _context.Tickets
                    .Where(t => t.CreatedAt >= DateTime.Today.AddDays(-7))
                    .GroupBy(t => t.CreatedAt.Date)
                    .Select(g => new { Date = g.Key, Count = g.Count() })
                    .ToListAsync();

                // 12 tháng gần nhất
                var last12Months = Enumerable.Range(0, 12).Select(i => DateTime.Today.AddMonths(-i)).Reverse().ToList();
                var ticketsByMonth = await _context.Tickets
                    .Where(t => t.CreatedAt >= DateTime.Today.AddMonths(-12))
                    .GroupBy(t => new { t.CreatedAt.Year, t.CreatedAt.Month })
                    .Select(g => new { Year = g.Key.Year, Month = g.Key.Month, Count = g.Count() })
                    .ToListAsync();

                // Theo trạng thái
                var ticketsByStatus = await _context.Tickets
                    .GroupBy(t => t.Status.StatusName ?? "Unknown")
                    .Select(g => new { Status = g.Key, Count = g.Count() })
                    .ToListAsync();

                using var wb = new ClosedXML.Excel.XLWorkbook();

                // Sheet 1: Tổng quan
                var wsSummary = wb.Worksheets.Add("Summary");
                wsSummary.Cell(1, 1).Value = "TICKET SUPPORT STATISTICS REPORT";
                wsSummary.Range(1, 1, 1, 2).Merge().Style
                    .Font.SetBold().Font.SetFontSize(18).Font.SetFontColor(ClosedXML.Excel.XLColor.White)
                    .Fill.SetBackgroundColor(ClosedXML.Excel.XLColor.FromHtml("#00C875"))
                    .Alignment.SetHorizontal(ClosedXML.Excel.XLAlignmentHorizontalValues.Center);

                wsSummary.Cell(3, 1).Value = "Report Date:";
                wsSummary.Cell(3, 2).Value = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                wsSummary.Cell(4, 1).Value = "Total Tickets:";
                wsSummary.Cell(4, 2).Value = totalTickets;
                wsSummary.Cell(5, 1).Value = "Open:";
                wsSummary.Cell(5, 2).Value = open;
                wsSummary.Cell(6, 1).Value = "In Progress:";
                wsSummary.Cell(6, 2).Value = inProgress;
                wsSummary.Cell(7, 1).Value = "Resolved:";
                wsSummary.Cell(7, 2).Value = resolved;
                wsSummary.Cell(8, 1).Value = "Closed:";
                wsSummary.Cell(8, 2).Value = closed;

                wsSummary.Columns().AdjustToContents();

                // Sheet 2: Theo ngày (7 ngày gần nhất)
                var wsDays = wb.Worksheets.Add("By Day");
                wsDays.Cell(1, 1).Value = "Date";
                wsDays.Cell(1, 2).Value = "Tickets Created";
                int row = 2;
                foreach (var day in last7Days)
                {
                    var count = ticketsByDay.FirstOrDefault(x => x.Date == day.Date)?.Count ?? 0;
                    wsDays.Cell(row, 1).Value = day.ToString("dd/MM/yyyy");
                    wsDays.Cell(row, 2).Value = count;
                    row++;
                }
                wsDays.Columns().AdjustToContents();

                // Sheet 3: Theo tháng (12 tháng gần nhất)
                var wsMonths = wb.Worksheets.Add("By Month");
                wsMonths.Cell(1, 1).Value = "Month";
                wsMonths.Cell(1, 2).Value = "Tickets Created";
                row = 2;
                foreach (var month in last12Months)
                {
                    var count = ticketsByMonth.FirstOrDefault(x => x.Year == month.Year && x.Month == month.Month)?.Count ?? 0;
                    wsMonths.Cell(row, 1).Value = month.ToString("MM/yyyy");
                    wsMonths.Cell(row, 2).Value = count;
                    row++;
                }
                wsMonths.Columns().AdjustToContents();

                // Sheet 4: Theo trạng thái
                var wsStatus = wb.Worksheets.Add("By Status");
                wsStatus.Cell(1, 1).Value = "Status";
                wsStatus.Cell(1, 2).Value = "Count";
                row = 2;
                foreach (var status in ticketsByStatus)
                {
                    wsStatus.Cell(row, 1).Value = status.Status;
                    wsStatus.Cell(row, 2).Value = status.Count;
                    row++;
                }
                wsStatus.Columns().AdjustToContents();

                using var stream = new MemoryStream();
                wb.SaveAs(stream);
                stream.Position = 0;

                return File(stream.ToArray(),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    $"Ticket_Statistics_Report_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
            }
            catch (Exception ex)
            {
                // DEBUG: hiện lỗi chi tiết trên Output window và trả về content để thấy ngay
                System.Diagnostics.Debug.WriteLine("ExportReportExcel ERROR: " + ex.Message + " | " + ex.StackTrace);

                return Content($"<h1 style='color:red'>LỖI EXPORT REPORT</h1><p>{ex.Message}</p><pre>{ex.StackTrace}</pre>", "text/html");
            }
        }
    }
}