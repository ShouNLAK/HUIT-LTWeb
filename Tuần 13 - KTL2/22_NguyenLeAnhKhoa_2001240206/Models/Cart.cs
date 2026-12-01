using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _22_NguyenLeAnhKhoa_2001240206.Models
{
    public class Cart
    {
        public List<CartItem> CartList { get; set; }

        public Cart()
        {
            CartList = new List<CartItem>();
        }

        public int TongSoLuong()
        {
            return CartList.Sum(x => x.SoLuong);
        }

        public decimal TongThanhTien()
        {
            return CartList.Sum(x => x.ThanhTien);
        }

        public decimal TongThanhToan()
        {
            return TongThanhTien();
        }

        public void Them(SanPham sanPham, int soLuong = 1)
        {
            if (sanPham == null || soLuong <= 0)
            {
                return;
            }
            CartItem sp = CartList.FirstOrDefault(x => x.SanPham.MaSP == sanPham.MaSP);
            if (sp == null)
            {
                CartList.Add(new CartItem(sanPham, soLuong));
            }
            else
            {
                sp.SoLuong += soLuong;
            }
        }

        public void Tang(int id)
        {
            CartItem sp = CartList.FirstOrDefault(x => x.SanPham.MaSP == id);
            if (sp != null)
            {
                sp.SoLuong += 1;
            }
        }

        public void Giam(int id)
        {
            CartItem sp = CartList.FirstOrDefault(x => x.SanPham.MaSP == id);
            if (sp != null)
            {
                sp.SoLuong -= 1;
                if (sp.SoLuong <= 0)
                {
                    CartList.Remove(sp);
                }
            }
        }

        public void CapNhat(int id, int soLuong)
        {
            CartItem sp = CartList.FirstOrDefault(x => x.SanPham.MaSP == id);
            if (sp != null)
            {
                if (soLuong <= 0)
                {
                    CartList.Remove(sp);
                }
                else
                {
                    sp.SoLuong = soLuong;
                }
            }
        }

        public void Xoa(int id)
        {
            CartItem sp = CartList.FirstOrDefault(x => x.SanPham.MaSP == id);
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