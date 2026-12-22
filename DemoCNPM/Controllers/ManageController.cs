//using DemoCNPM.Data;
//using DemoCNPM.Hubs;
//using DemoCNPM.Models;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using Microsoft.AspNetCore.SignalR;
//using Microsoft.EntityFrameworkCore;

//namespace DemoCNPM.Controllers
//{
//    public class ManageController : Controller
//    {
//        private readonly IHubContext<DashboardHub> _hubContext; // Khai báo ở đây

//        // Inject vào Constructor
//        public ManageController(MyDbContext context, IHubContext<DashboardHub> hubContext)
//        {
//            _context = context;
//            _hubContext = hubContext;
//        }
//        private readonly MyDbContext _context;

//        // 2. Hàm khởi tạo (Constructor) - ASP.NET Core sẽ tự động truyền DbContext vào đây
//        //public IActionResult Infor()
//        //{
//        //    ViewBag.LoaiXe = _context.LoaiXes.ToList();
//        //    ViewBag.ViTri = _context.ViTriDos.ToList();

//        //    // Danh sách xe đang trong bãi
//        //    var danhSach = _context.VeGuiXes
//        //        .Where(x => x.TrangThai == 1)
//        //        .OrderByDescending(x => x.GioVao)
//        //        .ToList();

//        //    return View(danhSach);
//        //}
//        // 3. Sử dụng trong các Action
//        //public async Task<IActionResult> Infor()
//        //{
//        //    // Bây giờ bạn có thể dùng _context thoải mái
//        //    var danhSachVe = await _context.VeGuiXes
//        //                            .Include(v => v.LoaiXe)
//        //                            .Include(v => v.ViTriDo)
//        //                            .ToListAsync();
//        //    return View(danhSachVe);
//        //}
//        //public IActionResult Infor()
//        //{
//        //    return View();
//        //}
//        // Trang chính (Ảnh 2 của bạn)
//        public async Task<IActionResult> Infor()
//        {
//            // 1. Lấy dữ liệu cho các dropdown list (Quan trọng!)
//            ViewBag.LoaiXe = await _context.LoaiXes.ToListAsync();
//            ViewBag.ViTri = await _context.ViTriDo.Where(v => v.TrangThai == true).ToListAsync();

//            // 2. Lấy danh sách xe đang hiển thị
//            var danhSach = await _context.VeGuiXes
//                .Include(v => v.LoaiXe)
//                .Include(v => v.ViTriDo)
//                .OrderByDescending(v => v.GioVao)
//                .ToListAsync();

//            // 3. Tính toán thống kê cho các thẻ Badge/Tab
//            ViewBag.TongSo = danhSach.Count;
//            ViewBag.DangGui = danhSach.Count(v => v.GioRa == null);
//            ViewBag.DaRa = ViewBag.TongSo - ViewBag.DangGui;

//            return View(danhSach);
//        }

//        [HttpPost]
//        public async Task<IActionResult> TaoVeAjax(VeGuiXe model)
//        {
//            try
//            {
//                // 1. XỬ LÝ RIÊNG CHO VÉ THÁNG (Giữ nguyên)
//                var veThangRaw = Request.Form["LaVeThang"].ToString();
//                model.LaVeThang = veThangRaw.ToLower().Contains("true");

//                // 2. Thiết lập thông tin vé + XỬ LÝ XE KHÔNG BIỂN SỐ
//                model.GioVao = DateTime.Now;
//                model.TrangThai = 1; // Đảm bảo Dashboard nhảy số

//                // THÊM VÀO ĐÂY: Nếu không nhập biển số, tự động tạo mã theo vị trí đỗ
//                if (string.IsNullOrWhiteSpace(model.BienSoVao))
//                {
//                    model.BienSoVao = "XD-" + model.MaViTri;
//                    // Ví dụ: Xe đạp đỗ vị trí 10 sẽ có "biển" là XD-10
//                }

//                _context.VeGuiXes.Add(model);

//                // 3. CẬP NHẬT TRẠNG THÁI VỊ TRÍ ĐỖ (Giữ nguyên)
//                var viTri = await _context.ViTriDos.FindAsync(model.MaViTri);
//                if (viTri != null)
//                {
//                    viTri.TrangThai = false;
//                    _context.Entry(viTri).State = EntityState.Modified;
//                }

//                // 4. Lưu tất cả thay đổi
//                await _context.SaveChangesAsync();
//                await _hubContext.Clients.All.SendAsync("UpdateDashboard");

//                // 5. Nạp lại ViewBag (Giữ nguyên)
//                ViewBag.LoaiXe = await _context.LoaiXes.ToListAsync();
//                ViewBag.ViTri = await _context.ViTriDos.ToListAsync();

//                // 6. Lấy danh sách mới nhất (Giữ nguyên)
//                var danhSachMoi = await _context.VeGuiXes
//                    .Include(v => v.ViTriDo)
//                    .OrderByDescending(v => v.GioVao)
//                    .ToListAsync();

//                // 7. Gửi số lượng về Header & SignalR (Giữ nguyên)
//                int tong = danhSachMoi.Count;
//                int dangGui = danhSachMoi.Count(v => v.GioRa == null);
//                int daRa = tong - dangGui;

//                Response.Headers.Add("X-Total-Count", tong.ToString());
//                Response.Headers.Add("X-Sending-Count", dangGui.ToString());
//                Response.Headers.Add("X-Exit-Count", daRa.ToString());

//                await _hubContext.Clients.All.SendAsync("UpdateDashboard");

//                return PartialView("_DanhSachXePartial", danhSachMoi);
//            }
//            catch (Exception ex)
//            {
//                var msg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
//                return BadRequest(msg);
//            }
//        }
//        [HttpPost]
//        public async Task<IActionResult> ThanhToanAjax(int id)
//        {
//            try
//            {
//                var ve = await _context.VeGuiXes
//                    .Include(v => v.LoaiXe)
//                    .Include(v => v.ViTriDo)
//                    .FirstOrDefaultAsync(v => v.MaLuotGui == id);

//                if (ve == null) return NotFound("Không tìm thấy vé!");

//                // 1. Logic tính tiền và cập nhật trạng thái
//                ve.GioRa = DateTime.Now;
//                var thoiGianGui = ve.GioRa.Value - ve.GioVao;
//                double soGio = Math.Ceiling(thoiGianGui.TotalHours);
//                if (soGio < 1) soGio = 1;

//                ve.TongTien = (decimal)(soGio * 5000); // Bạn có thể thay bằng ve.LoaiXe.GiaTien nếu có

//                if (ve.ViTriDo != null)
//                {
//                    ve.ViTriDo.TrangThai = true; // Giải phóng chỗ
//                }

//                // Lưu xuống Database
//                await _context.SaveChangesAsync();

//                // --- BẮT ĐẦU PHẦN SIGNALR ---
//                // Phát tín hiệu để trang Dashboard (Index của HomeController) tự cập nhật
//                if (_hubContext != null)
//                {
//                    await _hubContext.Clients.All.SendAsync("UpdateDashboard");
//                }
//                // --- KẾT THÚC PHẦN SIGNALR ---

//                // 2. Lấy lại danh sách cho trang hiện tại (Trang Quản lý xe)
//                var danhSach = await _context.VeGuiXes
//                    .Include(v => v.LoaiXe)
//                    .Include(v => v.ViTriDo)
//                    .OrderByDescending(v => v.GioVao)
//                    .ToListAsync();

//                int tong = danhSach.Count;
//                int dangGui = danhSach.Count(v => v.GioRa == null);

//                Response.Headers.Add("X-Total-Count", tong.ToString());
//                Response.Headers.Add("X-Sending-Count", dangGui.ToString());
//                Response.Headers.Add("X-Exit-Count", (tong - dangGui).ToString());

//                return PartialView("_DanhSachXePartial", danhSach);
//            }
//            catch (Exception ex)
//            {
//                return BadRequest("Lỗi thanh toán: " + ex.Message);
//            }
//        }
//        //public IActionResult Rev()
//        //{
//        //    return View();
//        //}
//        public async Task<IActionResult> Rev(DateTime? fromDate, DateTime? toDate)
//        {
//            // 1. Luôn lấy thời điểm hiện tại để tính toán Dashboard
//            var now = DateTime.Now;
//            var startOfMonth = new DateTime(now.Year, now.Month, 1);
//            var startOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek + (int)DayOfWeek.Monday);

//            // 2. Thiết lập khoảng thời gian LỌC cho danh sách (mặc định là tháng này)
//            var filterStart = fromDate?.Date ?? startOfMonth;
//            var filterEnd = toDate?.Date.AddDays(1).AddTicks(-1) ?? now.AddDays(1).AddTicks(-1);

//            // 3. Lấy DANH SÁCH GIAO DỊCH theo bộ lọc (Để hiện thị ở bảng dưới)
//            var luotData = await _context.VeGuiXes
//                .Where(v => v.GioRa >= filterStart && v.GioRa <= filterEnd && v.LaVeThang == false && v.TongTien > 0)
//                .Select(v => new GiaoDichDetail
//                {
//                    MaGD = "L" + v.MaLuotGui,
//                    ThoiGian = v.GioRa.Value,
//                    LoaiVe = "Vé lượt",
//                    BienSo = v.BienSoVao, //
//                    HinhThuc = "Tiền mặt",
//                    SoTien = v.TongTien
//                }).ToListAsync();

//            var thangData = await _context.HoaDonVeThangs
//                .Include(h => h.VeThang)
//                .Where(h => h.NgayThanhToan >= filterStart && h.NgayThanhToan <= filterEnd)
//                .Select(h => new GiaoDichDetail
//                {
//                    MaGD = "T" + h.MaHoaDon,
//                    ThoiGian = h.NgayThanhToan,
//                    LoaiVe = "Vé tháng",
//                    BienSo = h.VeThang != null ? h.VeThang.BienSoXe : "N/A", //
//                    HinhThuc = "Chuyển khoản",
//                    SoTien = h.SoTien
//                }).ToListAsync();

//            var danhSachHienThi = luotData.Concat(thangData).OrderByDescending(t => t.ThoiGian).ToList();

//            // 4. TÍNH TOÁN DOANH THU REAL-TIME (Lấy toàn bộ từ DB, không bị kẹt bởi bộ lọc filterStart/End)
//            // Tính tổng doanh thu từ đầu năm đến nay để phân loại ra Tuần/Tháng
//            var allIncome = await _context.VeGuiXes
//                .Where(v => v.GioRa != null && v.GioRa.Value.Year == now.Year && !v.LaVeThang)
//                .Select(v => new { ThoiGian = v.GioRa.Value, v.TongTien })
//                .Union(_context.HoaDonVeThangs
//                    .Where(h => h.NgayThanhToan.Year == now.Year)
//                    .Select(h => new { ThoiGian = h.NgayThanhToan, TongTien = h.SoTien }))
//                .ToListAsync();

//            var viewModel = new RevViewModel
//            {
//                DanhSachGiaoDich = danhSachHienThi,
//                TuanNay = allIncome.Where(x => x.ThoiGian >= startOfWeek).Sum(x => x.TongTien),
//                ThangNay = allIncome.Where(x => x.ThoiGian >= startOfMonth).Sum(x => x.TongTien),
//                NamNay = allIncome.Sum(x => x.TongTien),
//                PhanTramTuan = 5.2 // Có thể viết thêm logic so sánh với tuần trước tại đây
//            };

//            return View(viewModel);
//        }
//        //public IActionResult MonthlyTicket()
//        //{
//        //    return View();
//        //}
//        //public async Task<IActionResult> MonthlyTicket()
//        //{
//        //    DateTime today = DateTime.Now.Date;
//        //    DateTime warningThreshold = today.AddDays(7);

//        //    // 1. Chỉ truy vấn 1 lần duy nhất và lấy đủ các bảng liên quan
//        //    var tickets = await _context.VeThangs
//        //        .Include(v => v.LoaiXe)
//        //        .Include(v => v.HoaDonVeThangs) // Để lấy thông tin giá tiền từ hóa đơn
//        //        .OrderByDescending(v => v.NgayHetHan)
//        //        .ToListAsync();

//        //    // 2. Thống kê dựa trên danh sách đã lấy về (nhanh hơn truy vấn DB nhiều lần)
//        //    ViewBag.TotalTickets = tickets.Count;
//        //    ViewBag.ExpiringSoon = tickets.Count(t => t.NgayHetHan >= today && t.NgayHetHan <= warningThreshold);
//        //    ViewBag.Expired = tickets.Count(t => t.NgayHetHan < today);

//        //    // 3. Chuẩn bị dữ liệu cho SelectList trong Modal "Đăng ký vé mới"
//        //    // Đảm bảo "MaLoaiXe" và "TenLoai" viết đúng theo Model LoaiXe của bạn
//        //    ViewBag.MaLoaiXe = new SelectList(_context.LoaiXes, "MaLoaiXe", "TenLoai");

//        //    // 4. Trả về đúng biến tickets ban đầu
//        //    return View(tickets);
//        //}
//        public async Task<IActionResult> MonthlyTicket(string searchString)
//        {
//            DateTime today = DateTime.Now.Date;
//            DateTime warningThreshold = today.AddDays(7);

//            // 1. Tạo Queryable để có thể thêm điều kiện lọc trước khi truy vấn Database
//            var query = _context.VeThangs
//                .Include(v => v.LoaiXe)
//                .Include(v => v.HoaDonVeThangs)
//                .AsQueryable();

//            // 2. Kiểm tra và lọc theo từ khóa (Biển số hoặc Tên khách hàng)
//            if (!string.IsNullOrEmpty(searchString))
//            {
//                var search = searchString.Trim().ToLower();
//                query = query.Where(v => v.BienSoXe.ToLower().Contains(search)
//                                      || v.TenKhachHang.ToLower().Contains(search));

//                // Lưu lại từ khóa để hiển thị lại trên ô Input ở View
//                ViewBag.CurrentSearch = searchString;
//            }

//            // 3. Thực thi truy vấn một lần duy nhất
//            var tickets = await query.OrderByDescending(v => v.NgayHetHan).ToListAsync();

//            // 4. Thống kê cho Dashboard
//            // Lưu ý: Thống kê này dựa trên tập dữ liệu ĐÃ LỌC. 
//            // Nếu bạn muốn thống kê trên TOÀN BỘ database (kể cả khi đang search), 
//            // hãy dùng: _context.VeThangs.Count(...) thay vì tickets.Count(...)
//            ViewBag.TotalTickets = tickets.Count;
//            ViewBag.ExpiringSoon = tickets.Count(t => t.NgayHetHan >= today && t.NgayHetHan <= warningThreshold);
//            ViewBag.Expired = tickets.Count(t => t.NgayHetHan < today);

//            // 5. Chuẩn bị dữ liệu cho SelectList trong Modal "Đăng ký vé mới"
//            ViewBag.MaLoaiXe = new SelectList(_context.LoaiXes, "MaLoaiXe", "TenLoai");

//            return View(tickets);
//        }
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> CreateMonthlyTicket(VeThang model, int SoThang)
//        {
//            try
//            {
//                // 1. Tính toán ngày tháng
//                model.NgayBatDau = DateTime.Now;
//                model.NgayHetHan = model.NgayBatDau.AddMonths(SoThang);
//                model.TrangThaiThe = true;

//                // Bỏ qua validation cho các navigation properties nếu cần
//                ModelState.Remove("LoaiXe");
//                ModelState.Remove("HoaDonVeThangs");

//                if (ModelState.IsValid)
//                {
//                    _context.Add(model);
//                    await _context.SaveChangesAsync();

//                    // 2. Lấy giá từ bảng LoaiXe để tạo hóa đơn
//                    var loaiXe = await _context.LoaiXes.FindAsync(model.MaLoaiXe);
//                    if (loaiXe != null)
//                    {
//                        var hoadon = new HoaDonVeThang
//                        {
//                            MaVeThang = model.MaVeThang,
//                            NgayThanhToan = DateTime.Now,
//                            SoTien = loaiXe.GiaThang * SoThang
//                        };
//                        _context.Add(hoadon);
//                        await _context.SaveChangesAsync();
//                    }

//                    return RedirectToAction(nameof(MonthlyTicket));
//                }
//            }
//            catch (Exception ex)
//            {
//                ModelState.AddModelError("", "Có lỗi xảy ra: " + ex.Message);
//            }

//            // Nếu code chạy đến đây tức là có lỗi, PHẢI nạp lại ViewBag để View không bị lỗi Null
//            var tickets = await _context.VeThangs
//                .Include(v => v.LoaiXe)
//                .Include(v => v.HoaDonVeThangs)
//                .ToListAsync();

//            ViewBag.TotalTickets = tickets.Count;
//            ViewBag.ExpiringSoon = tickets.Count(t => t.NgayHetHan >= DateTime.Now && t.NgayHetHan <= DateTime.Now.AddDays(7));
//            ViewBag.Expired = tickets.Count(t => t.NgayHetHan < DateTime.Now);
//            ViewBag.MaLoaiXe = new SelectList(_context.LoaiXes, "MaLoaiXe", "TenLoai");

//            return View("MonthlyTicket", tickets);
//        }
//        public async Task<IActionResult> Search(string? licensePlate)
//        {
//            // 1. Chỉ Include những bảng thực sự có liên kết (như LoaiXe)
//            var query = _context.VeGuiXes
//                        .Include(v => v.LoaiXe)
//                        .Include(v => v.ViTriDo) // THÊM DÒNG NÀY ĐỂ HẾT LỖI NULL
//                        .AsQueryable();

//            // 2. Lọc theo biển số
//            if (!string.IsNullOrEmpty(licensePlate))
//            {
//                var search = licensePlate.Trim().ToUpper();
//                query = query.Where(v => v.BienSoVao.ToUpper().Contains(search));
//                ViewBag.CurrentSearch = licensePlate;
//            }
//            else
//            {
//                return View(new List<VeGuiXe>());
//            }

//            // Thực thi truy vấn bình thường
//            var results = await query.OrderByDescending(v => v.GioVao).ToListAsync();
//            return View(results);
//        }
//        [HttpPost]
//        public async Task<IActionResult> GiaHanVe(int maVeThang, int soThang)
//        {
//            // Sử dụng Transaction để đảm bảo tính toàn vẹn dữ liệu
//            using (var transaction = await _context.Database.BeginTransactionAsync())
//            {
//                try
//                {
//                    // 1. Tìm vé tháng tương ứng
//                    var ve = await _context.VeThangs.FirstOrDefaultAsync(v => v.MaVeThang == maVeThang);
//                    if (ve == null) return Json(new { success = false, message = "Không tìm thấy vé tháng này!" });

//                    // 2. Tính toán ngày hết hạn mới (Logic cộng dồn thông minh)
//                    // Nếu vé vẫn còn hạn: Cộng tiếp từ ngày hết hạn cũ. 
//                    // Nếu vé đã hết hạn: Tính từ ngày hôm nay.
//                    DateTime ngayBatDauGiaHan = (ve.NgayHetHan > DateTime.Now) ? ve.NgayHetHan : DateTime.Now;
//                    DateTime ngayHetHanMoi = ngayBatDauGiaHan.AddMonths(soThang);

//                    // Cập nhật ngày hết hạn vào bảng VeThang
//                    ve.NgayHetHan = ngayHetHanMoi;

//                    // 3. Tính tiền (Giả sử 100k/tháng, bạn có thể sửa lại theo giá tiền của mình)
//                    decimal donGia = 100000;
//                    decimal tongTien = donGia * soThang;

//                    // 4. Tạo bản ghi HoaDonVeThang mới theo Model của bạn
//                    var hoaDon = new HoaDonVeThang
//                    {
//                        MaVeThang = maVeThang,
//                        NgayThanhToan = DateTime.Now,
//                        SoTien = tongTien,
//                        SoThangGiaHan = soThang
//                    };

//                    _context.HoaDonVeThangs.Add(hoaDon);

//                    // 5. Lưu tất cả thay đổi
//                    await _context.SaveChangesAsync();
//                    await transaction.CommitAsync();

//                    // 6. PHÁT TÍN HIỆU SIGNALR (Để Dashboard tự cập nhật doanh thu và số lượng)
//                    if (_hubContext != null)
//                    {
//                        await _hubContext.Clients.All.SendAsync("UpdateDashboard");
//                    }

//                    return Json(new
//                    {
//                        success = true,
//                        message = "Gia hạn thành công!",
//                        newExpiry = ngayHetHanMoi.ToString("dd/MM/yyyy"),
//                        totalMoney = tongTien.ToString("N0") + "đ"
//                    });
//                }
//                catch (Exception ex)
//                {
//                    await transaction.RollbackAsync();
//                    return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
//                }
//            }
//        }
//        [HttpPost]
//        public async Task<IActionResult> DeleteTicket(int id)
//        {
//            try
//            {
//                var ve = await _context.VeThangs
//                    .Include(v => v.HoaDonVeThangs) // Bao gồm cả hóa đơn để xóa sạch
//                    .FirstOrDefaultAsync(v => v.MaVeThang == id);

//                if (ve == null) return Json(new { success = false, message = "Không tìm thấy vé!" });

//                // Xóa các hóa đơn liên quan trước
//                if (ve.HoaDonVeThangs != null)
//                {
//                    _context.HoaDonVeThangs.RemoveRange(ve.HoaDonVeThangs);
//                }

//                _context.VeThangs.Remove(ve);
//                await _context.SaveChangesAsync();

//                // PHÁT TÍN HIỆU SIGNALR: Để Dashboard cập nhật lại số lượng vé tháng
//                if (_hubContext != null)
//                {
//                    await _hubContext.Clients.All.SendAsync("UpdateDashboard");
//                }

//                return Json(new { success = true, message = "Đã xóa vé thành công!" });
//            }
//            catch (Exception ex)
//            {
//                return Json(new { success = false, message = "Lỗi khi xóa: " + ex.Message });
//            }
//        }

//        //public IActionResult Search()
//        //{
//        //    return View();
//        //}
//        //public IActionResult Parking()
//        //{
//        //    return View();
//        //}
//        [HttpPost]
//        public async Task<IActionResult> QuickSeed()
//        {
//            // Xóa dữ liệu cũ nếu muốn làm sạch
//            _context.ViTriDos.RemoveRange(_context.ViTriDos);

//            var listNewSlots = new List<ViTriDo>();

//            // Sinh Khu A - Ô tô
//            for (int i = 1; i <= 50; i++)
//            {
//                listNewSlots.Add(new ViTriDo
//                {
//                    TenViTri = "A" + i.ToString("D2"),
//                    MaLoaiXe = (int)LoaiXeEnum.OTo, // Ép kiểu Enum về int để lưu vào khóa ngoại
//                    TrangThai = true,
//                    KhuVuc = "Khu A"
//                });
//            }

//            // Sinh Khu B - Xe máy
//            for (int i = 1; i <= 50; i++)
//            {
//                listNewSlots.Add(new ViTriDo
//                {
//                    TenViTri = "B" + i.ToString("D2"),
//                    MaLoaiXe = (int)LoaiXeEnum.XeMay,
//                    TrangThai = true,
//                    KhuVuc = "Khu B"
//                });
//            }

//            // Sinh Khu C - Xe đạp
//            for (int i = 1; i <= 50; i++)
//            {
//                listNewSlots.Add(new ViTriDo
//                {
//                    TenViTri = "C" + i.ToString("D2"),
//                    MaLoaiXe = (int)LoaiXeEnum.XeDap,
//                    TrangThai = true,
//                    KhuVuc = "Khu C"
//                });
//            }

//            _context.ViTriDos.AddRange(listNewSlots);
//            await _context.SaveChangesAsync();

//            return RedirectToAction("Parking");
//        }
//        public IActionResult Parking()
//        {
//            // Lấy toàn bộ dữ liệu từ DB
//            var allSlots = _context.ViTriDos.ToList();

//            // Gán dữ liệu cho từng khu vực dựa trên MaLoaiXe (sử dụng Enum đã tạo)
//            ViewBag.ZoneA = allSlots.Where(s => s.MaLoaiXe == (int)LoaiXeEnum.OTo).ToList();
//            ViewBag.ZoneB = allSlots.Where(s => s.MaLoaiXe == (int)LoaiXeEnum.XeMay).ToList();
//            ViewBag.ZoneC = allSlots.Where(s => s.MaLoaiXe == (int)LoaiXeEnum.XeDap).ToList();

//            return View(allSlots);
//        }
//    }
//}
using DemoCNPM.Data;
using DemoCNPM.Hubs;
using DemoCNPM.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.ComponentModel;

namespace DemoCNPM.Controllers
{
    public class ManageController : Controller
    {
        private readonly IHubContext<DashboardHub> _hubContext; // Khai báo ở đây

        // Inject vào Constructor
        public ManageController(MyDbContext context, IHubContext<DashboardHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }
        private readonly MyDbContext _context;

        // 2. Hàm khởi tạo (Constructor) - ASP.NET Core sẽ tự động truyền DbContext vào đây
        //public IActionResult Infor()
        //{
        //    ViewBag.LoaiXe = _context.LoaiXes.ToList();
        //    ViewBag.ViTri = _context.ViTriDos.ToList();

        //    // Danh sách xe đang trong bãi
        //    var danhSach = _context.VeGuiXes
        //        .Where(x => x.TrangThai == 1)
        //        .OrderByDescending(x => x.GioVao)
        //        .ToList();

        //    return View(danhSach);
        //}
        // 3. Sử dụng trong các Action
        //public async Task<IActionResult> Infor()
        //{
        //    // Bây giờ bạn có thể dùng _context thoải mái
        //    var danhSachVe = await _context.VeGuiXes
        //                            .Include(v => v.LoaiXe)
        //                            .Include(v => v.ViTriDo)
        //                            .ToListAsync();
        //    return View(danhSachVe);
        //}
        //public IActionResult Infor()
        //{
        //    return View();
        //}
        // Trang chính (Ảnh 2 của bạn)
        [Authorize(Roles = "Nhân viên, Admin")]
        //[Authorize(Roles ="Nhân viên bãi xe")]
        public async Task<IActionResult> Infor()
        {
            // 1. Lấy dữ liệu cho các dropdown list (Quan trọng!)
            ViewBag.LoaiXe = await _context.LoaiXes.ToListAsync();
            //ViewBag.ViTri = await _context.ViTriDo.Where(v => v.TrangThai == true).ToListAsync();

            // 2. Lấy danh sách xe đang hiển thị
            var danhSach = await _context.VeGuiXes
                .Include(v => v.LoaiXe)
                .Include(v => v.ViTriDo)
                .OrderByDescending(v => v.GioVao)
                .ToListAsync();

            // 3. Tính toán thống kê cho các thẻ Badge/Tab
            ViewBag.TongSo = danhSach.Count;
            ViewBag.DangGui = danhSach.Count(v => v.GioRa == null);
            ViewBag.DaRa = ViewBag.TongSo - ViewBag.DangGui;

            return View(danhSach);
        }

        [HttpPost]
        [Authorize(Roles = "Nhân viên,Admin")]
        //[Authorize(Roles = "Nhân viên bãi xe")]
        public async Task<IActionResult> TaoVeAjax(VeGuiXe model)
        {
            try
            {
                // 1. XỬ LÝ RIÊNG CHO VÉ THÁNG (Giữ nguyên)
                var veThangRaw = Request.Form["LaVeThang"].ToString();
                model.LaVeThang = veThangRaw.ToLower().Contains("true");

                // 2. Thiết lập thông tin vé + XỬ LÝ XE KHÔNG BIỂN SỐ
                model.GioVao = DateTime.Now;
                model.TrangThai = 1; // Đảm bảo Dashboard nhảy số

                // THÊM VÀO ĐÂY: Nếu không nhập biển số, tự động tạo mã theo vị trí đỗ
                if (string.IsNullOrWhiteSpace(model.BienSoVao))
                {
                    model.BienSoVao = "XD-" + model.MaKhu;
                    // Ví dụ: Xe đạp đỗ vị trí 10 sẽ có "biển" là XD-10
                }

                _context.VeGuiXes.Add(model);

                // 3. CẬP NHẬT TRẠNG THÁI VỊ TRÍ ĐỖ (Giữ nguyên)
                var viTri = await _context.ViTriDo.FindAsync(model.MaKhu);
                if (viTri != null)
                {
                    //viTri.TrangThai = false;
                    //_context.Entry(viTri).State = EntityState.Modified;
                }

                // 4. Lưu tất cả thay đổi
                await _context.SaveChangesAsync();
                await _hubContext.Clients.All.SendAsync("UpdateDashboard");

                // 5. Nạp lại ViewBag (Giữ nguyên)
                ViewBag.LoaiXe = await _context.LoaiXes.ToListAsync();
                ViewBag.ViTri = await _context.ViTriDo.ToListAsync();

                // 6. Lấy danh sách mới nhất (Giữ nguyên)
                var danhSachMoi = await _context.VeGuiXes
                    .Include(v => v.ViTriDo)
                    .OrderByDescending(v => v.GioVao)
                    .ToListAsync();

                // 7. Gửi số lượng về Header & SignalR (Giữ nguyên)
                int tong = danhSachMoi.Count;
                int dangGui = danhSachMoi.Count(v => v.GioRa == null);
                int daRa = tong - dangGui;

                Response.Headers.Add("X-Total-Count", tong.ToString());
                Response.Headers.Add("X-Sending-Count", dangGui.ToString());
                Response.Headers.Add("X-Exit-Count", daRa.ToString());

                await _hubContext.Clients.All.SendAsync("UpdateDashboard");

                //return PartialView("_DanhSachXePartial", danhSachMoi);
                //    // 8. ĐÓNG GÓI DỮ LIỆU VÉ VÀO HEADER [Yêu cầu 1]
                //    // Vì ta return PartialView (HTML), nên ta gửi kèm thông tin vé qua Header để JS đọc được
                //    var ticketData = new
                //    {
                //        maVe = "VE" + model.GioVao.ToString("yyyyMMdd") + model.MaLuotGui,
                //        bienSo = model.BienSoVao,
                //        viTri = viTri?.TenViTri ?? model.MaViTri.ToString(),
                //        loaiVe = model.LaVeThang ? "Vé tháng" : "Vé lượt",
                //        gioVao = model.GioVao.ToString("HH:mm:ss dd/MM/yyyy")
                //    };

                //    // Chuyển object vé thành chuỗi JSON và cho vào Header
                //    Response.Headers.Add("X-Ticket-Data", System.Text.Json.JsonSerializer.Serialize(ticketData));

                //    // 9. TRẢ VỀ PARTIAL VIEW NHƯ BẠN MUỐN [Yêu cầu 2]
                //    // Dòng này sẽ giúp update danh sách xe ngay lập tức
                //    return PartialView("_DanhSachXePartial", danhSachMoi);
                //}
                //catch (Exception ex)
                //{
                //    return BadRequest(ex.Message);
                //}
                // ... (Các bước xử lý lưu database, SignalR, nạp ViewBag giữ nguyên) ...

                // 8. ĐÓNG GÓI DỮ LIỆU VÉ VÀO HEADER (PHẦN BỊ THIẾU)
                // Lưu ý: Chúng ta dùng Header để tránh lỗi Object Cycle khi return PartialView
                var ticketData = new
                {
                    maVe = "VE" + model.GioVao.ToString("yyyyMMdd") + model.MaLuotGui,
                    bienSo = model.BienSoVao,
                    viTri = viTri?.TenKhu ?? model.MaKhu.ToString(),
                    loaiVe = model.LaVeThang ? "Vé tháng" : "Vé lượt", // Hiển thị đúng loại vé
                    gioVao = model.GioVao.ToString("HH:mm:ss dd/MM/yyyy")
                };

                // Chuyển object thành chuỗi JSON và đẩy vào Header "X-Ticket-Data"
                var jsonTicket = System.Text.Json.JsonSerializer.Serialize(ticketData);
                Response.Headers.Add("X-Ticket-Data", jsonTicket);

                // 9. TRẢ VỀ PARTIAL VIEW ĐỂ CẬP NHẬT DANH SÁCH XE
                return PartialView("_DanhSachXePartial", danhSachMoi);
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return BadRequest(msg);
            }
        }
        [HttpPost]
        [Authorize(Roles = "Nhân viên,Admin")]
        //[Authorize(Roles = "Nhân viên bãi xe")]
        public async Task<IActionResult> ThanhToanAjax(int id)
        {
            try
            {
                var ve = await _context.VeGuiXes
                    .Include(v => v.LoaiXe)
                    .Include(v => v.ViTriDo)
                    .FirstOrDefaultAsync(v => v.MaLuotGui == id);

                if (ve == null) return NotFound("Không tìm thấy vé!");

                // 1. Logic tính tiền và cập nhật trạng thái
                ve.GioRa = DateTime.Now;
                var thoiGianGui = ve.GioRa.Value - ve.GioVao;
                double soGio = Math.Ceiling(thoiGianGui.TotalHours);
                if (soGio < 1) soGio = 1;
                //Mai nghiên cứu
                //ve.TongTien = (decimal)(soGio * 5000); // Bạn có thể thay bằng ve.LoaiXe.GiaTien nếu có
                //if (ve.LaVeThang)
                //{
                //    ve.TongTien = 0;
                //}
                //else
                //{
                //    ve.TongTien = (decimal)((decimal)soGio * ve.LoaiXe.GiaLuot);
                //}
                //if (ve.ViTriDo != null)
                //{
                //    ve.ViTriDo.TrangThai = true; // Giải phóng chỗ
                //}

                // Lưu xuống Database
                await _context.SaveChangesAsync();

                // --- BẮT ĐẦU PHẦN SIGNALR ---
                // Phát tín hiệu để trang Dashboard (Index của HomeController) tự cập nhật
                if (_hubContext != null)
                {
                    await _hubContext.Clients.All.SendAsync("UpdateDashboard");
                }
                // --- KẾT THÚC PHẦN SIGNALR ---

                // 2. Lấy lại danh sách cho trang hiện tại (Trang Quản lý xe)
                var danhSach = await _context.VeGuiXes
                    .Include(v => v.LoaiXe)
                    .Include(v => v.ViTriDo)
                    .OrderByDescending(v => v.GioVao)
                    .ToListAsync();

                int tong = danhSach.Count;
                int dangGui = danhSach.Count(v => v.GioRa == null);

                Response.Headers.Add("X-Total-Count", tong.ToString());
                Response.Headers.Add("X-Sending-Count", dangGui.ToString());
                Response.Headers.Add("X-Exit-Count", (tong - dangGui).ToString());

                return PartialView("_DanhSachXePartial", danhSach);
            }
            catch (Exception ex)
            {
                return BadRequest("Lỗi thanh toán: " + ex.Message);
            }
        }

        //public async Task<IActionResult> ThanhToanAjax(int id)
        //{
        //    var strategy = _context.Database.CreateExecutionStrategy();

        //    // Fix lỗi CS8031 bằng cách ép kiểu trả về tường minh cho Lambda
        //    return await strategy.ExecuteAsync<IActionResult>(async () =>
        //    {
        //        using (var transaction = await _context.Database.BeginTransactionAsync())
        //        {
        //            try
        //            {
        //                var ve = await _context.VeGuiXes
        //                    .Include(v => v.LoaiXe)
        //                    .Include(v => v.ViTriDo)
        //                    .FirstOrDefaultAsync(v => v.MaLuotGui == id);

        //                if (ve == null) return NotFound("Không tìm thấy vé!");

        //                // 1. Logic tính tiền
        //                ve.GioRa = DateTime.Now;
        //                var thoiGianGui = ve.GioRa.Value - ve.GioVao;
        //                double soGio = Math.Ceiling(thoiGianGui.TotalHours);
        //                if (soGio < 1) soGio = 1;

        //                decimal giaMoiGio = ve.LoaiXe?.GiaLuot ?? 5000;
        //                ve.TongTien = (decimal)soGio * giaMoiGio;

        //                if (ve.ViTriDo != null)
        //                {
        //                    ve.ViTriDo.TrangThai = true; // Giải phóng chỗ
        //                }

        //                await _context.SaveChangesAsync();
        //                await transaction.CommitAsync();

        //                // 2. Cập nhật số liệu thực tế cho Dashboard (Xử lý con số 10 ảo)
        //                int dangGuiThucTe = await _context.VeGuiXes.CountAsync(v => v.GioRa == null);

        //                if (_hubContext != null)
        //                {
        //                    await _hubContext.Clients.All.SendAsync("UpdateDashboard", dangGuiThucTe);
        //                }

        //                // 3. Trả về danh sách xe để cập nhật Partial View
        //                var danhSach = await _context.VeGuiXes
        //                    .Include(v => v.LoaiXe)
        //                    .Include(v => v.ViTriDo)
        //                    .OrderByDescending(v => v.GioVao)
        //                    .ToListAsync();

        //                Response.Headers.Add("X-Sending-Count", dangGuiThucTe.ToString());

        //                return PartialView("_DanhSachXePartial", danhSach);
        //            }
        //            catch (Exception ex)
        //            {
        //                await transaction.RollbackAsync();
        //                return BadRequest("Lỗi: " + ex.Message);
        //            }
        //        }
        //    });
        //}
        //public async Task<IActionResult> ThanhToanAjax(int id)
        //{
        //    var strategy = _context.Database.CreateExecutionStrategy();

        //    // Sửa lỗi CS8031: Thêm kiểu trả về <IActionResult> cho ExecuteAsync
        //    return await strategy.ExecuteAsync<IActionResult>(async () =>
        //    {
        //        using (var transaction = await _context.Database.BeginTransactionAsync())
        //        {
        //            try
        //            {
        //                var ve = await _context.VeGuiXes
        //                    .Include(v => v.LoaiXe)
        //                    .Include(v => v.ViTriDo)
        //                    .FirstOrDefaultAsync(v => v.MaLuotGui == id);

        //                if (ve == null) return NotFound("Không tìm thấy vé!");

        //                // 1. Thực hiện chốt thời gian và tính tiền
        //                DateTime gioRaThucTe = DateTime.Now;
        //                ve.GioRa = gioRaThucTe;

        //                var thoiGianGui = gioRaThucTe - ve.GioVao;
        //                double soGio = Math.Ceiling(thoiGianGui.TotalHours);
        //                if (soGio < 1) soGio = 1;

        //                decimal giaMoiGio = ve.LoaiXe?.GiaLuot ?? 5000;
        //                ve.TongTien = (decimal)soGio * giaMoiGio;

        //                // Giải phóng chỗ đỗ
        //                if (ve.ViTriDo != null)
        //                {
        //                    ve.ViTriDo.TrangThai = true;
        //                }

        //                await _context.SaveChangesAsync();
        //                await transaction.CommitAsync();

        //                // 2. Chuẩn bị dữ liệu hiển thị (Đếm số lượng thực tế sau khi đã lưu)
        //                int dangGuiThucTe = await _context.VeGuiXes.CountAsync(v => v.GioRa == null);

        //                if (_hubContext != null)
        //                {
        //                    await _hubContext.Clients.All.SendAsync("UpdateDashboard", dangGuiThucTe);
        //                }

        //                // 3. Đưa thông tin vào Header (Đảm bảo khớp Key với phía JavaScript)
        //                Response.Headers.Append("X-Data-MaVe", "#V-" + ve.MaLuotGui.ToString("D5"));
        //                Response.Headers.Append("X-Data-BienSo", ve.BienSoVao);
        //                Response.Headers.Append("X-Data-ViTri", ve.ViTriDo?.TenViTri ?? "N/A");
        //                Response.Headers.Append("X-Data-LoaiVe", ve.LaVeThang ? "VÉ THÁNG" : "VÉ LƯỢT");
        //                Response.Headers.Append("X-Data-GioVao", ve.GioVao.ToString("HH:mm dd/MM/yyyy"));
        //                Response.Headers.Append("X-Data-GioRa", gioRaThucTe.ToString("HH:mm:ss dd/MM/yyyy"));
        //                Response.Headers.Append("X-Data-TongThoiGian", $"{(int)thoiGianGui.TotalHours:D2}:{thoiGianGui.Minutes:D2}:{thoiGianGui.Seconds:D2}");
        //                Response.Headers.Append("X-Data-GiaMoiGio", giaMoiGio.ToString("#,##0") + "đ/giờ");
        //                Response.Headers.Append("X-Data-ThanhTien", (ve.TongTien).ToString("#,##0") + "đ");
        //                Response.Headers.Append("X-Sending-Count", dangGuiThucTe.ToString());

        //                // 4. Trả về Partial View để cập nhật danh sách
        //                var danhSach = await _context.VeGuiXes
        //                    .Include(v => v.LoaiXe)
        //                    .Include(v => v.ViTriDo)
        //                    .OrderByDescending(v => v.GioVao)
        //                    .Take(50)
        //                    .ToListAsync();

        //                return PartialView("_DanhSachXePartial", danhSach);
        //            }
        //            catch (Exception ex)
        //            {
        //                // Kiểm tra an toàn trước khi Rollback để tránh lỗi 'Transaction has completed'
        //                if (transaction.GetDbTransaction().Connection != null)
        //                {
        //                    await transaction.RollbackAsync();
        //                }
        //                return BadRequest("Lỗi hệ thống: " + ex.Message);
        //            }
        //        }
        //    });
        //}
        //public IActionResult Rev()
        //{
        //    return View();
        //}
        [Authorize(Roles = "Quản lý, Admin")]
        public async Task<IActionResult> Rev(DateTime? fromDate, DateTime? toDate)
        {
            // 1. Luôn lấy thời điểm hiện tại để tính toán Dashboard
            var now = DateTime.Now;
            var startOfMonth = new DateTime(now.Year, now.Month, 1);
            var startOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek + (int)DayOfWeek.Monday);

            // 2. Thiết lập khoảng thời gian LỌC cho danh sách (mặc định là tháng này)
            var filterStart = fromDate?.Date ?? startOfMonth;
            var filterEnd = toDate?.Date.AddDays(1).AddTicks(-1) ?? now.AddDays(1).AddTicks(-1);

            // 3. Lấy DANH SÁCH GIAO DỊCH theo bộ lọc (Để hiện thị ở bảng dưới)
            var luotData = await _context.VeGuiXes
                .Where(v => v.GioRa >= filterStart && v.GioRa <= filterEnd && v.LaVeThang == false && v.TongTien > 0)
                .Select(v => new GiaoDichDetail
                {
                    MaGD = "L" + v.MaLuotGui,
                    ThoiGian = v.GioRa.Value,
                    LoaiVe = "Vé lượt",
                    BienSo = v.BienSoVao, //
                    HinhThuc = "Tiền mặt",
                    SoTien = v.TongTien
                }).ToListAsync();

            var thangData = await _context.HoaDonVeThangs
                .Include(h => h.VeThang)
                .Where(h => h.NgayThanhToan >= filterStart && h.NgayThanhToan <= filterEnd)
                .Select(h => new GiaoDichDetail
                {
                    MaGD = "T" + h.MaHoaDon,
                    ThoiGian = h.NgayThanhToan,
                    LoaiVe = "Vé tháng",
                    BienSo = h.VeThang != null ? h.VeThang.BienSoXe : "N/A", //
                    HinhThuc = "Chuyển khoản",
                    SoTien = h.SoTien
                }).ToListAsync();

            var danhSachHienThi = luotData.Concat(thangData).OrderByDescending(t => t.ThoiGian).ToList();

            // 4. TÍNH TOÁN DOANH THU REAL-TIME (Lấy toàn bộ từ DB, không bị kẹt bởi bộ lọc filterStart/End)
            // Tính tổng doanh thu từ đầu năm đến nay để phân loại ra Tuần/Tháng
            var allIncome = await _context.VeGuiXes
                .Where(v => v.GioRa != null && v.GioRa.Value.Year == now.Year && !v.LaVeThang)
                .Select(v => new { ThoiGian = v.GioRa.Value, v.TongTien })
                .Union(_context.HoaDonVeThangs
                    .Where(h => h.NgayThanhToan.Year == now.Year)
                    .Select(h => new { ThoiGian = h.NgayThanhToan, TongTien = h.SoTien }))
                .ToListAsync();

            var viewModel = new RevViewModel
            {
                DanhSachGiaoDich = danhSachHienThi,
                TuanNay = allIncome.Where(x => x.ThoiGian >= startOfWeek).Sum(x => x.TongTien),
                ThangNay = allIncome.Where(x => x.ThoiGian >= startOfMonth).Sum(x => x.TongTien),
                NamNay = allIncome.Sum(x => x.TongTien),
                PhanTramTuan = 5.2 // Có thể viết thêm logic so sánh với tuần trước tại đây
            };

            return View(viewModel);
        }
        //[HttpGet]
        //public async Task<IActionResult> XuatBaoCaoExcel(DateTime startDate, DateTime endDate)
        //{
        //    // 1. Lấy danh sách giao dịch dựa trên Model GiaoDichDetail
        //    var data = await _context.
        //        .Where(x => x.ThoiGian >= startDate && x.ThoiGian <= endDate)
        //        .OrderByDescending(x => x.ThoiGian)
        //        .ToListAsync();

        //    OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

        //    using (var package = new ExcelPackage())
        //    {
        //        var worksheet = package.Workbook.Worksheets.Add("Báo cáo doanh thu");

        //        // 2. Định dạng Header dựa trên các thuộc tính của lớp GiaoDichDetail
        //        string[] headers = { "Mã GD", "Thời Gian", "Loại Vé", "Biển Số", "Hình Thức", "Số Tiền" };
        //        for (int i = 0; i < headers.Length; i++)
        //        {
        //            worksheet.Cells[1, i + 1].Value = headers[i];
        //            worksheet.Cells[1, i + 1].Style.Font.Bold = true;
        //        }

        //        // 3. Đổ dữ liệu từ danh sách vào các hàng Excel
        //        int row = 2;
        //        foreach (var item in data)
        //        {
        //            worksheet.Cells[row, 1].Value = item.MaGD;
        //            worksheet.Cells[row, 2].Value = item.ThoiGian.ToString("dd/MM/yyyy HH:mm");
        //            worksheet.Cells[row, 3].Value = item.LoaiVe;
        //            worksheet.Cells[row, 4].Value = item.BienSo;
        //            worksheet.Cells[row, 5].Value = item.HinhThuc;
        //            worksheet.Cells[row, 6].Value = item.SoTien; // Thuộc tính decimal
        //            row++;
        //        }

        //        // Tự động căn chỉnh độ rộng cột
        //        worksheet.Cells.AutoFitColumns();

        //        var stream = new MemoryStream();
        //        package.SaveAs(stream);
        //        stream.Position = 0;

        //        string fileName = $"BaoCao_GiaoDich_{startDate:ddMMyyyy}_{endDate:ddMMyyyy}.xlsx";
        //        return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        //    }
        //}

        //[HttpGet]
        //public async Task<IActionResult> XuatBaoCaoExcel(DateTime startDate, DateTime endDate)
        //{
        //    // 1. Lấy dữ liệu từ bảng VeGuiXe (Khách vãng lai)
        //    var dataVangLai = await _context.VeGuiXes // Tên DbSet trong DbContext của bạn
        //        .Where(x => x.GioRa >= startDate && x.GioRa <= endDate)
        //        .Select(x => new GiaoDichDetail
        //        {
        //            MaGD = "VL" + x.MaLuotGui,
        //            ThoiGian = x.GioRa ?? DateTime.Now,
        //            LoaiVe = x.LaVeThang ? "Vé Tháng" : "Vé Lẻ",
        //            BienSo = x.BienSoVao,
        //            HinhThuc = "Tiền mặt",
        //            SoTien = x.TongTien // Kiểu decimal
        //        }).ToListAsync();

        //    // 2. Lấy dữ liệu từ bảng HoaDonVeThang (Gia hạn vé tháng)
        //    var dataVeThang = await _context.HoaDonVeThangs
        //        .Where(x => x.NgayThanhToan >= startDate && x.NgayThanhToan <= endDate)
        //        .Select(x => new GiaoDichDetail
        //        {
        //            MaGD = "VT" + x.MaHoaDon,
        //            ThoiGian = x.NgayThanhToan,
        //            LoaiVe = "Gia hạn vé",
        //            BienSo = "Hệ thống", // Bảng này không trực tiếp có biển số
        //            HinhThuc = "Chuyển khoản/Tiền mặt",
        //            SoTien = x.SoTien // Kiểu decimal
        //        }).ToListAsync();

        //    // 3. Gộp hai danh sách lại thành một báo cáo tổng hợp
        //    var finalData = dataVangLai.Union(dataVeThang).OrderByDescending(x => x.ThoiGian).ToList();

        //    // 4. Xuất Excel bằng EPPlus (Viết đầy đủ namespace để hết gạch đỏ)
        //    OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
        //    using (var package = new OfficeOpenXml.ExcelPackage())
        //    {
        //        var worksheet = package.Workbook.Worksheets.Add("BaoCaoTongHop");

        //        // Tạo Header với phong cách xanh chuyên nghiệp của hệ thống
        //        string[] headers = { "Mã GD", "Thời Gian", "Loại Vé", "Biển Số", "Hình Thức", "Số Tiền" };
        //        for (int i = 0; i < headers.Length; i++)
        //        {
        //            var cell = worksheet.Cells[1, i + 1];
        //            cell.Value = headers[i];
        //            cell.Style.Font.Bold = true;
        //            cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
        //            cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(78, 115, 223));
        //            cell.Style.Font.Color.SetColor(System.Drawing.Color.White);
        //        }

        //        // Đổ dữ liệu finalData vào Excel... (phần code foreach giữ nguyên)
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
        //        return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "BaoCaoTong.xlsx");
        //    }
        //}
        //public IActionResult MonthlyTicket()
        //{
        //    return View();
        //}
        //public async Task<IActionResult> MonthlyTicket()
        //{
        //    DateTime today = DateTime.Now.Date;
        //    DateTime warningThreshold = today.AddDays(7);

        //    // 1. Chỉ truy vấn 1 lần duy nhất và lấy đủ các bảng liên quan
        //    var tickets = await _context.VeThangs
        //        .Include(v => v.LoaiXe)
        //        .Include(v => v.HoaDonVeThangs) // Để lấy thông tin giá tiền từ hóa đơn
        //        .OrderByDescending(v => v.NgayHetHan)
        //        .ToListAsync();

        //    // 2. Thống kê dựa trên danh sách đã lấy về (nhanh hơn truy vấn DB nhiều lần)
        //    ViewBag.TotalTickets = tickets.Count;
        //    ViewBag.ExpiringSoon = tickets.Count(t => t.NgayHetHan >= today && t.NgayHetHan <= warningThreshold);
        //    ViewBag.Expired = tickets.Count(t => t.NgayHetHan < today);

        //    // 3. Chuẩn bị dữ liệu cho SelectList trong Modal "Đăng ký vé mới"
        //    // Đảm bảo "MaLoaiXe" và "TenLoai" viết đúng theo Model LoaiXe của bạn
        //    ViewBag.MaLoaiXe = new SelectList(_context.LoaiXes, "MaLoaiXe", "TenLoai");

        //    // 4. Trả về đúng biến tickets ban đầu
        //    return View(tickets);
        //}
        [Authorize(Roles = "Nhân viên, Admin")]
        //[Authorize(Roles = "Nhân viên bãi xe")]
        public async Task<IActionResult> MonthlyTicket(string searchString)
        {
            DateTime today = DateTime.Now.Date;
            DateTime warningThreshold = today.AddDays(7);

            // 1. Tạo Queryable để có thể thêm điều kiện lọc trước khi truy vấn Database
            var query = _context.VeThangs
                .Include(v => v.LoaiXe)
                .Include(v => v.HoaDonVeThangs)
                .AsQueryable();

            // 2. Kiểm tra và lọc theo từ khóa (Biển số hoặc Tên khách hàng)
            if (!string.IsNullOrEmpty(searchString))
            {
                var search = searchString.Trim().ToLower();
                query = query.Where(v => v.BienSoXe.ToLower().Contains(search)
                                      || v.TenKhachHang.ToLower().Contains(search));

                // Lưu lại từ khóa để hiển thị lại trên ô Input ở View
                ViewBag.CurrentSearch = searchString;
            }

            // 3. Thực thi truy vấn một lần duy nhất
            var tickets = await query.OrderByDescending(v => v.NgayHetHan).ToListAsync();

            // 4. Thống kê cho Dashboard
            // Lưu ý: Thống kê này dựa trên tập dữ liệu ĐÃ LỌC. 
            // Nếu bạn muốn thống kê trên TOÀN BỘ database (kể cả khi đang search), 
            // hãy dùng: _context.VeThangs.Count(...) thay vì tickets.Count(...)
            ViewBag.TotalTickets = tickets.Count;
            ViewBag.ExpiringSoon = tickets.Count(t => t.NgayHetHan >= today && t.NgayHetHan <= warningThreshold);
            ViewBag.Expired = tickets.Count(t => t.NgayHetHan < today);

            // 5. Chuẩn bị dữ liệu cho SelectList trong Modal "Đăng ký vé mới"
            ViewBag.MaLoaiXe = new SelectList(_context.LoaiXes, "MaLoaiXe", "TenLoai");

            return View(tickets);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Nhân viên,Admin")]
        //[Authorize(Roles = "Nhân viên bãi xe")]
        public async Task<IActionResult> CreateMonthlyTicket(VeThang model, int SoThang)
        {
            try
            {
                // 1. Tính toán ngày tháng
                model.NgayBatDau = DateTime.Now;
                model.NgayHetHan = model.NgayBatDau.AddMonths(SoThang);
                model.TrangThaiThe = true;

                // Bỏ qua validation cho các navigation properties nếu cần
                ModelState.Remove("LoaiXe");
                ModelState.Remove("HoaDonVeThangs");

                if (ModelState.IsValid)
                {
                    _context.Add(model);
                    await _context.SaveChangesAsync();

                    // 2. Lấy giá từ bảng LoaiXe để tạo hóa đơn
                    var loaiXe = await _context.LoaiXes.FindAsync(model.MaLoaiXe);
                    if (loaiXe != null)
                    {
                        var hoadon = new HoaDonVeThang
                        {
                            MaVeThang = model.MaVeThang,
                            NgayThanhToan = DateTime.Now,
                            SoTien = loaiXe.GiaThang * SoThang
                        };
                        _context.Add(hoadon);
                        await _context.SaveChangesAsync();
                    }

                    return RedirectToAction(nameof(MonthlyTicket));
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Có lỗi xảy ra: " + ex.Message);
            }

            // Nếu code chạy đến đây tức là có lỗi, PHẢI nạp lại ViewBag để View không bị lỗi Null
            var tickets = await _context.VeThangs
                .Include(v => v.LoaiXe)
                .Include(v => v.HoaDonVeThangs)
                .ToListAsync();

            ViewBag.TotalTickets = tickets.Count;
            ViewBag.ExpiringSoon = tickets.Count(t => t.NgayHetHan >= DateTime.Now && t.NgayHetHan <= DateTime.Now.AddDays(7));
            ViewBag.Expired = tickets.Count(t => t.NgayHetHan < DateTime.Now);
            ViewBag.MaLoaiXe = new SelectList(_context.LoaiXes, "MaLoaiXe", "TenLoai");

            return View("MonthlyTicket", tickets);
        }
        [Authorize(Roles = "Nhân viên, Admin")]
        //[Authorize(Roles = "Nhân viên bãi xe")]
        public async Task<IActionResult> Search(string? licensePlate)
        {
            // 1. Chỉ Include những bảng thực sự có liên kết (như LoaiXe)
            var query = _context.VeGuiXes
                        .Include(v => v.LoaiXe)
                        .Include(v => v.ViTriDo) // THÊM DÒNG NÀY ĐỂ HẾT LỖI NULL
                        .AsQueryable();

            // 2. Lọc theo biển số
            if (!string.IsNullOrEmpty(licensePlate))
            {
                var search = licensePlate.Trim().ToUpper();
                query = query.Where(v => v.BienSoVao.ToUpper().Contains(search));
                ViewBag.CurrentSearch = licensePlate;
            }
            else
            {
                return View(new List<VeGuiXe>());
            }

            // Thực thi truy vấn bình thường
            var results = await query.OrderByDescending(v => v.GioVao).ToListAsync();
            return View(results);
        }
        //[HttpGet]
        //public async Task<IActionResult> SearchXeAjax(string? bienSo)
        //{
        //    // 1. Khởi tạo query với đầy đủ liên kết để hiển thị thông tin
        //    var query = _context.VeGuiXes
        //                .Include(v => v.LoaiXe)
        //                .Include(v => v.ViTriDo)
        //                .AsQueryable();

        //    // 2. Xử lý lọc theo biển số
        //    if (!string.IsNullOrEmpty(bienSo))
        //    {
        //        var search = bienSo.Trim().ToUpper();
        //        query = query.Where(v => v.BienSoVao.ToUpper().Contains(search));
        //    }
        //    else
        //    {
        //        // Nếu không có từ khóa, có thể trả về danh sách trống hoặc toàn bộ xe tùy nhu cầu
        //        return PartialView("_DanhSachXePartial", new List<VeGuiXe>());
        //    }

        //    // 3. Thực thi truy vấn và trả về Partial View để cập nhật một phần trang web
        //    var results = await query.OrderByDescending(v => v.GioVao).ToListAsync();

        //    // Lưu ý: Tên "_DanhSachXePartial" phải khớp với file .cshtml chứa danh sách các thẻ xe bên phải
        //    return PartialView("_DanhSachXePartial", results);
        //}
        [HttpPost]
        [Authorize(Roles = "Nhân viên, Admin")]
        //[Authorize(Roles = "Nhân viên bãi xe")]
        public async Task<IActionResult> GiaHanVe(int maVeThang, int soThang)
        {
            // Sử dụng Transaction để đảm bảo tính toàn vẹn dữ liệu
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // 1. Tìm vé tháng tương ứng
                    var ve = await _context.VeThangs.FirstOrDefaultAsync(v => v.MaVeThang == maVeThang);
                    if (ve == null) return Json(new { success = false, message = "Không tìm thấy vé tháng này!" });

                    // 2. Tính toán ngày hết hạn mới (Logic cộng dồn thông minh)
                    // Nếu vé vẫn còn hạn: Cộng tiếp từ ngày hết hạn cũ. 
                    // Nếu vé đã hết hạn: Tính từ ngày hôm nay.
                    DateTime ngayBatDauGiaHan = (ve.NgayHetHan > DateTime.Now) ? ve.NgayHetHan : DateTime.Now;
                    DateTime ngayHetHanMoi = ngayBatDauGiaHan.AddMonths(soThang);

                    // Cập nhật ngày hết hạn vào bảng VeThang
                    ve.NgayHetHan = ngayHetHanMoi;

                    // 3. Tính tiền (Giả sử 100k/tháng, bạn có thể sửa lại theo giá tiền của mình)
                    decimal donGia = 100000;
                    decimal tongTien = donGia * soThang;

                    // 4. Tạo bản ghi HoaDonVeThang mới theo Model của bạn
                    var hoaDon = new HoaDonVeThang
                    {
                        MaVeThang = maVeThang,
                        NgayThanhToan = DateTime.Now,
                        SoTien = tongTien,
                        SoThangGiaHan = soThang
                    };

                    _context.HoaDonVeThangs.Add(hoaDon);

                    // 5. Lưu tất cả thay đổi
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    // 6. PHÁT TÍN HIỆU SIGNALR (Để Dashboard tự cập nhật doanh thu và số lượng)
                    if (_hubContext != null)
                    {
                        await _hubContext.Clients.All.SendAsync("UpdateDashboard");
                    }

                    return Json(new
                    {
                        success = true,
                        message = "Gia hạn thành công!",
                        newExpiry = ngayHetHanMoi.ToString("dd/MM/yyyy"),
                        totalMoney = tongTien.ToString("N0") + "đ"
                    });
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
                }
            }
        }
        // ManageController.cs
        [Authorize(Roles = "Nhân viên, Admin")]
        //[Authorize(Roles = "Nhân viên bãi xe")]
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var ve = await _context.VeGuiXes
                .Include(v => v.LoaiXe)
                .Include(v => v.ViTriDo)
                .FirstOrDefaultAsync(v => v.MaLuotGui == id);

            if (ve == null) return NotFound();

            // Trả về định dạng JSON để khớp với kịch bản JS của bạn
            return Json(new
            {
                maVe = "VE" + ve.GioVao.ToString("yyyyMMdd") + ve.MaLuotGui,
                bienSo = ve.BienSoVao,
                viTri = ve.ViTriDo?.TenKhu ?? "N/A",
                loaiVe = ve.LaVeThang ? "Vé tháng" : "Vé lượt",
                gioVao = ve.GioVao.ToString("HH:mm dd/MM/yyyy"),
                gioRa = ve.GioRa?.ToString("HH:mm dd/MM/yyyy"), // Sẽ là null nếu xe chưa ra
                thanhTien = ve.TongTien.ToString("#,##0") ?? "0"
            });
        }
        //[HttpPost]
        //[IgnoreAntiforgeryToken]
        //public async Task<IActionResult> DeleteTicket(int id)
        //{
        //    try
        //    {
        //        var ve = await _context.VeThangs
        //            .Include(v => v.HoaDonVeThangs) // Bao gồm cả hóa đơn để xóa sạch
        //            .FirstOrDefaultAsync(v => v.MaVeThang == id);

        //        if (ve == null) return Json(new { success = false, message = "Không tìm thấy vé!" });

        //        // Xóa các hóa đơn liên quan trước
        //        if (ve.HoaDonVeThangs != null)
        //        {
        //            _context.HoaDonVeThangs.RemoveRange(ve.HoaDonVeThangs);
        //        }

        //        _context.VeThangs.Remove(ve);
        //        await _context.SaveChangesAsync();

        //        // PHÁT TÍN HIỆU SIGNALR: Để Dashboard cập nhật lại số lượng vé tháng
        //        if (_hubContext != null)
        //        {
        //            await _hubContext.Clients.All.SendAsync("UpdateDashboard");
        //        }

        //        return Json(new { success = true, message = "Đã xóa vé thành công!" });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, message = "Lỗi khi xóa: " + ex.Message });
        //    }
        //}
        //[HttpPost]
        //[IgnoreAntiforgeryToken]
        //public async Task<IActionResult> DeleteTicket(int id)
        //{
        //try
        //{
        //    var ve = await _context.VeThangs
        //        .Include(v => v.HoaDonVeThangs)
        //        .FirstOrDefaultAsync(v => v.MaVeThang == id);

        //    if (ve == null)
        //        return Json(new { success = false, message = "Không tìm thấy vé!" });

        //    // Xóa hóa đơn liên quan (nếu có)
        //    if (ve.HoaDonVeThangs != null && ve.HoaDonVeThangs.Any())
        //    {
        //        _context.HoaDonVeThangs.RemoveRange(ve.HoaDonVeThangs);
        //    }

        //    _context.VeThangs.Remove(ve);

        //    // Lưu thay đổi
        //    await _context.SaveChangesAsync();

        //    // SignalR cập nhật Dashboard
        //    if (_hubContext != null)
        //    {
        //        await _hubContext.Clients.All.SendAsync("UpdateDashboard");
        //    }

        //    return Json(new { success = true, message = "Đã xóa vé và lịch sử hóa đơn thành công!" });
        //}
        //catch (Exception ex)
        //{
        //    // Ghi log lỗi ra console của Visual Studio để debug nếu cần
        //    System.Diagnostics.Debug.WriteLine(ex.Message);
        //    return Json(new { success = false, message = "Lỗi hệ thống: " + ex.Message });
        //}
        //    try
        //    {
        //        var ve = await _context.VeThangs
        //            .Include(v => v.HoaDonVeThangs)
        //            .FirstOrDefaultAsync(v => v.MaVeThang == id);

        //        if (ve == null) return Json(new { success = false, message = "Không tìm thấy vé!" });

        //        if (ve.HoaDonVeThangs != null)
        //        {
        //            _context.HoaDonVeThangs.RemoveRange(ve.HoaDonVeThangs);
        //        }

        //        _context.VeThangs.Remove(ve);
        //        await _context.SaveChangesAsync();

        //        return Json(new { success = true, message = "Đã xóa vé thành công!" });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, message = "Lỗi server: " + ex.Message });
        //    }
        //}

        //public IActionResult Search()
        //{
        //    return View();
        //}
        //public IActionResult Parking()
        //{
        //    return View();
        //}
        //Nghiên cứu kĩ lại
        //[HttpPost]
        //public async Task<IActionResult> QuickSeed()
        //{
        //    // Xóa dữ liệu cũ nếu muốn làm sạch
        //    _context.ViTriDo.RemoveRange(_context.ViTriDo);

        //    var listNewSlots = new List<ViTriDo>();

        //    // Sinh Khu A - Ô tô
        //    for (int i = 1; i <= 50; i++)
        //    {
        //        listNewSlots.Add(new ViTriDo
        //        {
        //            TenKhu = "Khu A",
        //            MaLoaiXe = (int)LoaiXeEnum.OTo, // Ép kiểu Enum về int để lưu vào khóa ngoại
        //            TrangThai = true,
        //        });
        //    }

        //    // Sinh Khu B - Xe máy
        //    for (int i = 1; i <= 50; i++)
        //    {
        //        listNewSlots.Add(new ViTriDo
        //        {
        //            TenViTri = "B" + i.ToString("D2"),
        //            MaLoaiXe = (int)LoaiXeEnum.XeMay,
        //            TrangThai = true,
        //            KhuVuc = "Khu B"
        //        });
        //    }

        //    // Sinh Khu C - Xe đạp
        //    for (int i = 1; i <= 50; i++)
        //    {
        //        listNewSlots.Add(new ViTriDo
        //        {
        //            TenViTri = "C" + i.ToString("D2"),
        //            MaLoaiXe = (int)LoaiXeEnum.XeDap,
        //            TrangThai = true,
        //            KhuVuc = "Khu C"
        //        });
        //    }

        //    _context.ViTriDos.AddRange(listNewSlots);
        //    await _context.SaveChangesAsync();

        //    return RedirectToAction("Parking");
        //}
        [HttpPost]
        public async Task<IActionResult> QuickSeed()
        {
            // Xóa dữ liệu lỗi cũ
            _context.ViTriDo.RemoveRange(_context.ViTriDo);
            await _context.SaveChangesAsync();

            var listKhuVuc = new List<ViTriDo>
    {
        // BẮT BUỘC phải gán giá trị cho MaKhu ở đây!
        new ViTriDo { MaKhu = "A", TenKhu = "Khu A", TongSoCho = 1400, SoChoDaDo = 0, LoaiPhuongTien = "Ô tô" },
        new ViTriDo { MaKhu = "B", TenKhu = "Khu B", TongSoCho = 1400, SoChoDaDo = 0, LoaiPhuongTien = "Xe máy" },
        new ViTriDo { MaKhu = "C", TenKhu = "Khu C", TongSoCho = 200, SoChoDaDo = 0, LoaiPhuongTien = "Xe đạp" }
    };

            _context.ViTriDo.AddRange(listKhuVuc);
            await _context.SaveChangesAsync(); // Lệnh này bây giờ sẽ chạy thành công vì MaKhu đã có giá trị

            return RedirectToAction("Parking");
        }
        [Authorize(Roles = "Nhân viên, Quản lý, Admin")]
        //public IActionResult Parking()
        //{
        //    // Lấy toàn bộ dữ liệu từ DB
        //    var allSlots = _context.ViTriDo.ToList();

        //    // Gán dữ liệu cho từng khu vực dựa trên MaLoaiXe (sử dụng Enum đã tạo)
        //    ViewBag.ZoneA = allSlots.Where(s => s.MaLoaiXe == (int)LoaiXeEnum.OTo).ToList();
        //    ViewBag.ZoneB = allSlots.Where(s => s.MaLoaiXe == (int)LoaiXeEnum.XeMay).ToList();
        //    ViewBag.ZoneC = allSlots.Where(s => s.MaLoaiXe == (int)LoaiXeEnum.XeDap).ToList();

        //    return View(allSlots);
        //}
        //public async Task<IActionResult> Parking()
        //{
        //    // 1. Nạp Loại xe: Đảm bảo bảng LoaiXes đã có dữ liệu
        //    ViewBag.LoaiXe = await _context.LoaiXes.ToListAsync() ?? new List<LoaiXe>();

        //    // 2. Nạp Khu vực: Lấy danh sách tên khu độc nhất từ bảng ViTriDo
        //    // Điều này giúp Dropdown chỉ hiện: Khu A, Khu B, Khu C
        //    ViewBag.KhuVuc = await _context.ViTriDo
        //        .Select(v => v.TenKhu)
        //        .Distinct()
        //        .ToListAsync() ?? new List<string>();

        //    // 3. Trả về danh sách vé hiện tại để hiển thị bảng thống kê nếu cần
        //    var model = await _context.VeGuiXes.ToListAsync();
        //    return View(model);
        //}
        public async Task<IActionResult> Parking()
        {
            // Nạp Loại xe cho dropdown đầu tiên
            ViewBag.LoaiXe = await _context.LoaiXes.ToListAsync() ?? new List<LoaiXe>();

            // Nạp Khu vực cho dropdown thứ hai
            ViewBag.KhuVuc = await _context.ViTriDo.ToListAsync() ?? new List<ViTriDo>();

            var model = await _context.VeGuiXes.ToListAsync();
            return View(model);
        }
    }
}
