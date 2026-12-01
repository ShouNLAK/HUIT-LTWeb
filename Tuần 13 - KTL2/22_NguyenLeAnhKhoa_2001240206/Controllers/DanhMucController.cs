using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace _22_NguyenLeAnhKhoa_2001240206.Controllers
{
    public class DanhMucController : Controller
    {
        QL_NongSanEntities db = new QL_NongSanEntities();

        [ChildActionOnly]
        public PartialViewResult _LoaiSP()
        {
            List<LoaiSanPham> dsLoai = db.LoaiSanPham.ToList();
            return PartialView(dsLoai);
        }

        [ChildActionOnly]
        public PartialViewResult _NCC()
        {
            List<NhaCungCap> dsNCC = db.NhaCungCap.ToList();
            return PartialView(dsNCC);
        }
    }
}