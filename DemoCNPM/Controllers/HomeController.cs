//using DemoCNPM.Hubs;
//using DemoCNPM.Models;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.SignalR;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Internal;
//using System.Diagnostics;

//namespace DemoCNPM.Controllers
//{
//    public class HomeController : Controller
//    {
//        private readonly Data.MyDbContext _context;
//        private readonly IHubContext<DashboardHub> _hubContext;

//        public HomeController(Data.MyDbContext context, IHubContext<DashboardHub> hubContext)
//        {
//            _context = context;
//            _hubContext = hubContext;
//        }

//        // Trang Dashboard chính
//        public IActionResult Index()
//        {
//            return View();
//        }

//        // API ð? JavaScript g?i l?y s? li?u m?i nh?t
//        [HttpGet]
//        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
//        //public async Task<IActionResult> GetStats()
//        //{
//        //    var today = DateTime.Today;
//        //    var sevenDaysLater = today.AddDays(7);

//        //    try
//        //    {
//        //        // QUAN TR?NG: await t?ng cái m?t, KHÔNG dùng Task.WhenAll
//        //        // Ð?ng dùng Task.WhenAll cho DbContext
//        //           // H?y await t?ng d?ng m?t nhý dý?i ðây:

//        //        var count = await _context.VeGuiXes.CountAsync(v => v.TrangThai == 1);

//        //        var totalLuot = await _context.VeGuiXes
//        //            .Where(v => v.GioRa.HasValue && v.GioRa.Value.Date == today && !v.LaVeThang)
//        //            .SumAsync(v => (double?)v.TongTien) ?? 0;

//        //        var totalThang = await _context.HoaDonVeThangs
//        //            .Where(h => h.NgayThanhToan.Date == today)
//        //            .SumAsync(h => (double?)h.SoTien) ?? 0;

//        //        var veThangHieuLuc = await _context.VeThangs
//        //            .CountAsync(h => h.NgayHetHan >= today);

//        //        var veSapHet = await _context.VeThangs
//        //            .CountAsync(h => h.NgayHetHan >= today && h.NgayHetHan <= sevenDaysLater);

//        //        // Sau ðó m?i tr? v? k?t qu?
//        //        return Json(new
//        //        {
//        //            xeDangGui = count,
//        //            doanhThu = (totalLuot + totalThang).ToString("N0") + " ð",
//        //            veThang = veThangHieuLuc,
//        //            veSapHet = veSapHet
//        //        });
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        // N?u có l?i th? tr? v? l?i 500 ð? debug cho d?
//        //        return StatusCode(500, ex.Message);
//        //    }
//        //}
//        // Tiêm IDbContextFactory vào Constructor thay v? DbContext thông thý?ng
//        // private readonly IDbContextFactory<YourDbContext> _contextFactory;

//        [HttpGet]
//        public async Task<IActionResult> GetStats()
//        {
//            try
//            {
//                var today = DateTime.Today;
//                var sevenDaysLater = today.AddDays(7);

//                // Ch?y tu?n t? ð? b?o v? DbContext (An toàn nh?t)
//                var xeDangGui = await _context.VeGuiXes.CountAsync(v => v.TrangThai == 1);

//                var totalLuot = await _context.VeGuiXes
//                    .Where(v => v.GioRa.HasValue && v.GioRa.Value.Date == today && !v.LaVeThang)
//                    .SumAsync(v => (double?)v.TongTien) ?? 0;

//                var totalThang = await _context.HoaDonVeThangs
//                    .Where(h => h.NgayThanhToan.Date == today)
//                    .SumAsync(h => (double?)h.SoTien) ?? 0;

//                var veThangHieuLuc = await _context.VeThangs
//                    .CountAsync(h => h.NgayHetHan >= today);

//                var veSapHet = await _context.VeThangs
//                    .CountAsync(h => h.NgayHetHan >= today && h.NgayHetHan <= sevenDaysLater);

//                // Tr? v? JSON s?ch s? ð? JavaScript d? x? l?
//                return Json(new
//                {
//                    xeDangGui = xeDangGui,
//                    doanhThu = (totalLuot + totalThang).ToString("N0"), // Ch? g?i s?, ðõn v? "ð" ð? JS thêm vào
//                    veThang = veThangHieuLuc,
//                    veSapHet = veSapHet
//                });
//            }
//            catch (Exception ex)
//            {
//                // Tr? v? giá tr? m?c ð?nh 0 thay v? l?i 500 ð? giao di?n không b? v? ch?
//                return Json(new { xeDangGui = 0, doanhThu = "0", veThang = 0, veSapHet = 0, error = ex.Message });
//            }
//        }

//        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
//        public IActionResult Error()
//        {
//            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
//        }
//    }
//}
using DemoCNPM.Hubs;
using DemoCNPM.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using System.Diagnostics;

namespace DemoCNPM.Controllers
{
    public class HomeController : Controller
    {
        private readonly Data.MyDbContext _context;
        private readonly IHubContext<DashboardHub> _hubContext;

        public HomeController(Data.MyDbContext context, IHubContext<DashboardHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        // Trang Dashboard chính
        public IActionResult Index()
        {
            return View();
        }

        // API ð? JavaScript g?i l?y s? li?u m?i nh?t
        [HttpGet]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        //public async Task<IActionResult> GetStats()
        //{
        //    var today = DateTime.Today;
        //    var sevenDaysLater = today.AddDays(7);

        //    try
        //    {
        //        // QUAN TR?NG: await t?ng cái m?t, KHÔNG dùng Task.WhenAll
        //        // Ð?ng dùng Task.WhenAll cho DbContext
        //           // H?y await t?ng d?ng m?t nhý dý?i ðây:

        //        var count = await _context.VeGuiXes.CountAsync(v => v.TrangThai == 1);

        //        var totalLuot = await _context.VeGuiXes
        //            .Where(v => v.GioRa.HasValue && v.GioRa.Value.Date == today && !v.LaVeThang)
        //            .SumAsync(v => (double?)v.TongTien) ?? 0;

        //        var totalThang = await _context.HoaDonVeThangs
        //            .Where(h => h.NgayThanhToan.Date == today)
        //            .SumAsync(h => (double?)h.SoTien) ?? 0;

        //        var veThangHieuLuc = await _context.VeThangs
        //            .CountAsync(h => h.NgayHetHan >= today);

        //        var veSapHet = await _context.VeThangs
        //            .CountAsync(h => h.NgayHetHan >= today && h.NgayHetHan <= sevenDaysLater);

        //        // Sau ðó m?i tr? v? k?t qu?
        //        return Json(new
        //        {
        //            xeDangGui = count,
        //            doanhThu = (totalLuot + totalThang).ToString("N0") + " ð",
        //            veThang = veThangHieuLuc,
        //            veSapHet = veSapHet
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        // N?u có l?i th? tr? v? l?i 500 ð? debug cho d?
        //        return StatusCode(500, ex.Message);
        //    }
        //}
        // Tiêm IDbContextFactory vào Constructor thay v? DbContext thông thý?ng
        // private readonly IDbContextFactory<YourDbContext> _contextFactory;

        //[HttpGet]
        //public async Task<IActionResult> GetStats()
        //{
        //    try
        //    {
        //        var today = DateTime.Today;
        //        var sevenDaysLater = today.AddDays(7);

        //        // Ch?y tu?n t? ð? b?o v? DbContext (An toàn nh?t)
        //        var xeDangGui = await _context.VeGuiXes.CountAsync(v => v.TrangThai == 1);

        //        var totalLuot = await _context.VeGuiXes
        //            .Where(v => v.GioRa.HasValue && v.GioRa.Value.Date == today && !v.LaVeThang)
        //            .SumAsync(v => (double?)v.TongTien) ?? 0;

        //        var totalThang = await _context.HoaDonVeThangs
        //            .Where(h => h.NgayThanhToan.Date == today)
        //            .SumAsync(h => (double?)h.SoTien) ?? 0;

        //        var veThangHieuLuc = await _context.VeThangs
        //            .CountAsync(h => h.NgayHetHan >= today);

        //        var veSapHet = await _context.VeThangs
        //            .CountAsync(h => h.NgayHetHan >= today && h.NgayHetHan <= sevenDaysLater);

        //        // Tr? v? JSON s?ch s? ð? JavaScript d? x? l?
        //        return Json(new
        //        {
        //            xeDangGui = xeDangGui,
        //            doanhThu = (totalLuot + totalThang).ToString("N0"), // Ch? g?i s?, ðõn v? "ð" ð? JS thêm vào
        //            veThang = veThangHieuLuc,
        //            veSapHet = veSapHet
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        // Tr? v? giá tr? m?c ð?nh 0 thay v? l?i 500 ð? giao di?n không b? v? ch?
        //        return Json(new { xeDangGui = 0, doanhThu = "0", veThang = 0, veSapHet = 0, error = ex.Message });
        //    }
        //}

        [HttpGet]
        public async Task<IActionResult> GetStats()
        {
            try
            {
                var today = DateTime.Today;
                var sevenDaysLater = today.AddDays(7);

                // 1. S?A T?I ÐÂY: Ð?m d?a trên GioRa ð? tránh d? li?u ?o c?a c?t TrangThai
                // Ch? ð?m nh?ng xe chýa có gi? ra (v?n ðang trong b?i)
                var xeDangGui = await _context.VeGuiXes.CountAsync(v => v.GioRa == null);

                // 2. Doanh thu lý?t (Vé l?)
                var totalLuot = await _context.VeGuiXes
                    .Where(v => v.GioRa.HasValue && v.GioRa.Value.Date == today && !v.LaVeThang)
                    .SumAsync(v => (double?)v.TongTien) ?? 0;

                // 3. Doanh thu vé tháng
                var totalThang = await _context.HoaDonVeThangs
                    .Where(h => h.NgayThanhToan.Date == today)
                    .SumAsync(h => (double?)h.SoTien) ?? 0;

                var veThangHieuLuc = await _context.VeThangs
                    .CountAsync(h => h.NgayHetHan >= today);

                var veSapHet = await _context.VeThangs
                    .CountAsync(h => h.NgayHetHan >= today && h.NgayHetHan <= sevenDaysLater);

                return Json(new
                {
                    xeDangGui = xeDangGui,
                    doanhThu = (totalLuot + totalThang).ToString("N0"),
                    veThang = veThangHieuLuc,
                    veSapHet = veSapHet
                });
            }
            catch (Exception ex)
            {
                return Json(new { xeDangGui = 0, doanhThu = "0", veThang = 0, veSapHet = 0, error = ex.Message });
            }
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
