using _22_NguyenLeAnhKhoa_2001240206.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace _22_NguyenLeAnhKhoa_2001240206.Controllers
{
    public class CartController : Controller
    {
        QLBanMatKinhEntities db = new QLBanMatKinhEntities();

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

        public ActionResult Them(int? id, Product sanPham)
        {
            int targetId = id ?? (sanPham != null ? sanPham.ProductID : 0);
            Cart cart = (Cart)Session["cart"];
            if (cart == null)
            {
                cart = new Cart();
            }
            Product found = db.Products.FirstOrDefault(s => s.ProductID == targetId);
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
            if (Session["Customer"] == null)
            {
                return RedirectToAction("Login", "Account");
            }
            Customer kh = (Customer)Session["Customer"];
            ViewBag.Customer = kh;
            return View(cart);
        }

        [HttpPost]
        public ActionResult ProcessPayment(string shippingAddress, string note)
        {
            Cart cart = (Cart)Session["cart"];
            if (cart == null || cart.CartList.Count == 0)
            {
                return RedirectToAction("Index");
            }
            if (Session["Customer"] == null)
            {
                return RedirectToAction("Login", "Account");
            }
            Customer kh = (Customer)Session["Customer"];

            Order donHang = new Order();
            donHang.CustomerID = kh.CustomerID;
            donHang.OrderDate = DateTime.Now;
            donHang.TotalAmount = cart.TongThanhToan();
            donHang.ShippingAddress = shippingAddress;
            donHang.StatusID = 1;
            donHang.IsPaid = false;

            db.Orders.Add(donHang);
            db.SaveChanges();

            foreach (var item in cart.CartList)
            {
                OrderDetail ct = new OrderDetail();
                ct.OrderID = donHang.OrderID;
                ct.ProductID = item.sanPham.ProductID;
                ct.Quantity = item.soLuong;
                ct.UnitPrice = item.sanPham.Price;
                db.OrderDetails.Add(ct);
            }
            db.SaveChanges();

            ViewBag.OrderID = donHang.OrderID;
            ViewBag.Customer = kh;
            ViewBag.Total = cart.TongThanhToan();
            ViewBag.Address = shippingAddress;
            Session["cart"] = null;
            return View("PaymentSuccess");
        }
    }
}
