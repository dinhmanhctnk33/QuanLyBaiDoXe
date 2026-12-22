using DemoCNPM.Data;
using DemoCNPM.Hubs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

public class TicketController : Controller
{
    private readonly MyDbContext _context; // Thay bằng DbContext của bạn

    private readonly IHubContext<DashboardHub> _hubContext; // Khai báo ở đây

    // Inject vào Constructor
    public TicketController(MyDbContext context, IHubContext<DashboardHub> hubContext)
    {
        _context = context;
        _hubContext = hubContext;
    }

    [HttpGet]
    public async Task<IActionResult> GetDetail(int id)
    {
        // 1. PHẢI Include thêm LoaiXe để lấy được GiaLuot từ Database
        var ticket = await _context.VeGuiXes
            .Include(v => v.ViTriDo)
            .Include(v => v.LoaiXe) // Thêm dòng này để lấy giá tiền theo loại xe
            .FirstOrDefaultAsync(v => v.MaLuotGui == id);

        // 2. Kiểm tra nếu không tìm thấy
        if (ticket == null)
        {
            return NotFound(new { message = "Không tìm thấy dữ liệu vé này." });
        }

        // 3. Tính toán thời gian
        DateTime gioRa = DateTime.Now;
        TimeSpan duration = gioRa - ticket.GioVao;

        // 4. Logic tính tiền dựa trên LoaiXe thực tế
        double tongSoGio = Math.Ceiling(duration.TotalHours);
        if (tongSoGio < 1) tongSoGio = 1;

        // Lấy GiaLuot từ bảng LoaiXe, nếu vẫn null thì mới để mặc định 5000
        decimal donGia = ticket.LoaiXe?.GiaLuot ?? 5000;
        decimal thanhTien = (decimal)tongSoGio * donGia;

        // Nếu là vé tháng thì Thành tiền = 0
        if (ticket.LaVeThang) thanhTien = 0;

        // 5. Trả về dữ liệu JSON
        return Json(new
        {
            maVe = "VE" + ticket.GioVao.ToString("yyyyMMdd") + ticket.MaLuotGui,
            bienSoVao = ticket.BienSoVao,
            tenViTri = ticket.ViTriDo?.TenKhu ?? "N/A",
            laVeThang = ticket.LaVeThang,
            gioVaoStr = ticket.GioVao.ToString("HH:mm dd/MM/yyyy"),
            gioRaStr = gioRa.ToString("HH:mm:ss dd/MM/yyyy"),
            tongThoiGian = $"{(int)duration.TotalHours:D2}:{duration.Minutes:D2}:{duration.Seconds:D2}",
            donGia = donGia.ToString("#,##0") + "đ/giờ",
            thanhTien = thanhTien.ToString("#,##0") + "đ"
        });
    }
}
//    [HttpGet]
//    public async Task<IActionResult> GetDetail(int id)
//    {
//        var ve = await _context.VeGuiXes
//                            .Include(v => v.LoaiXe)
//                            .Include(v => v.ViTriDo)
//                            .FirstOrDefaultAsync(v => v.MaLuotGui == id);

//        if (ve == null) return NotFound("Không tìm thấy vé!");

//        // 1. Thực hiện chốt thời gian và tính tiền
//        DateTime gioRaThucTe = DateTime.Now;
//        ve.GioRa = gioRaThucTe;

//        var thoiGianGui = gioRaThucTe - ve.GioVao;
//        double soGio = Math.Ceiling(thoiGianGui.TotalHours);
//        if (soGio < 1) soGio = 1;

//        decimal giaMoiGio = ve.LoaiXe?.GiaLuot ?? 5000;
//        ve.TongTien = (decimal)soGio * giaMoiGio;

//        // Giải phóng chỗ đỗ
//        if (ve.ViTriDo != null)
//        {
//            ve.ViTriDo.TrangThai = true;
//        }

//        await _context.SaveChangesAsync();


//        // 2. Chuẩn bị dữ liệu hiển thị (Đếm số lượng thực tế sau khi đã lưu)
//        int dangGuiThucTe = await _context.VeGuiXes.CountAsync(v => v.GioRa == null);

//        if (_hubContext != null)
//        {
//            await _hubContext.Clients.All.SendAsync("UpdateDashboard", dangGuiThucTe);
//        }

//        // 3. Đưa thông tin vào Header (Đảm bảo khớp Key với phía JavaScript)
//        Response.Headers.Append("X-Data-MaVe", "#V-" + ve.MaLuotGui.ToString("D5"));
//        Response.Headers.Append("X-Data-BienSo", ve.BienSoVao);
//        Response.Headers.Append("X-Data-ViTri", ve.ViTriDo?.TenViTri ?? "N/A");
//        Response.Headers.Append("X-Data-LoaiVe", ve.LaVeThang ? "VÉ THÁNG" : "VÉ LƯỢT");
//        Response.Headers.Append("X-Data-GioVao", ve.GioVao.ToString("HH:mm dd/MM/yyyy"));
//        Response.Headers.Append("X-Data-GioRa", gioRaThucTe.ToString("HH:mm:ss dd/MM/yyyy"));
//        Response.Headers.Append("X-Data-TongThoiGian", $"{(int)thoiGianGui.TotalHours:D2}:{thoiGianGui.Minutes:D2}:{thoiGianGui.Seconds:D2}");
//        Response.Headers.Append("X-Data-GiaMoiGio", giaMoiGio.ToString("#,##0") + "đ/giờ");
//        Response.Headers.Append("X-Data-ThanhTien", (ve.TongTien).ToString("#,##0") + "đ");
//        Response.Headers.Append("X-Sending-Count", dangGuiThucTe.ToString());

//        // 4. Trả về Partial View để cập nhật danh sách
//        var danhSach = await _context.VeGuiXes
//            .Include(v => v.LoaiXe)
//            .Include(v => v.ViTriDo)
//            .OrderByDescending(v => v.GioVao)
//            .Take(50)
//            .ToListAsync();

//        return PartialView("_DanhSachXePartial", danhSach);
//    }
//}