//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Identity.Data;
//using Microsoft.AspNetCore.Mvc;
//using DemoCNPM.Models;

//public class LoginController : Controller
//{
//    [HttpGet]
//    public IActionResult Login() => View();

//    [HttpPost]
//    public IActionResult SignIn(UserViewModel model)
//    {
//        // Kiểm tra logic đăng nhập (ví dụ đơn giản)
//        if (model.Username == "admin" && model.Password == "123")
//        {
//            // Lưu Session nếu cần (nhớ cấu hình Program.cs)
//            HttpContext.Session.SetString("IsLoggedIn", "true");
//            return RedirectToAction("Index", "Home");
//        }

//        ViewBag.Error = "Tài khoản hoặc mật khẩu không đúng!";
//        return View("Login");
//    }

//    public IActionResult Logout()
//    {
//        HttpContext.Session.Clear();
//        return RedirectToAction("Login");
//    }
//}
using DemoCNPM.Data;
using DemoCNPM.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Security.Claims;

public class LoginController : Controller
{
    private readonly MyDbContext _context;
    public LoginController(MyDbContext context)
    {
        _context = context;
    }
    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    //public IActionResult SignIn(UserViewModel model)
    //{
    //    // Kiểm tra logic đăng nhập (ví dụ đơn giản)
    //    if (model.Username == "admin" && model.Password == "123")
    //    {
    //        // Lưu Session nếu cần (nhớ cấu hình Program.cs)
    //        HttpContext.Session.SetString("IsLoggedIn", "true");
    //        return RedirectToAction("Index", "Home");
    //    }

    //    ViewBag.Error = "Tài khoản hoặc mật khẩu không đúng!";
    //    return View("Login");
    //}
    //public async Task<IActionResult> SignIn(UserViewModel model)
    //{
    //    // Kiểm tra logic đăng nhập (giữ nguyên của bạn)
    //    if (model.Username == "admin" && model.Password == "123")
    //    {
    //        // --- PHẦN VIẾT THÊM: THIẾT LẬP QUYỀN HẠN (CLAIMS) ---

    //        // Giả sử khi đăng nhập đúng admin/123, ta gán ChucVu là "Admin"
    //        var chucVuHienTai = "Admin";

    //        var claims = new List<Claim>
    //    {
    //        new Claim(ClaimTypes.Name, model.Username),
    //        new Claim(ClaimTypes.Role, chucVuHienTai) // Đây là dòng quan trọng để phân quyền
    //    };

    //        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

    //        // Đăng nhập vào hệ thống Identity của ASP.NET
    //        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
    //            new ClaimsPrincipal(claimsIdentity));

    //        // --- KẾT THÚC PHẦN VIẾT THÊM ---

    //        // Lưu Session (giữ nguyên của bạn)
    //        HttpContext.Session.SetString("IsLoggedIn", "true");
    //        return RedirectToAction("Index", "Home");
    //    }

    //    ViewBag.Error = "Tài khoản hoặc mật khẩu không đúng!";
    //    return View("Login");
    //}
    //public async Task<IActionResult> SignIn(UserViewModel model)
    //{
    //    string chucVuHienTai = "";
    //    string usernameHienTai = "";

    //    // 1. Giữ nguyên tài khoản Admin "cứng" của bạn để tiện test nhanh
    //    if (model.Username == "admin" && model.Password == "123")
    //    {
    //        usernameHienTai = "admin";
    //        chucVuHienTai = "Admin";
    //    }
    //    else
    //    {
    //        // 2. Bổ sung: Nếu không phải admin/123 thì tìm trong Database
    //        var user = _context.TaiKhoan.FirstOrDefault(u => u.TenTaiKhoan == model.Username && u.MatKhau == model.Password);

    //        if (user != null)
    //        {
    //            usernameHienTai = user.TenTaiKhoan;
    //            chucVuHienTai = user.NhanVien.ChucVu; // Lấy "NhanVien" hoặc "Admin" từ cột ChucVu trong DB
    //        }
    //    }

    //    // 3. Nếu xác định được danh tính (Admin cứng hoặc User trong DB)
    //    if (!string.IsNullOrEmpty(chucVuHienTai))
    //    {
    //        // --- THIẾT LẬP QUYỀN HẠN (CLAIMS) ---
    //        var claims = new List<Claim>
    //    {
    //        new Claim(ClaimTypes.Name, usernameHienTai),
    //        new Claim(ClaimTypes.Role, chucVuHienTai)
    //    };

    //        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

    //        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
    //            new ClaimsPrincipal(claimsIdentity));

    //        // Lưu Session (Giữ nguyên của bạn)
    //        HttpContext.Session.SetString("IsLoggedIn", "true");
    //        HttpContext.Session.SetString("ChucVu", chucVuHienTai);

    //        return RedirectToAction("Index", "Home");
    //    }

    //    // Nếu cả 2 trường hợp đều không đúng
    //    ViewBag.Error = "Tài khoản hoặc mật khẩu không đúng!";
    //    return View("Login");
    //}
    // Bắt buộc phải có dòng này để dùng được .Include()
    //public async Task<IActionResult> SignIn(UserViewModel model)
    //{
    //    string chucVuHienTai = "";
    //    string usernameHienTai = "";

    //    // 1. Giữ nguyên tài khoản Admin "cứng" của bạn để tiện test nhanh
    //    if (model.Username == "admin" && model.Password == "123")
    //    {
    //        usernameHienTai = "admin";
    //        chucVuHienTai = "Admin";
    //    }
    //    else
    //    {
    //        // 2. Bổ sung .Include(u => u.NhanVien) để tránh lỗi NullReferenceException
    //        var user = _context.TaiKhoan
    //                           .Include(u => u.NhanVien)
    //                           .FirstOrDefault(u => u.TenTaiKhoan == model.Username && u.MatKhau == model.Password);

    //        if (user != null)
    //        {
    //            usernameHienTai = user.TenTaiKhoan;

    //            // Kiểm tra kỹ xem bảng NhanVien có dữ liệu không trước khi truy cập ChucVu
    //            if (user.NhanVien != null)
    //            {
    //                chucVuHienTai = user.NhanVien.ChucVu;
    //            }
    //            else
    //            {
    //                // Nếu TaiKhoan tồn tại nhưng chưa gán NhanVien, mặc định là NhanVien để không crash
    //                chucVuHienTai = "NhanVien";
    //            }
    //        }
    //    }

    //    // 3. Nếu xác định được danh tính (Admin cứng hoặc User trong DB)
    //    if (!string.IsNullOrEmpty(chucVuHienTai))
    //    {
    //        // --- THIẾT LẬP QUYỀN HẠN (CLAIMS) ---
    //        var claims = new List<Claim>
    //        {
    //            new Claim(ClaimTypes.Name, usernameHienTai),
    //            new Claim(ClaimTypes.Role, chucVuHienTai) // "Admin" hoặc "NhanVien"
    //        };

    //        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

    //        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
    //            new ClaimsPrincipal(claimsIdentity));

    //        // Lưu Session (Giữ nguyên của bạn)
    //        HttpContext.Session.SetString("IsLoggedIn", "true");
    //        HttpContext.Session.SetString("ChucVu", chucVuHienTai);

    //        return RedirectToAction("Index", "Home");
    //    }

    //    // Nếu cả 2 trường hợp đều không đúng
    //    ViewBag.Error = "Tài khoản hoặc mật khẩu không đúng!";
    //    return View("Login");
    //}
    public async Task<IActionResult> SignIn(UserViewModel model)
    {
        string chucVuHienTai = "";
        string hoTenHienTai = ""; // Thêm biến để lưu Họ Tên hiển thị

        // 1. Tài khoản Admin cứng để test
        if (model.Username == "admin" && model.Password == "123")
        {
            hoTenHienTai = "Administrator";
            chucVuHienTai = "Admin";
        }
        else
        {
            // 2. Sử dụng await/FirstOrDefaultAsync và Include để lấy dữ liệu từ bảng NhanVien
            var user = await _context.TaiKhoan
                                .Include(u => u.NhanVien)
                                .FirstOrDefaultAsync(u => u.TenTaiKhoan == model.Username && u.MatKhau == model.Password);

            if (user != null)
            {
                if (user.NhanVien.ChucVu == "Quản lý")
                    chucVuHienTai = "QuanLy";
                else
                    chucVuHienTai = "NhanVien";
                if (user.NhanVien != null)
                {
                    // Lấy thông tin trực tiếp từ bảng NhanVien
                    hoTenHienTai = user.NhanVien.HoTen;
                    chucVuHienTai = user.NhanVien.ChucVu;
                }
                else
                {
                    // Trường hợp có tài khoản nhưng chưa liên kết bảng nhân viên
                    hoTenHienTai = user.TenTaiKhoan;
                    chucVuHienTai = "Staff";
                }
            }
        }

        // 3. Nếu đăng nhập thành công
        if (!string.IsNullOrEmpty(chucVuHienTai))
        {
            var claims = new List<Claim>
        {
            // Quan trọng: Gán hoTenHienTai vào ClaimTypes.Name để hiển thị lên Layout
            new Claim(ClaimTypes.Name, hoTenHienTai),
            new Claim(ClaimTypes.Role, chucVuHienTai),
            new Claim("Username", model.Username)
        };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity));

            // Lưu Session để tương thích với code cũ của bạn
            HttpContext.Session.SetString("IsLoggedIn", "true");
            HttpContext.Session.SetString("HoTen", hoTenHienTai);
            HttpContext.Session.SetString("ChucVu", chucVuHienTai);

            return RedirectToAction("Index", "Home");
        }

        ViewBag.Error = "Tài khoản hoặc mật khẩu không đúng!";
        return View("Login");
    }
    //[HttpPost]
    //public async Task<IActionResult> Register(RegisterViewModel model)
    //{
    //    if (!ModelState.IsValid) return View(model);

    //    var strategy = _context.Database.CreateExecutionStrategy();

    //    return await strategy.ExecuteAsync(async () =>
    //    {
    //        using (var transaction = await _context.Database.BeginTransactionAsync())
    //        {
    //            try
    //            {
    //                // 1. Kiểm tra xem mã nhân viên này đã tồn tại chưa
    //                if (await _context.NhanVien.AnyAsync(n => n.MaNhanVien == model.MaNhanVien))
    //                {
    //                    ModelState.AddModelError("MaNhanVien", "Mã nhân viên này đã tồn tại trong hệ thống.");
    //                    return View(model);
    //                }

    //                // 2. Kiểm tra tên tài khoản trùng
    //                if (await _context.TaiKhoan.AnyAsync(t => t.TenTaiKhoan == model.TenTaiKhoan))
    //                {
    //                    ModelState.AddModelError("TenTaiKhoan", "Tên tài khoản đã được sử dụng.");
    //                    return View(model);
    //                }

    //                // 3. Tạo Nhân viên với mã vừa nhập
    //                var nhanVien = new NhanVien
    //                {
    //                    MaNhanVien = model.MaNhanVien, // Lấy trực tiếp từ Model
    //                    HoTen = model.HoTen,
    //                    SoDienThoai = model.SoDienThoai,
    //                    ChucVu = model.ChucVu
    //                };

    //                _context.NhanVien.Add(nhanVien);
    //                await _context.SaveChangesAsync();

    //                // 4. Tạo Tài khoản liên kết
    //                var taiKhoan = new TaiKhoan
    //                {
    //                    TenTaiKhoan = model.TenTaiKhoan,
    //                    MatKhau = model.MatKhau, // Nên mã hóa mật khẩu trước khi lưu
    //                    MaNhanVien = nhanVien.MaNhanVien
    //                };

    //                _context.TaiKhoan.Add(taiKhoan);
    //                await _context.SaveChangesAsync();

    //                await transaction.CommitAsync();
    //                return RedirectToAction("Index", "Home");
    //            }
    //            catch (Exception ex)
    //            {
    //                await transaction.RollbackAsync();
    //                ModelState.AddModelError("", "Lỗi: " + ex.Message);
    //                return View(model);
    //            }
    //        }
    //    });
    //}
    public IActionResult Register()
    {
        return View();
    }
    [HttpPost]
    //public async Task<IActionResult> Register(RegisterViewModel model)
    //{
    //    if (!ModelState.IsValid) return View(model);

    //    var strategy = _context.Database.CreateExecutionStrategy();

    //    // 1. Thêm <IActionResult> vào đây để định nghĩa kiểu trả về
    //    return await strategy.ExecuteAsync<IActionResult>(async () =>
    //    {
    //        using (var transaction = await _context.Database.BeginTransactionAsync())
    //        {
    //            try
    //            {
    //                // 2. Kiểm tra mã nhân viên trùng
    //                if (await _context.NhanVien.AnyAsync(n => n.MaNhanVien == model.MaNhanVien))
    //                {
    //                    ModelState.AddModelError("MaNhanVien", "Mã nhân viên này đã tồn tại trong hệ thống.");
    //                    // Ép kiểu (IActionResult) để đồng nhất kết quả trả về
    //                    return (IActionResult)View(model);
    //                }

    //                // 3. Kiểm tra tên tài khoản trùng
    //                if (await _context.TaiKhoan.AnyAsync(t => t.TenTaiKhoan == model.TenTaiKhoan))
    //                {
    //                    ModelState.AddModelError("TenTaiKhoan", "Tên tài khoản đã được sử dụng.");
    //                    return (IActionResult)View(model);
    //                }

    //                // 4. Tạo Nhân viên
    //                var nhanVien = new NhanVien
    //                {
    //                    MaNhanVien = model.MaNhanVien,
    //                    HoTen = model.HoTen,
    //                    SoDienThoai = model.SoDienThoai,
    //                    ChucVu = model.ChucVu
    //                };

    //                _context.NhanVien.Add(nhanVien);
    //                await _context.SaveChangesAsync();

    //                // 5. Tạo Tài khoản liên kết
    //                var taiKhoan = new TaiKhoan
    //                {
    //                    TenTaiKhoan = model.TenTaiKhoan,
    //                    MatKhau = model.MatKhau, // Lưu ý: Nên Hash mật khẩu ở đây
    //                    MaNhanVien = nhanVien.MaNhanVien
    //                };

    //                _context.TaiKhoan.Add(taiKhoan);
    //                await _context.SaveChangesAsync();

    //                await transaction.CommitAsync();

    //                // Trả về trang chủ sau khi thành công
    //                return (IActionResult)RedirectToAction("Login", "Login");
    //            }
    //            catch (Exception ex)
    //            {
    //                await transaction.RollbackAsync();
    //                ModelState.AddModelError("", "Lỗi: " + ex.Message);
    //                return (IActionResult)View(model);
    //            }
    //        }
    //    });
    //}
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        // Kiểm tra tính hợp lệ cơ bản của Model (bao gồm cả [Compare] cho mật khẩu)
        if (!ModelState.IsValid) return View(model);

        // KIỂM TRA THỦ CÔNG: Đảm bảo mật khẩu trùng khớp trước khi thực hiện Transaction
        if (model.MatKhau != model.XacNhanMatKhau)
        {
            ModelState.AddModelError("XacNhanMatKhau", "Xác nhận mật khẩu không khớp.");
            return View(model);
        }

        var strategy = _context.Database.CreateExecutionStrategy();

        return await strategy.ExecuteAsync<IActionResult>(async () =>
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // 1. Kiểm tra mã nhân viên trùng
                    if (await _context.NhanVien.AnyAsync(n => n.MaNhanVien == model.MaNhanVien))
                    {
                        ModelState.AddModelError("MaNhanVien", "Mã nhân viên này đã tồn tại.");
                        return (IActionResult)View(model);
                    }

                    // 2. Kiểm tra tên tài khoản trùng
                    if (await _context.TaiKhoan.AnyAsync(t => t.TenTaiKhoan == model.TenTaiKhoan))
                    {
                        ModelState.AddModelError("TenTaiKhoan", "Tên tài khoản đã được sử dụng.");
                        return (IActionResult)View(model);
                    }

                    // 3. Tạo dữ liệu Nhân viên
                    var nhanVien = new NhanVien
                    {
                        MaNhanVien = model.MaNhanVien,
                        HoTen = model.HoTen,
                        SoDienThoai = model.SoDienThoai,
                        ChucVu = model.ChucVu
                    };
                    _context.NhanVien.Add(nhanVien);
                    await _context.SaveChangesAsync();

                    // 4. Tạo dữ liệu Tài khoản
                    var taiKhoan = new TaiKhoan
                    {
                        TenTaiKhoan = model.TenTaiKhoan,
                        MatKhau = model.MatKhau, // Khuyến nghị: Hash mật khẩu tại đây
                        MaNhanVien = nhanVien.MaNhanVien
                    };
                    _context.TaiKhoan.Add(taiKhoan);
                    await _context.SaveChangesAsync();

                    // Xác nhận giao dịch thành công
                    await transaction.CommitAsync();

                    return (IActionResult)RedirectToAction("Login", "Login");
                }
                catch (Exception ex)
                {
                    // Sửa lỗi 'SqlTransaction has completed' bằng cách kiểm tra Connection trước Rollback
                    if (transaction.GetDbTransaction().Connection != null)
                    {
                        await transaction.RollbackAsync();
                    }
                    ModelState.AddModelError("", "Lỗi hệ thống: " + ex.Message);
                    return (IActionResult)View(model);
                }
            }
        });
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}