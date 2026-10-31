using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _22_NguyenLeAnhKhoa_2001240206.Models
{
    public class Cart
    {
        public List<CartItem> CartList { get; set; }

        public decimal TongThanhTien()
        {
            return CartList.Sum(x => x.thanhTien);
        }

        public decimal TongThanhToan()
        {
            return TongThanhTien() + (CartList.Count > 0 ? 30000 : 0);
        }

        public Cart()
        {
            CartList = new List<CartItem>();
        }

        public void Them(Product sanPham, int soLuong = 1)
        {
            if (sanPham == null)
            {
                return;
            }
            CartItem sp = CartList.FirstOrDefault(x => x.sanPham.ProductID == sanPham.ProductID);
            if (sp == null)
            {
                CartItem item = new CartItem(sanPham, soLuong);
                CartList.Add(item);
            }
            else
            {
                sp.soLuong += soLuong;
            }
        }

        public void Tang(int id)
        {
            CartItem sp = CartList.FirstOrDefault(x => x.sanPham.ProductID == id);
            if (sp != null)
            {
                sp.soLuong += 1;
            }
        }

        public void Giam(int id)
        {
            CartItem sp = CartList.FirstOrDefault(x => x.sanPham.ProductID == id);
            if (sp != null)
            {
                sp.soLuong -= 1;
                if (sp.soLuong <= 0)
                {
                    CartList.Remove(sp);
                }
            }
        }

        public void CapNhat(int id, int soLuong)
        {
            CartItem sp = CartList.FirstOrDefault(x => x.sanPham.ProductID == id);
            if (sp != null)
            {
                if (soLuong <= 0)
                {
                    CartList.Remove(sp);
                }
                else
                {
                    sp.soLuong = soLuong;
                }
            }
        }

        public void Xoa(int id)
        {
            CartItem sp = CartList.FirstOrDefault(x => x.sanPham.ProductID == id);
            if (sp != null)
            {
                CartList.Remove(sp);
            }
        }

        public void Clear()
        {
            CartList.Clear();
        }
    }
}
