using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DemoCNPM.Models
{
    public class NhanVien
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)] // Tắt tự động tăng vì mã là chuỗi "NV01"
        [StringLength(10)]
        public string? MaNhanVien { get; set; } // NV01, NV02...

        [Required]
        [StringLength(100)]
        public string? HoTen { get; set; }

        [StringLength(15)]
        public string? SoDienThoai { get; set; }

        [StringLength(50)]
        public string? ChucVu { get; set; }

        // Navigation property 1-1
        public virtual TaiKhoan? TaiKhoan { get; set; }
    }
}
