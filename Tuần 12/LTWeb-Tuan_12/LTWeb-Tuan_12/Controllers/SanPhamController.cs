using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LTWeb_Tuan_12.Controllers
{
    public class SanPhamController : Controller
    {
        QL_HoaEntities db = new QL_HoaEntities();

        public ActionResult Index(int? maLoai, int? maNCC)
        {
            List<tblSanPham> list;

            if (maLoai != null)
            {
                tblLoaiSP loai = db.tblLoaiSP.FirstOrDefault(l => l.MaLoai == maLoai);
                if (loai != null)
                {
                    ViewBag.Found = loai.TenLoai;
                }
                list = db.tblSanPham.Where(s => s.LoaiSP == maLoai).ToList();
            }
            else if (maNCC != null)
            {
                tblNCC ncc = db.tblNCC.FirstOrDefault(n => n.MaNCC == maNCC);
                if (ncc != null)
                {
                    ViewBag.Found = ncc.TenNCC;
                }
                list = db.tblSanPham.Where(s => s.NCC == maNCC).ToList();
            }
            else
            {
                list = db.tblSanPham.ToList();
            }

            return View(list);
        }

        public ActionResult ChiTiet(int id)
        {
            tblSanPham sp = db.tblSanPham.FirstOrDefault(s => s.MaSP == id);
            if (sp == null)
            {
                return RedirectToAction("Index");
            }

            ViewBag.SanPhamLienQuan = db.tblSanPham
                .Where(s => s.LoaiSP == sp.LoaiSP && s.MaSP != sp.MaSP)
                .ToList();

            return View(sp);
        }

        public ActionResult Details(int id)
        {
            return RedirectToAction("ChiTiet", new { id = id });
        }

        public ActionResult TimKiem(string keyword)
        {
            if (string.IsNullOrEmpty(keyword))
            {
                return RedirectToAction("Index");
            }

            List<tblSanPham> list = db.tblSanPham
                .Where(s => s.TenSP.ToLower().Contains(keyword.ToLower().Trim()))
                .ToList();

            ViewBag.Found = "Kết quả tìm kiếm cho: \"" + keyword.Trim() + "\"";
            return View("Index", list);
        }

        public ActionResult TimKiemNangCao(string keyword, int? maNCC, string sapXep)
        {
            ViewBag.NCC = new SelectList(db.tblNCC, "MaNCC", "TenNCC", maNCC);
            ViewBag.Keyword = keyword;
            ViewBag.SapXep = sapXep;

            List<tblSanPham> list = db.tblSanPham.ToList();

            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(s => s.TenSP.ToLower().Contains(keyword.ToLower().Trim())).ToList();
            }

            if (maNCC != null)
            {
                list = list.Where(s => s.NCC == maNCC).ToList();
            }

            if (sapXep == "asc")
            {
                list = list.OrderBy(s => s.GiaBan).ToList();
            }
            else if (sapXep == "desc")
            {
                list = list.OrderByDescending(s => s.GiaBan).ToList();
            }

            return View(list);
        }

        public ActionResult Create()
        {
            ViewBag.LoaiSP = new SelectList(db.tblLoaiSP, "MaLoai", "TenLoai");
            ViewBag.NCC = new SelectList(db.tblNCC, "MaNCC", "TenNCC");
            return View();
        }

        [HttpPost]
        public ActionResult CreateOnSubmit(tblSanPham sp, HttpPostedFileBase Image)
        {
            if (ModelState.IsValid)
            {
                if (Image != null && Image.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(Image.FileName);
                    string Dir = "/Content/Images/";
                    string physicalDir = Server.MapPath(Dir);
                    if (!Directory.Exists(physicalDir))
                    {
                        Directory.CreateDirectory(physicalDir);
                    }
                    string path = Path.Combine(physicalDir, fileName);
                    Image.SaveAs(path);
                    sp.AnhDaiDien = fileName;
                }

                db.tblSanPham.Add(sp);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.LoaiSP = new SelectList(db.tblLoaiSP, "MaLoai", "TenLoai", sp.LoaiSP);
            ViewBag.NCC = new SelectList(db.tblNCC, "MaNCC", "TenNCC", sp.NCC);
            return View("Create", sp);
        }
    }
}
