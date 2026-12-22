namespace DemoCNPM.Models
{
    public class DoanhThuViewModel
    {
        public List<GiaoDichDetail> DanhSachGiaoDich { get; set; } = new List<GiaoDichDetail>();

        // Thuộc tính mới để tính tổng
        public decimal TongDoanhThu { get; set; }
    }
}
