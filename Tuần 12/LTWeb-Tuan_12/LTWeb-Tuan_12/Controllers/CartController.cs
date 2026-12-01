using LTWeb_Tuan_12.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LTWeb_Tuan_12.Controllers
{
    public class CartController : Controller
    {
        QL_HoaEntities db = new QL_HoaEntities();

        public ActionResult Index()
        {
            Cart cart = (Cart)Session["cart"];
            if (cart == null)
            {
                cart = new Cart();
                Session["cart"] = cart;
            }
            return View(cart);
        }

        public ActionResult Them(int? id, tblSanPham sanPham)
        {
            int targetId = id ?? (sanPham != null ? sanPham.MaSP : 0);
            Cart cart = (Cart)Session["cart"];
            if (cart == null)
            {
                cart = new Cart();
            }
            tblSanPham found = db.tblSanPham.FirstOrDefault(s => s.MaSP == targetId);
            if (found != null)
            {
                cart.Them(found);
            }
            Session["cart"] = cart;
            return RedirectToAction("Index");
        }

        public ActionResult Tang(int id)
        {
            Cart cart = (Cart)Session["cart"];
            if (cart != null)
            {
                cart.Tang(id);
                Session["cart"] = cart;
            }
            return RedirectToAction("Index");
        }

        public ActionResult Giam(int id)
        {
            Cart cart = (Cart)Session["cart"];
            if (cart != null)
            {
                cart.Giam(id);
                Session["cart"] = cart;
            }
            return RedirectToAction("Index");
        }

        public ActionResult CapNhat(int id, int soLuong)
        {
            Cart cart = (Cart)Session["cart"];
            if (cart != null)
            {
                cart.CapNhat(id, soLuong);
                Session["cart"] = cart;
            }
            return RedirectToAction("Index");
        }

        public ActionResult Xoa(int id)
        {
            Cart cart = (Cart)Session["cart"];
            if (cart != null)
            {
                cart.Xoa(id);
                Session["cart"] = cart;
            }
            return RedirectToAction("Index");
        }

        public ActionResult XoaTatCa()
        {
            Cart cart = (Cart)Session["cart"];
            if (cart != null)
            {
                cart.Clear();
                Session["cart"] = cart;
            }
            return RedirectToAction("Index");
        }

        public ActionResult Payment()
        {
            Cart cart = (Cart)Session["cart"];
            if (cart == null || cart.CartList.Count == 0)
            {
                return RedirectToAction("Index");
            }
            if (Session["KhachHang"] == null)
            {
                return RedirectToAction("Login", "Account");
            }
            tblKhachHang kh = (tblKhachHang)Session["KhachHang"];
            ViewBag.Customer = kh;
            return View(cart);
        }

        [HttpPost]
        public ActionResult ProcessPayment(string shippingAddress, string paymentMethod)
        {
            Cart cart = (Cart)Session["cart"];
            if (cart == null || cart.CartList.Count == 0)
            {
                return RedirectToAction("Index");
            }
            if (Session["KhachHang"] == null)
            {
                return RedirectToAction("Login", "Account");
            }
            tblKhachHang kh = (tblKhachHang)Session["KhachHang"];

            tblHoaDon donHang = new tblHoaDon();
            donHang.MaKH = kh.MaKH;
            donHang.NgayLap = DateTime.Now;
            donHang.TongTien = cart.TongThanhToan();
            donHang.DiaChiGiaoHang = shippingAddress;
            donHang.TinhTrang = 1;
            donHang.DaThanhToan = (paymentMethod == "Bank");

            db.tblHoaDon.Add(donHang);
            db.SaveChanges();

            foreach (var item in cart.CartList)
            {
                tblChiTietHoaDon ct = new tblChiTietHoaDon();
                ct.MaHD = donHang.MaHD;
                ct.MaSP = item.SanPham.MaSP;
                ct.SoLuong = item.SoLuong;
                ct.GiaBan = item.SanPham.GiaBan;
                db.tblChiTietHoaDon.Add(ct);
            }
            db.SaveChanges();

            ViewBag.OrderID = donHang.MaHD;
            ViewBag.Customer = kh;
            ViewBag.Total = cart.TongThanhToan();
            ViewBag.Address = shippingAddress;
            Session["cart"] = null;
            return View("PaymentSuccess");
        }
    }
}
