using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace LTWeb10.Models
{
    public partial class Model1 : DbContext
    {
        public Model1()
            : base("name=Model1")
        {
        }

        public virtual DbSet<tbl_ChiTiet> tbl_ChiTiet { get; set; }
        public virtual DbSet<tbl_HoaDon> tbl_HoaDon { get; set; }
        public virtual DbSet<tbl_KhachHang> tbl_KhachHang { get; set; }
        public virtual DbSet<tbl_SanPham> tbl_SanPham { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<tbl_HoaDon>()
                .HasMany(e => e.tbl_ChiTiet)
                .WithRequired(e => e.tbl_HoaDon)
                .HasForeignKey(e => e.MaHD)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<tbl_KhachHang>()
                .Property(e => e.SoDienThoai)
                .IsFixedLength()
                .IsUnicode(false);

            modelBuilder.Entity<tbl_KhachHang>()
                .HasMany(e => e.tbl_HoaDon)
                .WithOptional(e => e.tbl_KhachHang)
                .HasForeignKey(e => e.MaKH);

            modelBuilder.Entity<tbl_SanPham>()
                .Property(e => e.DonGia)
                .HasPrecision(18, 0);

            modelBuilder.Entity<tbl_SanPham>()
                .HasMany(e => e.tbl_ChiTiet)
                .WithRequired(e => e.tbl_SanPham)
                .HasForeignKey(e => e.MaSP)
                .WillCascadeOnDelete(false);
        }
    }
}
