using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace DemoCNPM.Models
{
    public class LoaiXe
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaLoaiXe { get; set; }

        [Required]
        [Display(Name = "Tên loại xe")]
        public string? TenLoai { get; set; }

        [Display(Name = "Giá vé lượt")]
        public decimal GiaLuot { get; set; }

        [Display(Name = "Giá vé tháng")]
        public decimal GiaThang { get; set; }

        // Mối quan hệ Navigation
        public virtual ICollection<ViTriDo>? ViTriDo { get; set; }
        public virtual ICollection<VeThang>? VeThangs { get; set; }
        public virtual ICollection<VeGuiXe>? LuotGuiXes { get; set; }
    }
}
