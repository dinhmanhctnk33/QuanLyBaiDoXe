using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DemoCNPM.Models
{
    public class VeGuiXe
    {
        [Key]
        public int MaLuotGui { get; set; }

        [Required]
        public string? BienSoVao { get; set; }

        public DateTime GioVao { get; set; } = DateTime.Now;

        public DateTime? GioRa { get; set; }

        public bool LaVeThang { get; set; }

        public decimal TongTien { get; set; }

        public int TrangThai { get; set; } // 1: Trong bãi, 0: Đã ra

        public virtual ViTriDo? ViTriDo { get; set; }

    // ĐÃ XÓA: public int MaLoaiXe { get; set; }
        public virtual LoaiXe? LoaiXe { get; set; }

        // ĐÃ XÓA: public string? MaNhanVien { get; set; }
        public virtual NhanVien? NhanVien { get; set; }
    }
}
