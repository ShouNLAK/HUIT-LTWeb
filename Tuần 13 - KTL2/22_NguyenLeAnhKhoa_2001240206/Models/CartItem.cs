using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _22_NguyenLeAnhKhoa_2001240206.Models
{
    public class CartItem
    {
        public SanPham SanPham { get; set; }
        public int SoLuong { get; set; }

        public decimal ThanhTien
        {
            get
            {
                return (decimal)(SanPham != null ? (SanPham.GiaBan ?? 0) : 0) * SoLuong;
            }
        }

        public CartItem(SanPham sanPham, int soLuong)
        {
            SanPham = sanPham;
            SoLuong = soLuong;
        }
    }
}