namespace DemoCNPM.Models
{
    public class ZoneViewModel
    {
        public string Name { get; set; }
        public string? Location { get; set; }
        public string? Icon { get; set; } // ví dụ: fa-car, fa-motorcycle
        public string? BadgeText { get; set; } // Khu A, Khu B
        public string? BadgeColor { get; set; } // primary, success, warning
        public int Occupied { get; set; }
        public int Total { get; set; }
        public int Vacant => Total - Occupied;
        public double Percentage => (double)Occupied / Total * 100;
    }
}
