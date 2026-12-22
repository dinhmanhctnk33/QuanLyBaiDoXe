using System.ComponentModel.DataAnnotations;

namespace DemoCNPM.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Mã nhân viên không được để trống")]
        [Display(Name = "Mã nhân viên (VD: NV01)")]
        public string? MaNhanVien { get; set; } // Người dùng tự nhập

        [Required(ErrorMessage = "Họ tên là bắt buộc")]
        public string? HoTen { get; set; }

        public string? SoDienThoai { get; set; }
        public string? ChucVu { get; set; }

        [Required(ErrorMessage = "Tên tài khoản là bắt buộc")]
        public string? TenTaiKhoan { get; set; }

        [Required(ErrorMessage = "Mật khẩu là bắt buộc")]
        [DataType(DataType.Password)]
        public string? MatKhau { get; set; }
        [Compare("MatKhau", ErrorMessage = "Đăng ký không thành công")]
        public string? XacNhanMatKhau { get; set; }
    }
}
