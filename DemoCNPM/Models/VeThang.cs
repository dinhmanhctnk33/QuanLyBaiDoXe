using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DemoCNPM.Models
{
    public class VeThang
    {
        [Key]
        public int MaVeThang { get; set; }

        [Required]
        public string TenKhachHang { get; set; }

        public string SoDienThoai { get; set; }

        [Required]
        public string BienSoXe { get; set; }

        public DateTime NgayBatDau { get; set; } = DateTime.Now;

        [Required]
        public DateTime NgayHetHan { get; set; }

        public bool TrangThaiThe { get; set; } = true;

        public int MaLoaiXe { get; set; }
        [ForeignKey("MaLoaiXe")]
        public virtual LoaiXe LoaiXe { get; set; }

        public virtual ICollection<HoaDonVeThang> HoaDonVeThangs { get; set; }
    }
}
