using LTWeb10.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LTWeb10.Controllers
{
    public class HomeController : Controller
    {
        private Model1 db = new Model1();
        public ActionResult Index()
        {
            // Hiển thị tên khách hàng nếu đã đăng nhập
            ViewBag.TenKH = Session["TenKH"]?.ToString();
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        // Bài 1:
        // GET: Hiển thị form đăng nhập
        [HttpGet]
        public ActionResult DangNhap()
        {
            return View();
        }

        // POST: Xử lý đăng nhập
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DangNhap(DangNhapViewModel model)
        {
            if (ModelState.IsValid)
            {
                string tenKH = model.TenKH.Trim();
                string matKhau = model.MatKhau.Trim();
                var khachHang = db.tbl_KhachHang
                    .FirstOrDefault(k => k.TenKH == model.TenKH && k.MatKhau == model.MatKhau);

                if (khachHang != null)
                {
                    // Lưu vào Session
                    Session["MaKH"] = khachHang.MaKhachHang;
                    Session["TenKH"] = khachHang.TenKH;

                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("", "Tên khách hàng hoặc mật khẩu không đúng!");
                }
            }

            return View(model);
        }

        // Đăng xuất
        public ActionResult DangXuat()
        {
            Session.Clear();
            return RedirectToAction("Index");
        }

        // Bài 2:
        [HttpGet]
        public ActionResult SanPham(string search = "")
        {
            // Kiểm tra đăng nhập
            if (Session["TenKH"] == null)
            {
                return RedirectToAction("DangNhap");
            }

            var sanPhams = db.tbl_SanPham.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                sanPhams = sanPhams.Where(p => p.TenSP.Contains(search));
            }

            ViewBag.Search = search;
            return View(sanPhams.ToList());
        }

        // Bài 3:
        // Xem chi tiết sản phẩm
        public ActionResult ChiTiet(int id)
        {
            var sp = db.tbl_SanPham.Find(id);
            if (sp == null)
                return HttpNotFound();

            return View(sp);
        }
    }
}