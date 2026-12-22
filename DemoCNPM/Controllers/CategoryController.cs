//using DemoCNPM.Data;
//using DemoCNPM.Models;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;

//namespace DemoCNPM.Controllers
//{
//    public class CategoryController : Controller
//    {
//        private readonly MyDbContext _context;

//        // ASP.NET Core tự động truyền DbContext vào đây thông qua Dependency Injection
//        public CategoryController(MyDbContext context)
//        {
//            _context = context;
//        }
//        public IActionResult PriceSettings()
//        {
//            return View();
//        }
//        public async Task<IActionResult> Category(string searchString)
//        {
//            // Lấy tất cả danh sách từ DB
//            var categories = from c in _context.LoaiXes
//                             select c;

//            // Nếu người dùng có nhập từ khóa
//            if (!String.IsNullOrEmpty(searchString))
//            {
//                // Tìm theo Tên loại xe (hoặc Mã loại xe tùy bạn)
//                categories = categories.Where(s => s.TenLoai.Contains(searchString)
//                                                || s.MaLoaiXe.ToString().Contains(searchString));
//            }

//            return View(await categories.ToListAsync());
//        }
//        //public async Task<IActionResult> Category()
//        //{
//        //    // Lấy toàn bộ danh sách loại xe từ Database
//        //    var categories = await _context.LoaiXes.ToListAsync();
//        //    return View(categories);
//        //}
//        //public IActionResult Category()
//        //{
//        //    return View();
//        //}
//        // 1. Hàm GET để hiện Form
//        [HttpGet]
//        public IActionResult Create()
//        {
//            return View();
//        }

//        // 2. Hàm POST để lưu dữ liệu
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create([Bind("MaLoaiXe,TenLoai,GiaLuot,GiaThang")] LoaiXe loaiXe)
//        {
//            if (ModelState.IsValid)
//            {
//                try
//                {
//                    _context.Add(loaiXe);
//                    await _context.SaveChangesAsync();

//                    // Dòng này là lệnh để chuyển về trang danh sách
//                    return RedirectToAction(nameof(Category));
//                }
//                catch (Exception ex)
//                {
//                    // Nếu trùng Mã Loại Xe, nó sẽ nhảy vào đây
//                    ModelState.AddModelError("", "Lỗi: Có thể mã loại xe đã tồn tại!");
//                }
//            }

//            // Nếu dữ liệu không hợp lệ hoặc lỗi, nó sẽ trả về lại chính cái Form 
//            // (Đây là lý do bạn thấy nó không chuyển trang)
//            return View(loaiXe);
//        }
//        // 1. GET: Lấy dữ liệu cũ đổ vào Form
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null) return NotFound();

//            var loaiXe = await _context.LoaiXes.FindAsync(id);
//            if (loaiXe == null) return NotFound();

//            return View(loaiXe);
//        }

//        // 2. POST: Cập nhật dữ liệu mới vào SQL
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id, [Bind("MaLoaiXe,TenLoai,GiaLuot,GiaThang")] LoaiXe loaiXe)
//        {
//            if (id != loaiXe.MaLoaiXe) return NotFound();

//            if (ModelState.IsValid)
//            {
//                try
//                {
//                    _context.Update(loaiXe);
//                    await _context.SaveChangesAsync();
//                    return RedirectToAction(nameof(Category));
//                }
//                catch (DbUpdateConcurrencyException)
//                {
//                    ModelState.AddModelError("", "Lỗi: Không thể cập nhật dữ liệu.");
//                }
//            }
//            return View(loaiXe);
//        }
//        public async Task<IActionResult> Delete(int? id)
//        {
//            if (id == null) return NotFound();

//            var loaiXe = await _context.LoaiXes.FirstOrDefaultAsync(m => m.MaLoaiXe == id);
//            if (loaiXe == null) return NotFound();

//            return View(loaiXe);
//        }

//        // 2. POST: Thực hiện xóa thực sự trong Database
//        [HttpPost, ActionName("DeleteConfirmed")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteConfirmed(int MaLoaiXe)
//        {
//            var loaiXe = await _context.LoaiXes.FindAsync(MaLoaiXe);
//            if (loaiXe != null)
//            {
//                _context.LoaiXes.Remove(loaiXe);
//                await _context.SaveChangesAsync();
//            }

//            return RedirectToAction(nameof(Category));
//        }
//    }
//}
using DemoCNPM.Data;
using DemoCNPM.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DemoCNPM.Controllers
{
    public class CategoryController : Controller
    {
        private readonly MyDbContext _context;

        // ASP.NET Core tự động truyền DbContext vào đây thông qua Dependency Injection
        public CategoryController(MyDbContext context)
        {
            _context = context;
        }
        public IActionResult PriceSettings()
        {
            return View();
        }
        [Authorize(Roles = "Quản lý, Admin")]
        public async Task<IActionResult> Category(string searchString)
        {
            // Lấy tất cả danh sách từ DB
            var categories = from c in _context.LoaiXes
                             select c;

            // Nếu người dùng có nhập từ khóa
            if (!String.IsNullOrEmpty(searchString))
            {
                // Tìm theo Tên loại xe (hoặc Mã loại xe tùy bạn)
                categories = categories.Where(s => s.TenLoai.Contains(searchString)
                                                || s.MaLoaiXe.ToString().Contains(searchString));
            }

            return View(await categories.ToListAsync());
        }
        //public async Task<IActionResult> Category()
        //{
        //    // Lấy toàn bộ danh sách loại xe từ Database
        //    var categories = await _context.LoaiXes.ToListAsync();
        //    return View(categories);
        //}
        //public IActionResult Category()
        //{
        //    return View();
        //}
        // 1. Hàm GET để hiện Form
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // 2. Hàm POST để lưu dữ liệu
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Quản lý, Admin")]
        public async Task<IActionResult> Create([Bind("MaLoaiXe,TenLoai,GiaLuot,GiaThang")] LoaiXe loaiXe)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(loaiXe);
                    await _context.SaveChangesAsync();

                    // Dòng này là lệnh để chuyển về trang danh sách
                    return RedirectToAction(nameof(Category));
                }
                catch (Exception ex)
                {
                    // Nếu trùng Mã Loại Xe, nó sẽ nhảy vào đây
                    ModelState.AddModelError("", "Lỗi: Có thể mã loại xe đã tồn tại!");
                }
            }

            // Nếu dữ liệu không hợp lệ hoặc lỗi, nó sẽ trả về lại chính cái Form 
            // (Đây là lý do bạn thấy nó không chuyển trang)
            return View(loaiXe);
        }
        // 1. GET: Lấy dữ liệu cũ đổ vào Form
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var loaiXe = await _context.LoaiXes.FindAsync(id);
            if (loaiXe == null) return NotFound();

            return View(loaiXe);
        }

        // 2. POST: Cập nhật dữ liệu mới vào SQL
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Quản lý, Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("MaLoaiXe,TenLoai,GiaLuot,GiaThang")] LoaiXe loaiXe)
        {
            if (id != loaiXe.MaLoaiXe) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(loaiXe);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Category));
                }
                catch (DbUpdateConcurrencyException)
                {
                    ModelState.AddModelError("", "Lỗi: Không thể cập nhật dữ liệu.");
                }
            }
            return View(loaiXe);
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var loaiXe = await _context.LoaiXes.FirstOrDefaultAsync(m => m.MaLoaiXe == id);
            if (loaiXe == null) return NotFound();

            return View(loaiXe);
        }

        // 2. POST: Thực hiện xóa thực sự trong Database
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Quản lý, Admin")]
        public async Task<IActionResult> DeleteConfirmed(int MaLoaiXe)
        {
            var loaiXe = await _context.LoaiXes.FindAsync(MaLoaiXe);
            if (loaiXe != null)
            {
                _context.LoaiXes.Remove(loaiXe);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Category));
        }
    }
}

