namespace DemoCNPM.Models
{
    public class RevViewModel
    {
        public decimal TuanNay { get; set; }
        public decimal ThangNay { get; set; }
        public decimal NamNay { get; set; }
        public double PhanTramTuan { get; set; } // Ví dụ: 5.2
        public List<GiaoDichDetail> DanhSachGiaoDich { get; set; }
    }
}
