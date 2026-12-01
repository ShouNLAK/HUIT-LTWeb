using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LTWeb_Tuan_12.Controllers
{
    public class DanhMucController : Controller
    {
        QL_HoaEntities db = new QL_HoaEntities();

        [ChildActionOnly]
        public PartialViewResult _LoaiSP()
        {
            List<tblLoaiSP> dsLoai = db.tblLoaiSP.ToList();
            return PartialView(dsLoai);
        }

        [ChildActionOnly]
        public PartialViewResult _NCC()
        {
            List<tblNCC> dsNCC = db.tblNCC.ToList();
            return PartialView(dsNCC);
        }
    }
}
