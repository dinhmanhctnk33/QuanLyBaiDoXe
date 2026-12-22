using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DemoCNPM.Models
{
    public class HoaDonVeThang
    {
        [Key]
        public int MaHoaDon { get; set; }

        public DateTime NgayThanhToan { get; set; } = DateTime.Now;

        public decimal SoTien { get; set; }

        public int SoThangGiaHan { get; set; }

        public int MaVeThang { get; set; }
        [ForeignKey("MaVeThang")]
        public virtual VeThang VeThang { get; set; }
    }
}
