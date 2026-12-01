using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace _22_NguyenLeAnhKhoa_2001240206.Controllers
{
    public class SanPhamController : Controller
    {
        QL_NongSanEntities db = new QL_NongSanEntities();

        public ActionResult Index(int? maLoai, int? maNCC)
        {
            List<SanPham> list;

            if (maLoai != null)
            {
                LoaiSanPham loai = db.LoaiSanPham.FirstOrDefault(l => l.MaLoai == maLoai);
                if (loai != null)
                {
                    ViewBag.Found = loai.TenLoai;
                }
                list = db.SanPham.Where(s => s.MaNCC == maLoai).ToList();
            }
            else if (maNCC != null)
            {
                NhaCungCap ncc = db.NhaCungCap.FirstOrDefault(n => n.MaNCC == maNCC);
                if (ncc != null)
                {
                    ViewBag.Found = ncc.TenNCC;
                }
                list = db.SanPham.Where(s => s.MaNCC == maNCC).ToList();
            }
            else
            {
                list = db.SanPham.ToList();
            }

            return View(list);
        }

        public ActionResult ChiTiet(int id)
        {
            SanPham sp = db.SanPham.FirstOrDefault(s => s.MaSP == id);
            if (sp == null)
            {
                return RedirectToAction("Index");
            }

            ViewBag.SanPhamLienQuan = db.SanPham
                .Where(s => s.MaLoai == sp.MaLoai && s.MaSP != sp.MaSP)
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

            List<SanPham> list = db.SanPham
                .Where(s => s.TenSP.ToLower().Contains(keyword.ToLower().Trim()))
                .ToList();

            ViewBag.Found = "Kết quả tìm kiếm cho: \"" + keyword.Trim() + "\"";
            return View("Index", list);
        }

        public ActionResult TimKiemNangCao(string keyword, int? maNCC, string sapXep, int? Range)
        {
            ViewBag.NCC = new SelectList(db.NhaCungCap, "MaNCC", "TenNCC", maNCC);
            ViewBag.Keyword = keyword;
            ViewBag.SapXep = sapXep;
            ViewBag.Range = Range;

            List<SanPham> list = db.SanPham.ToList();
            if (Range == 1)
                list = list.Where(s => s.GiaBan <= 60000).ToList();
            if (Range == 2)
                list = list.Where(s => s.GiaBan >= 60000 && s.GiaBan <= 120000).ToList();
            if (Range == 3)
                list = list.Where(s => s.GiaBan >= 120000).ToList();
                

            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(s => s.TenSP.ToLower().Contains(keyword.ToLower().Trim())).ToList();
            }

            if (maNCC != null)
            {
                list = list.Where(s => s.MaNCC == maNCC).ToList();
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
            ViewBag.LoaiSP = new SelectList(db.LoaiSanPham, "MaLoai", "TenLoai");
            ViewBag.NCC = new SelectList(db.NhaCungCap, "MaNCC", "TenNCC");
            return View();
        }

        [HttpPost]
        public ActionResult CreateOnSubmit(SanPham sp, HttpPostedFileBase Image)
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
                    sp.HinhDaiDien = fileName;
                }

                db.SanPham.Add(sp);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.LoaiSP = new SelectList(db.LoaiSanPham, "MaLoai", "TenLoai", sp.LoaiSanPham);
            ViewBag.NCC = new SelectList(db.NhaCungCap, "MaNCC", "TenNCC", sp.NhaCungCap);
            return View("Create", sp);
        }
    }
}