using _22_NguyenLeAnhKhoa_2001240206.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace _22_NguyenLeAnhKhoa_2001240206.Controllers
{
    public class HomeController : Controller
    {
        QLBanMatKinhEntities db = new QLBanMatKinhEntities();

        public ActionResult Index()
        {
            ViewBag.MSSV = "2001240206";
            ViewBag.HoVaTen = "Nguyễn Lê Anh Khoa"; 
            List<string> Hobby = new List<string>{ "Xem phim", "Nghe nhạc", "Luyện code" };
            ViewBag.Hobby = Hobby;
            return View();
        }

        public ActionResult About(int ProductID)
        {
            ViewBag.Title = "Chi tiết sản phẩm";
            Product sanpham = db.Products.FirstOrDefault(x => x.ProductID == ProductID);
            List<Product> spLienQuan = db.Products.Where(x => x.CategoryID == sanpham.CategoryID && x.ProductID != sanpham.ProductID).ToList();
            ViewBag.SanPhamLienQuan = spLienQuan;
            ViewBag.Color = db.Colors.ToList();
            return View(sanpham);
        }

        public ActionResult Details(int id)
        {
            return RedirectToAction("About", new { ProductID = id });
        }

        public ActionResult Product()
        {
            return View(db.Products.ToList());
        }

        public ActionResult _DanhMuc()
        {
            return PartialView(db.Categories.ToList());
        }

        public ActionResult TimKiemTheoDanhMuc(int CategoryID)
        {
            ViewBag.Title = "Trang chủ - Cửa hàng hoa tươi";
            List<Product> sanphamtheoDM = db.Products.Where(x => x.CategoryID == CategoryID).ToList();
            return View("Product", sanphamtheoDM);
        }

        public ActionResult TimKiem(string keyword)
        {
            List<Product> sanphamtheoTen = db.Products.Where(x => x.ProductName.ToLower().Contains(keyword.ToLower().Trim())).ToList();
            return View("Product", sanphamtheoTen);
        }
    }
}
