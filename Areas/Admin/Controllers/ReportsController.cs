using System;
using System.Linq;
using System.Web.Mvc;
using ProjectBanHang.Models;
using System.Collections.Generic;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace ProjectBanHang.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ReportsController : Controller
    {
        private readonly ProDBContext db = new ProDBContext();

        // GET: Admin/Reports
        public ActionResult Index(ReportFilterModel filter)
        {
            var confirmedOrders = db.Orders
                .Where(o => o.Status == "Confirmed")
                .ToList();

            // Áp dụng bộ lọc
            if (filter.StartDate.HasValue)
                confirmedOrders = confirmedOrders.Where(o => o.CreatedDate >= filter.StartDate).ToList();
            if (filter.EndDate.HasValue)
                confirmedOrders = confirmedOrders.Where(o => o.CreatedDate <= filter.EndDate.Value.AddDays(1)).ToList();
            if (filter.TimeFilter == "day")
                confirmedOrders = confirmedOrders.Where(o => o.CreatedDate.Value.Date == DateTime.Today).ToList();
            else if (filter.TimeFilter == "week")
            {
                var startOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
                confirmedOrders = confirmedOrders.Where(o => o.CreatedDate >= startOfWeek).ToList();
            }
            else if (filter.TimeFilter == "month")
                confirmedOrders = confirmedOrders.Where(o => o.CreatedDate.Value.Month == DateTime.Today.Month && o.CreatedDate.Value.Year == DateTime.Today.Year).ToList();

            decimal totalRevenue = confirmedOrders.Sum(o => o.TotalAmount);
            int totalOrders = confirmedOrders.Count;
            DateTime startDate = confirmedOrders.Any() ? confirmedOrders.Min(o => o.CreatedDate) ?? DateTime.Now : DateTime.Now;
            DateTime endDate = confirmedOrders.Any() ? confirmedOrders.Max(o => o.CreatedDate) ?? DateTime.Now : DateTime.Now;

            // Dữ liệu cho biểu đồ
            var revenueByDay = confirmedOrders
                .GroupBy(o => o.CreatedDate.Value.Date)
                .Select(g => new { Date = g.Key, Revenue = g.Sum(o => o.TotalAmount) })
                .OrderBy(x => x.Date)
                .ToList();

            ViewBag.TotalRevenue = totalRevenue;
            ViewBag.TotalOrders = totalOrders;
            ViewBag.StartDate = startDate.ToString("dd/MM/yyyy");
            ViewBag.EndDate = endDate.ToString("dd/MM/yyyy");
            ViewBag.RevenueData = revenueByDay.Select(r => new object[] { r.Date.ToString("dd/MM/yyyy"), r.Revenue }).ToList();
            ViewBag.Filter = filter;

            return View(confirmedOrders);
        }

        // GET: Admin/Reports/DownloadReport
        public ActionResult DownloadReport(ReportFilterModel filter)
        {
            var confirmedOrders = db.Orders
                .Where(o => o.Status == "Confirmed")
                .ToList();

            if (filter.StartDate.HasValue)
                confirmedOrders = confirmedOrders.Where(o => o.CreatedDate >= filter.StartDate).ToList();
            if (filter.EndDate.HasValue)
                confirmedOrders = confirmedOrders.Where(o => o.CreatedDate <= filter.EndDate.Value.AddDays(1)).ToList();
            if (filter.TimeFilter == "day")
                confirmedOrders = confirmedOrders.Where(o => o.CreatedDate.Value.Date == DateTime.Today).ToList();
            else if (filter.TimeFilter == "week")
            {
                var startOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
                confirmedOrders = confirmedOrders.Where(o => o.CreatedDate >= startOfWeek).ToList();
            }
            else if (filter.TimeFilter == "month")
                confirmedOrders = confirmedOrders.Where(o => o.CreatedDate.Value.Month == DateTime.Today.Month && o.CreatedDate.Value.Year == DateTime.Today.Year).ToList();

            decimal totalRevenue = confirmedOrders.Sum(o => o.TotalAmount);

            // Tạo file PDF
            MemoryStream memoryStream = new MemoryStream();
            Document document = new Document(PageSize.A4, 36, 36, 36, 36); // Thêm lề
            PdfWriter writer = PdfWriter.GetInstance(document, memoryStream);
            document.Open();

            // Font hỗ trợ tiếng Việt
            BaseFont baseFont = BaseFont.CreateFont("C:\\Windows\\Fonts\\times.ttf", BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
            Font titleFont = new Font(baseFont, 16, Font.BOLD, BaseColor.BLACK);
            Font normalFont = new Font(baseFont, 12, Font.NORMAL, BaseColor.BLACK);
            Font boldFont = new Font(baseFont, 12, Font.BOLD, BaseColor.BLACK);

            // Tiêu đề chính
            Paragraph title = new Paragraph("BÁO CÁO DOANH THU", titleFont);
            title.Alignment = Element.ALIGN_CENTER;
            title.SpacingAfter = 10f;
            document.Add(title);

            // Đường kẻ phân cách
            PdfPTable lineTable = new PdfPTable(1);
            lineTable.WidthPercentage = 100;
            PdfPCell lineCell = new PdfPCell(new Phrase(""));
            lineCell.BorderWidth = 0;
            lineCell.BorderWidthTop = 2;
            lineCell.BorderColorTop = new BaseColor(42, 157, 143); // Màu #2a9d8f
            lineTable.AddCell(lineCell);
            document.Add(lineTable);
            document.Add(new Paragraph("\n"));

            // Thông tin tổng quan
            Paragraph reportDate = new Paragraph($"Ngày tạo: {DateTime.Now.ToString("dd/MM/yyyy HH:mm")}", normalFont);
            reportDate.Alignment = Element.ALIGN_RIGHT;
            document.Add(reportDate);

            document.Add(new Paragraph($"Tổng doanh thu: {totalRevenue.ToString("N0")}đ", boldFont));
            document.Add(new Paragraph($"Số lượng đơn hàng: {confirmedOrders.Count}", normalFont));

            string startDateStr = confirmedOrders.Any() && confirmedOrders.Min(o => o.CreatedDate).HasValue
                ? confirmedOrders.Min(o => o.CreatedDate).Value.ToString("dd/MM/yyyy")
                : "N/A";
            string endDateStr = confirmedOrders.Any() && confirmedOrders.Max(o => o.CreatedDate).HasValue
                ? confirmedOrders.Max(o => o.CreatedDate).Value.ToString("dd/MM/yyyy")
                : "N/A";
            document.Add(new Paragraph($"Thời gian: Từ {startDateStr} đến {endDateStr}", normalFont));

            document.Add(new Paragraph("\n"));

            // Bảng chi tiết đơn hàng
            Paragraph tableTitle = new Paragraph("CHI TIẾT ĐƠN HÀNG", boldFont);
            tableTitle.SpacingBefore = 10f;
            tableTitle.SpacingAfter = 5f;
            document.Add(tableTitle);

            PdfPTable table = new PdfPTable(4);
            table.WidthPercentage = 100;
            float[] widths = new float[] { 1f, 2f, 1.5f, 1.5f };
            table.SetWidths(widths);

            // Tiêu đề bảng
            PdfPCell headerCell;
            string[] headers = { "Mã đơn hàng", "Ngày đặt hàng", "Tổng cộng", "Trạng thái" };
            foreach (var header in headers)
            {
                headerCell = new PdfPCell(new Phrase(header, boldFont));
                headerCell.BackgroundColor = new BaseColor(42, 157, 143); // Màu #2a9d8f
                headerCell.HorizontalAlignment = Element.ALIGN_CENTER;
                headerCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                headerCell.Padding = 5;
                table.AddCell(headerCell);
            }

            // Dữ liệu bảng
            foreach (var order in confirmedOrders)
            {
                table.AddCell(new PdfPCell(new Phrase(order.Id.ToString(), normalFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(order.CreatedDate?.ToString("dd/MM/yyyy HH:mm") ?? "N/A", normalFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(order.TotalAmount.ToString("N0") + "đ", normalFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(order.Status, normalFont)) { Padding = 5 });
            }

            document.Add(table);

            // Footer (thêm khoảng cách và dòng chữ nhỏ)
            Paragraph footer = new Paragraph("Báo cáo được tạo tự động bởi ProjectBanHang", normalFont);
            footer.Alignment = Element.ALIGN_CENTER;
            footer.SpacingBefore = 20f;
            document.Add(footer);

            document.Close();

            byte[] bytes = memoryStream.ToArray();
            memoryStream.Close();

            return File(bytes, "application/pdf", $"Revenue_Report_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}