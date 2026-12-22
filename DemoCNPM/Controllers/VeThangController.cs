using DemoCNPM.Data;
using DemoCNPM.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DemoCNPM.Controllers
{

    public class VeThangController : Controller
    {
        private readonly MyDbContext _context;

        // Khai báo context thông qua Constructor
        public VeThangController(MyDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult GetTicketDetail(int id)
        {
            var ve = _context.VeThangs
        .Include(v => v.LoaiXe)
        .FirstOrDefault(v => v.MaVeThang == id);

            if (ve == null) return Json(new { success = false, message = "Không tìm thấy vé" });

            // Logic: Nếu ngày hiện tại vượt quá ngày hết hạn thì mới là true (Hết hạn)
            bool checkHetHan = DateTime.Now.Date > ve.NgayHetHan.Date;

            return Json(new
            {
                success = true,
                hoten = ve.TenKhachHang ?? "Chưa có tên",
                sdt = ve.SoDienThoai ?? "Chưa có SĐT",
                bienso = ve.BienSoXe,
                loaixe = ve.LoaiXe?.TenLoai ?? "Không xác định",
                ngayhh = ve.NgayHetHan.ToString("dd/MM/yyyy"),
                isexpired = checkHetHan
            });
        }
        //[HttpPost]
        //public IActionResult DeleteTicket(int id) 
        //{
        //    try
        //    {
        //        var ve = _context.VeThangs.FirstOrDefault(v => v.MaVeThang == id);
        //        if (ve == null) return Json(new { success = false, message = "Vé không tồn tại" });

        //        _context.VeThangs.Remove(ve);
        //        _context.SaveChanges();

        //        return Json(new { success = true, message = "Xóa vé thành công" });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, message = "Lỗi hệ thống: " + ex.Message });
        //    }

        //}
        [HttpPost]
        public async Task<IActionResult> DeleteTicket(int id)
        {
            try
            {
                var ve = await _context.VeThangs.FindAsync(id);
                if (ve == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy vé tháng này!" });
                }

                // BƯỚC QUAN TRỌNG: Tìm và xóa tất cả hóa đơn liên quan đến vé này
                var hoaDonsLienQuan = _context.HoaDonVeThangs.Where(h => h.MaVeThang == id);
                if (hoaDonsLienQuan.Any())
                {
                    _context.HoaDonVeThangs.RemoveRange(hoaDonsLienQuan);
                }

                // Sau khi dọn sạch hóa đơn, mới tiến hành xóa vé
                _context.VeThangs.Remove(ve);

                // Lưu thay đổi vào DB
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Đã xóa vé và lịch sử hóa đơn thành công!" });
            }
            catch (Exception ex)
            {
                // Log lỗi nếu cần: console.log(ex.InnerException?.Message);
                return Json(new { success = false, message = "Lỗi hệ thống: " + ex.Message });
            }
        }
        //[HttpPost]
        //public async Task<IActionResult> GiaHanVe(int maVeThang, int soThang)
        //{
        //    // Sử dụng Transaction để đảm bảo nếu lưu lỗi 1 bảng thì bảng kia không bị ảnh hưởng
        //    using (var transaction = await _context.Database.BeginTransactionAsync())
        //    {
        //        try
        //        {
        //            // 1. Tìm vé tháng
        //            var ve = await _context.VeThangs.FirstOrDefaultAsync(v => v.MaVeThang == maVeThang);
        //            if (ve == null)
        //            {
        //                return Json(new { success = false, message = "Không tìm thấy vé tháng này!" });
        //            }

        //            // 2. Logic cộng dồn ngày hết hạn
        //            // Nếu còn hạn: Cộng tiếp từ ngày hết hạn cũ. Nếu hết hạn: Cộng từ hôm nay.
        //            DateTime ngayBatDau = (ve.NgayHetHan > DateTime.Now) ? ve.NgayHetHan : DateTime.Now;
        //            DateTime ngayHetHanMoi = ngayBatDau.AddMonths(soThang);

        //            // Cập nhật vào bảng VeThang
        //            ve.NgayHetHan = ngayHetHanMoi;

        //            // 3. Tính tiền (Ví dụ: 100,000đ/tháng)
        //            decimal donGia = 100000;
        //            decimal tongTien = donGia * soThang;

        //            // 4. Tạo bản ghi hóa đơn lịch sử
        //            var hoaDon = new HoaDonVeThang
        //            {
        //                MaVeThang = maVeThang,
        //                NgayThanhToan = DateTime.Now,
        //                SoTien = tongTien,
        //                SoThangGiaHan = soThang
        //            };

        //            _context.HoaDonVeThangs.Add(hoaDon);

        //            // 5. Lưu tất cả thay đổi vào Database
        //            await _context.SaveChangesAsync();

        //            // Xác nhận hoàn tất giao dịch
        //            await transaction.CommitAsync();

        //            return Json(new
        //            {
        //                success = true,
        //                message = "Gia hạn thành công!",
        //                newExpiry = ngayHetHanMoi.ToString("dd/MM/yyyy"),
        //                totalMoney = tongTien.ToString("N0") + "đ"
        //            });
        //        }
        //        catch (Exception ex)
        //        {
        //            // Nếu có bất kỳ lỗi gì, hủy bỏ các thay đổi đã thực hiện trong transaction này
        //            await transaction.RollbackAsync();
        //            return Json(new { success = false, message = "Lỗi hệ thống: " + ex.Message });
        //        }
        //    }
        //}
        //[HttpPost]
        //public async Task<IActionResult> GiaHanVe(int maVeThang, int soThang)
        //{
        //    // Tạo chiến lược thực thi để hỗ trợ Transaction khi có cơ chế Retry
        //    var strategy = _context.Database.CreateExecutionStrategy();

        //    return await strategy.ExecuteAsync(async () =>
        //    {
        //        using (var transaction = await _context.Database.BeginTransactionAsync())
        //        {
        //            try
        //            {
        //                // 1. Tìm vé tháng
        //                var ve = await _context.VeThangs.FirstOrDefaultAsync(v => v.MaVeThang == maVeThang);
        //                if (ve == null) return Json(new { success = false, message = "Không tìm thấy vé!" });

        //                // 2. Tính toán ngày mới
        //                DateTime ngayBatDau = (ve.NgayHetHan > DateTime.Now) ? ve.NgayHetHan : DateTime.Now;
        //                DateTime ngayHetHanMoi = ngayBatDau.AddMonths(soThang);
        //                ve.NgayHetHan = ngayHetHanMoi;

        //                // 3. Tạo hóa đơn gia hạn
        //                var hoaDon = new HoaDonVeThang
        //                {
        //                    MaVeThang = maVeThang,
        //                    NgayThanhToan = DateTime.Now,
        //                    SoTien = 100000 * soThang, // Chỉnh sửa đơn giá nếu cần
        //                    SoThangGiaHan = soThang
        //                };

        //                _context.HoaDonVeThangs.Add(hoaDon);

        //                // 4. Lưu thay đổi
        //                await _context.SaveChangesAsync();
        //                await transaction.CommitAsync();

        //                return Json(new
        //                {
        //                    success = true,
        //                    message = "Gia hạn thành công!",
        //                    newExpiry = ngayHetHanMoi.ToString("dd/MM/yyyy")
        //                });
        //            }
        //            catch (Exception ex)
        //            {
        //                await transaction.RollbackAsync();
        //                return Json(new { success = false, message = "Lỗi hệ thống: " + ex.Message });
        //            }
        //        }
        //    });
        //}
        [HttpPost]
        public async Task<IActionResult> GiaHanVe(int maVeThang, int soThang)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                using (var transaction = await _context.Database.BeginTransactionAsync())
                {
                    try
                    {
                        // 1. Tìm vé và nạp kèm thông tin Loại Xe để lấy giá tiền
                        var ve = await _context.VeThangs
                            .Include(v => v.LoaiXe)
                            .FirstOrDefaultAsync(v => v.MaVeThang == maVeThang);

                        if (ve == null) return Json(new { success = false, message = "Không tìm thấy vé!" });
                        if (ve.LoaiXe == null) return Json(new { success = false, message = "Dữ liệu loại xe bị thiếu!" });

                        // 2. Cập nhật ngày hết hạn
                        DateTime ngayBatDau = (ve.NgayHetHan > DateTime.Now) ? ve.NgayHetHan : DateTime.Now;
                        DateTime ngayHetHanMoi = ngayBatDau.AddMonths(soThang);
                        ve.NgayHetHan = ngayHetHanMoi;

                        // 3. TÍNH TIỀN THEO LOẠI XE
                        // Giả sử bảng LoaiXe của bạn có cột là GiaThang hoặc GiaGuiThang
                        decimal giaTheoLoaiXe = ve.LoaiXe.GiaThang;
                        decimal tongTien = giaTheoLoaiXe * soThang;

                        // 4. Lưu hóa đơn
                        var hoaDon = new HoaDonVeThang
                        {
                            MaVeThang = maVeThang,
                            NgayThanhToan = DateTime.Now,
                            SoTien = tongTien, // Lưu số tiền đã tính theo loại xe
                            SoThangGiaHan = soThang
                        };

                        _context.HoaDonVeThangs.Add(hoaDon);
                        await _context.SaveChangesAsync();
                        await transaction.CommitAsync();

                        return Json(new
                        {
                            success = true,
                            message = $"Gia hạn thành công cho xe {ve.BienSoXe}!",
                            newExpiry = ngayHetHanMoi.ToString("dd/MM/yyyy"),
                            totalPrice = tongTien.ToString("N0") + " VNĐ"
                        });
                    }
                    catch (Exception ex)
                    {
                        await transaction.RollbackAsync();
                        return Json(new { success = false, message = "Lỗi: " + ex.Message });
                    }
                }
            });
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
