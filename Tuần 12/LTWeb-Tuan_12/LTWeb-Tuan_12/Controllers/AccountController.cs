using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LTWeb_Tuan_12.Controllers
{
    public class AccountController : Controller
    {
        QL_HoaEntities db = new QL_HoaEntities();

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login_Check(string email, string password)
        {
            tblKhachHang found = db.tblKhachHang.FirstOrDefault(s => s.Email == email && s.MatKhau == password);
            if (found != null)
            {
                Session["KhachHang"] = found;
                Session["Username"] = found.TenKH;
                return RedirectToAction("Index", "SanPham");
            }
            else
            {
                ViewBag.Error = "Email hoặc mật khẩu không chính xác!";
                return View("Login");
            }
        }

        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Register_Save(tblKhachHang kh, string ConfirmMatKhau, HttpPostedFileBase Avatar)
        {
            if (kh.MatKhau != ConfirmMatKhau)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp!";
                return View("Register", kh);
            }

            tblKhachHang existing = db.tblKhachHang.FirstOrDefault(s => s.Email == kh.Email);
            if (existing != null)
            {
                ViewBag.Error = "Email này đã được đăng ký!";
                return View("Register", kh);
            }

            if (ModelState.IsValid)
            {
                if (Avatar == null && Request.Files.Count > 0)
                {
                    Avatar = Request.Files["Avatar"] ?? Request.Files[0];
                }

                if (Avatar != null && Avatar.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(Avatar.FileName);
                    string Dir = "/Content/Images/";
                    string physicalDir = Server.MapPath(Dir);
                    if (!Directory.Exists(physicalDir))
                    {
                        Directory.CreateDirectory(physicalDir);
                    }
                    string path = Path.Combine(physicalDir, fileName);
                    Avatar.SaveAs(path);
                    kh.Avarta = fileName;
                }

                db.tblKhachHang.Add(kh);
                db.SaveChanges();

                return RedirectToAction("Login");
            }

            return View("Register", kh);
        }

        public ActionResult Logout()
        {
            Session.Remove("KhachHang");
            Session.Remove("Username");
            return RedirectToAction("Index", "SanPham");
        }

        public ActionResult LichSu()
        {
            tblKhachHang kh = Session["KhachHang"] as tblKhachHang;
            if (kh == null)
            {
                return RedirectToAction("Login", "Account");
            }

            List<tblHoaDon> history = db.tblHoaDon
                .Where(x => x.MaKH == kh.MaKH)
                .OrderByDescending(x => x.NgayLap)
                .ToList();

            return View(history);
        }

        public ActionResult ChiTietHD(int maHD)
        {
            tblKhachHang kh = Session["KhachHang"] as tblKhachHang;
            if (kh == null)
            {
                return RedirectToAction("Login", "Account");
            }

            tblHoaDon hd = db.tblHoaDon.FirstOrDefault(x => x.MaHD == maHD && x.MaKH == kh.MaKH);
            if (hd == null)
            {
                return RedirectToAction("LichSu");
            }

            ViewBag.HoaDon = hd;
            List<tblChiTietHoaDon> details = db.tblChiTietHoaDon.Where(x => x.MaHD == maHD).ToList();
            return View(details);
        }
    }
}
