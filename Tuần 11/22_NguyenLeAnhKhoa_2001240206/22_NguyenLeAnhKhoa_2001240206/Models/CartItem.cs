using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _22_NguyenLeAnhKhoa_2001240206.Models
{
    public class CartItem
    {
        public Product sanPham { get; set; }
        public int soLuong { get; set; }
        public decimal thanhTien
        {
            get
            {
                return (decimal)(this.sanPham.Price ?? 0) * this.soLuong;
            }
        }

        public CartItem(Product sanPham, int soLuong)
        {
            this.sanPham = sanPham;
            this.soLuong = soLuong;
        }
    }
}
