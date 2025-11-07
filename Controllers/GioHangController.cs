using LTWeb10.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LTWeb10.Controllers
{
    public class GioHangController : Controller
    {
        private Model1 db = new Model1();

        // Thêm vào giỏ
        public ActionResult ThemVaoGio(int id)
        {
            if (Session["TenKH"] == null)
                return RedirectToAction("DangNhap", "Home");

            var gioHang = Session["GioHang"] as List<GioHang> ?? new List<GioHang>();
            var sp = db.tbl_SanPham.Find(id);

            if (sp != null && sp.SoLuongTon > 0)
            {
                var item = gioHang.FirstOrDefault(g => g.MaSP == id);
                if (item != null)
                    item.SoLuong++;
                else
                    gioHang.Add(new GioHang
                    {
                        MaSP = sp.MaSanPham,
                        TenSP = sp.TenSP,
                        HinhAnh = sp.HinhAnh,
                        DonGia = sp.DonGia ?? 0,
                        SoLuong = 1
                    });
            }

            Session["GioHang"] = gioHang;
            return RedirectToAction("SanPham", "Home");
        }

        // Xem giỏ hàng
        public ActionResult XemGioHang()
        {
            var gioHang = Session["GioHang"] as List<GioHang> ?? new List<GioHang>();
            return View(gioHang);
        }

        // Xóa sản phẩm
        public ActionResult Xoa(int id)
        {
            var gioHang = Session["GioHang"] as List<GioHang>;
            if (gioHang != null)
            {
                var item = gioHang.FirstOrDefault(g => g.MaSP == id);
                if (item != null)
                    gioHang.Remove(item);
                Session["GioHang"] = gioHang;
            }
            return RedirectToAction("XemGioHang");
        }

        // Cập nhật số lượng
        [HttpPost]
        public ActionResult CapNhat(int maSP, int soLuong)
        {
            var gioHang = Session["GioHang"] as List<GioHang>;
            if (gioHang != null)
            {
                var item = gioHang.FirstOrDefault(g => g.MaSP == maSP);
                if (item != null && soLuong > 0)
                    item.SoLuong = soLuong;
            }
            return RedirectToAction("XemGioHang");
        }

        // GET: Hiển thị form xác nhận đơn hàng
        public ActionResult XacNhanDonHang()
        {
            if (Session["TenKH"] == null)
                return RedirectToAction("DangNhap", "Home");

            var gioHang = Session["GioHang"] as List<GioHang>;
            if (gioHang == null || !gioHang.Any())
                return RedirectToAction("SanPham", "Home");

            ViewBag.TongSL = gioHang.Sum(g => g.SoLuong);
            ViewBag.TongTien = gioHang.Sum(g => g.ThanhTien);

            return View(gioHang);
        }

        // POST: Lưu đơn hàng
        [HttpPost]
        public ActionResult DatHang(string HoTen, string DienThoai, DateTime NgayGiao, string GhiChu)
        {
            if (Session["TenKH"] == null)
                return RedirectToAction("DangNhap", "Home");

            var gioHang = Session["GioHang"] as List<GioHang>;
            if (gioHang == null || !gioHang.Any())
                return RedirectToAction("SanPham", "Home");

            try
            {
                // 1. Tạo hóa đơn
                var hoaDon = new tbl_HoaDon
                {
                    MaKH = (int)Session["MaKH"],
                    NgayHoaDon = DateTime.Now,
                    // Các trường khác nếu có
                };
                db.tbl_HoaDon.Add(hoaDon);
                db.SaveChanges();

                // 2. Tạo chi tiết hóa đơn
                foreach (var item in gioHang)
                {
                    var chiTiet = new tbl_ChiTiet
                    {
                        MaHD = hoaDon.MaHoaDon,
                        MaSP = item.MaSP,
                        SoLuong = item.SoLuong
                    };
                    db.tbl_ChiTiet.Add(chiTiet);

                    // Cập nhật tồn kho
                    var sp = db.tbl_SanPham.Find(item.MaSP);
                    if (sp != null) sp.SoLuongTon -= item.SoLuong;
                }
                db.SaveChanges();

                // 3. Xóa giỏ hàng
                Session["GioHang"] = null;

                // 4. Thông báo thành công
                TempData["ThongBao"] = "Đơn hàng của quý khách đã được chúng tôi ghi nhận. Chúng tôi sẽ liên hệ quý khách trong thời gian sớm nhất và giao hàng đúng hẹn!!";
                return RedirectToAction("ThongBaoThanhCong");
            }
            catch (Exception ex)
            {
                TempData["ThongBao"] = "Lỗi: " + ex.Message;
                return RedirectToAction("XemGioHang");
            }
        }
        public ActionResult ThongBaoThanhCong()
        {
            ViewBag.ThongBao = TempData["ThongBao"];
            return View();
        }
    }
}