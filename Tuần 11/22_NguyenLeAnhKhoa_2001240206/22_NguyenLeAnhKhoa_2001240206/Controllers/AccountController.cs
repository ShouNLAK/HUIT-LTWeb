using _22_NguyenLeAnhKhoa_2001240206.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace _22_NguyenLeAnhKhoa_2001240206.Controllers
{
    public class AccountController : Controller
    {
        QLBanMatKinhEntities db = new QLBanMatKinhEntities();

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login_Check(string username, string password)
        {
            Customer found = db.Customers.FirstOrDefault(s => (s.Email == username || s.Phone == username || s.FullName == username) && s.Password == password);
            if (found != null)
            {
                Session["Customer"] = found;
                Session["Username"] = found.FullName;
                return RedirectToAction("Product", "Home");
            }
            else
            {
                ViewBag.Error = "Tên đăng nhập hoặc mật khẩu không chính xác!";
                return View("Login");
            }
        }

        public ActionResult Logout()
        {
            Session.Remove("Customer");
            Session.Remove("Username");
            return RedirectToAction("Index", "Home");
        }
    }
}
