using DemoCNPM.Data;
using DemoCNPM.Hubs;
using DemoCNPM.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DemoCNPM.Controllers
{
    public class ReportController : Controller
    {
        private readonly MyDbContext _context;
        public ReportController(MyDbContext context)
        {
            _context = context;
        }
        public IActionResult ExportExcel()
        {
            return View();
        }
        //public async Task<IActionResult> ExportExcel(DateTime? startDate, DateTime? endDate)
        //{
        //    var model = new DoanhThuViewModel
        //    {
        //        DanhSachGiaoDich = new List<GiaoDichDetail>(),
        //        TongDoanhThu = 0
        //    };

        //    if (startDate.HasValue && endDate.HasValue)
        //    {
        //        // 1. Lấy dữ liệu từ 2 bảng
        //        var veLe = await _context.VeGuiXes
        //            .Where(v => v.GioRa >= startDate && v.GioRa <= endDate)
        //            .Select(v => new GiaoDichDetail { MaGD = "VL" + v.MaLuotGui, ThoiGian = v.GioRa ?? DateTime.Now, SoTien = v.TongTien }).ToListAsync();

        //        var veThang = await _context.HoaDonVeThangs
        //            .Where(h => h.NgayThanhToan >= startDate && h.NgayThanhToan <= endDate)
        //            .Select(h => new GiaoDichDetail { MaGD = "VT" + h.MaHoaDon, ThoiGian = h.NgayThanhToan, SoTien = h.SoTien }).ToListAsync();

        //        // 2. Gộp và tính tổng
        //        model.DanhSachGiaoDich = veLe.Concat(veThang).OrderByDescending(x => x.ThoiGian).ToList();
        //        model.TongDoanhThu = model.DanhSachGiaoDich.Sum(x => x.SoTien);
        //    }

        //    return View(model);
        //}
        [HttpGet]
        public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate)
        {
            var model = new DoanhThuViewModel
            {
                DanhSachGiaoDich = new List<GiaoDichDetail>(), // Khởi tạo để không bị lỗi Null ở View
                TongDoanhThu = 0
            };

            if (startDate.HasValue && endDate.HasValue)
            {
                model.DanhSachGiaoDich = await GetGiaoDichData(startDate.Value, endDate.Value);
                model.TongDoanhThu = model.DanhSachGiaoDich.Sum(x => x.SoTien);
            }

            return View(model);
        }

        //[HttpGet]
        //public async Task<IActionResult> ExportExcel(DateTime startDate, DateTime endDate)
        //{
        //    // Fix lỗi gạch đỏ dòng đầu và lỗi license
        //    //OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
        //    // Thay thế toàn bộ dòng cũ bằng dòng viết đầy đủ này:

        //    var finalData = await GetGiaoDichData(startDate, endDate);

        //    using (var package = new OfficeOpenXml.ExcelPackage())
        //    {
        //        var worksheet = package.Workbook.Worksheets.Add("BaoCaoDoanhThu");

        //        // Header chuyên nghiệp
        //        string[] headers = { "Mã GD", "Thời Gian", "Loại Vé", "Biển Số", "Hình Thức", "Số Tiền" };
        //        for (int i = 0; i < headers.Length; i++)
        //        {
        //            worksheet.Cells[1, i + 1].Value = headers[i];
        //            worksheet.Cells[1, i + 1].Style.Font.Bold = true;
        //        }

        //        // Đổ dữ liệu (Tránh lỗi ra file .txt)
        //        int row = 2;
        //        foreach (var item in finalData)
        //        {
        //            worksheet.Cells[row, 1].Value = item.MaGD;
        //            worksheet.Cells[row, 2].Value = item.ThoiGian.ToString("dd/MM/yyyy HH:mm");
        //            worksheet.Cells[row, 3].Value = item.LoaiVe;
        //            worksheet.Cells[row, 4].Value = item.BienSo;
        //            worksheet.Cells[row, 5].Value = item.HinhThuc;
        //            worksheet.Cells[row, 6].Value = item.SoTien;
        //            worksheet.Cells[row, 6].Style.Numberformat.Format = "#,##0";
        //            row++;
        //        }

        //        worksheet.Cells.AutoFitColumns();
        //        var stream = new MemoryStream();
        //        package.SaveAs(stream);
        //        stream.Position = 0;

        //        return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"BaoCao_ tu_{startDate:ddMMyyyy}_den_{endDate:ddMMyyyy}.xlsx");
        //    }
        //}
        [HttpGet]
        public async Task<IActionResult> ExportExcel(DateTime startDate, DateTime endDate)
        {

            var finalData = await GetGiaoDichData(startDate, endDate);

            using (var package = new OfficeOpenXml.ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("BaoCaoDoanhThu");
                worksheet.Cells.Style.Font.Name = "Times New Roman";
                worksheet.Cells.Style.Font.Size = 13;

                // --- 2. TẠO THANH TIÊU ĐỀ NỀN VÀNG (Dòng 1) ---
                using (var range = worksheet.Cells["A1:F1"])
                {
                    range.Merge = true; // Trộn ô từ cột A đến F
                    range.Value = "BÁO CÁO DOANH THU";
                    range.Style.Font.Bold = true;
                    range.Style.Font.Size = 20;
                    range.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                    // Đổ màu nền vàng
                    range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.Yellow);

                    // Thêm viền cho thanh tiêu đề
                    range.Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                }

                // --- 3. HEADER BẢNG (Dòng 2) ---
                string[] headers = { "Mã GD", "Thời Gian", "Loại Vé", "Biển Số", "Hình Thức", "Số Tiền" };
                for (int i = 0; i < headers.Length; i++)
                {
                    var cell = worksheet.Cells[2, i + 1];
                    cell.Value = headers[i];
                    cell.Style.Font.Bold = true;
                    cell.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    cell.Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                }

                // --- 4. ĐỔ DỮ LIỆU (Bắt đầu từ dòng 3) ---
                int row = 3;
                foreach (var item in finalData)
                {
                    worksheet.Cells[row, 1].Value = item.MaGD;
                    worksheet.Cells[row, 2].Value = item.ThoiGian.ToString("dd/MM/yyyy HH:mm");
                    worksheet.Cells[row, 3].Value = item.LoaiVe;
                    worksheet.Cells[row, 4].Value = item.BienSo;
                    worksheet.Cells[row, 5].Value = item.HinhThuc;
                    worksheet.Cells[row, 6].Value = item.SoTien;
                    worksheet.Cells[row, 6].Style.Numberformat.Format = "#,##0";

                    // Thêm viền cho từng ô dữ liệu
                    for (int col = 1; col <= 6; col++)
                    {
                        worksheet.Cells[row, col].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    }
                    row++;
                }

                // --- 5. DÒNG TỔNG DOANH THU Ở CUỐI FILE ---
                decimal tongCong = finalData.Sum(x => x.SoTien);

                // Trộn ô từ A đến E để ghi chữ "Tổng cộng"
                var totalLabelRange = worksheet.Cells[row, 1, row, 5];
                totalLabelRange.Merge = true;
                totalLabelRange.Value = $"Tổng doanh thu từ {startDate:dd/MM/yyyy} đến {endDate:dd/MM/yyyy}:";
                totalLabelRange.Style.Font.Bold = true;
                totalLabelRange.Style.Font.Size = 15;
                totalLabelRange.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                totalLabelRange.Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);

                // Ô hiển thị số tiền tổng
                var totalValueCell = worksheet.Cells[row, 6];
                totalValueCell.Value = tongCong;
                totalValueCell.Style.Font.Bold = true;
                totalValueCell.Style.Numberformat.Format = "#,##0";
                totalValueCell.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                totalValueCell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray); // Tô xám nhẹ cho nổi bật
                totalValueCell.Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);

                worksheet.Cells.AutoFitColumns();
                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"BaoCao_tu_{startDate:ddMMyyyy}_den_{endDate:ddMMyyyy}.xlsx");
            }
        }

        // Hàm dùng chung để lấy dữ liệu từ 2 bảng
        private async Task<List<GiaoDichDetail>> GetGiaoDichData(DateTime start, DateTime end)
        {
            var vangLai = await _context.VeGuiXes
                .Where(x => x.GioRa >= start && x.GioRa <= end)
                .Select(x => new GiaoDichDetail
                {
                    MaGD = "VL" + x.MaLuotGui,
                    ThoiGian = x.GioRa ?? DateTime.Now,
                    LoaiVe = x.LaVeThang ? "Vé Tháng" : "Vé Lượt",
                    BienSo = x.BienSoVao,
                    HinhThuc = "Tiền mặt",
                    SoTien = x.TongTien
                }).ToListAsync();

            var veThang = await _context.HoaDonVeThangs
                .Where(x => x.NgayThanhToan >= start && x.NgayThanhToan <= end)
                .Select(x => new GiaoDichDetail
                {
                    MaGD = "VT" + x.MaHoaDon,
                    ThoiGian = x.NgayThanhToan,
                    LoaiVe = "Gia hạn vé",
                    BienSo = "Hệ thống",
                    HinhThuc = "Chuyển khoản",
                    SoTien = x.SoTien
                }).ToListAsync();

            return vangLai.Concat(veThang).OrderByDescending(x => x.ThoiGian).ToList();
        }
        //public IActionResult Index()
        //{
        //    return View();
        //}
    }
}
