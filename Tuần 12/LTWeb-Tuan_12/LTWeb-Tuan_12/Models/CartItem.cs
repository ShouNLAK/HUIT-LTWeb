using System;

namespace LTWeb_Tuan_12.Models
{
    public class CartItem
    {
        public tblSanPham SanPham { get; set; }
        public int SoLuong { get; set; }

        public decimal ThanhTien
        {
            get
            {
                return (decimal)(SanPham != null ? (SanPham.GiaBan ?? 0) : 0) * SoLuong;
            }
        }

        public CartItem(tblSanPham sanPham, int soLuong)
        {
            SanPham = sanPham;
            SoLuong = soLuong;
        }
    }
}
