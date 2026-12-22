using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace DemoCNPM.Models
{
    public class ViTriDo
    {
        //[Key]
        //public int MaViTri { get; set; }

        //[Required]
        //public string? TenViTri { get; set; }

        //public string? KhuVuc { get; set; }

        //public bool TrangThai { get; set; } // false: Trống, true: Có xe

        //public int MaLoaiXe { get; set; }
        //[ForeignKey("MaLoaiXe")]
        //public virtual LoaiXe? LoaiXe { get; set; }

        //public virtual ICollection<VeGuiXe>? LuotGuiXes { get; set; }
        [Key]
        public string? MaKhu { get; set; } // "KhuA", "KhuB", "KhuC"

        [Required]
        public string? TenKhu { get; set; } // "Bãi xe Ô tô", "Bãi xe máy"...

        public string? LoaiPhuongTien { get; set; } // "Oto", "XeMay", "XeDap"

        public int TongSoCho { get; set; }

        public int SoChoDaDo { get; set; }

        // Thuộc tính tính toán để hiển thị trên giao diện
        [NotMapped]
        public int SoChoTrong => TongSoCho - SoChoDaDo;

        [NotMapped]
        public double PhanTramDay => (double)SoChoDaDo / TongSoCho * 100;
        public virtual LoaiXe? LoaiXe { get; set; }
        public virtual ICollection<VeGuiXe>? LuotGuiXes { get; set; }
    }
}
