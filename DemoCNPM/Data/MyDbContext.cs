using System.Collections.Generic;
using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;
using DemoCNPM.Models;
namespace DemoCNPM.Data
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options)
            : base(options)
        {
        }

        public DbSet<LoaiXe> LoaiXes { get; set; }
        public DbSet<ViTriDo> ViTriDo { get; set; }
        public DbSet<VeThang> VeThangs { get; set; }
        public DbSet<VeGuiXe> VeGuiXes { get; set; }
        public DbSet<HoaDonVeThang> HoaDonVeThangs { get; set; }
        public DbSet<NhanVien> NhanVien { get; set; }
        public DbSet<TaiKhoan> TaiKhoan { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<NhanVien>()
               .HasOne(n => n.TaiKhoan)
               .WithOne(t => t.NhanVien)
               .HasForeignKey<TaiKhoan>(t => t.MaNhanVien);

            // Đảm bảo Tên tài khoản là duy nhất (Unique)
            modelBuilder.Entity<TaiKhoan>()
                .HasIndex(t => t.TenTaiKhoan)
                .IsUnique();
            base.OnModelCreating(modelBuilder);

            // FIX LỖI CASCADE PATHS: 
            // Duyệt qua tất cả các quan hệ trong Database và ép chúng về Restrict (Không xóa dây chuyền)
            foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }

            // Nếu bạn muốn chỉ định đích danh bảng bị lỗi:
            modelBuilder.Entity<VeGuiXe>()
                .HasOne(v => v.ViTriDo)
                .WithMany(p => p.LuotGuiXes)
                .HasForeignKey(v => v.MaKhu)
                .OnDelete(DeleteBehavior.Restrict); // Đổi từ Cascade sang Restrict
        }
    }
}
