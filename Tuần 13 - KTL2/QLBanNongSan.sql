-- Tạo hoặc sử dụng cơ sở dữ liệu QLBanNongSan
CREATE DATABASE QL_NongSan;
GO

USE QL_NongSan;
GO

-- ========================================
-- TẠO CÁC BẢNG CHÍNH
-- ========================================

CREATE TABLE NhaCungCap (
    MaNCC INT IDENTITY(1,1) PRIMARY KEY,
    TenNCC NVARCHAR(100),
    DiaChi NVARCHAR(255),
    DienThoai NVARCHAR(20)
);

CREATE TABLE LoaiSanPham (
    MaLoai INT IDENTITY(1,1) PRIMARY KEY,
    TenLoai NVARCHAR(100),
    MoTa NVARCHAR(255)
);

CREATE TABLE SanPham (
    MaSP INT IDENTITY(1,1) PRIMARY KEY,
    TenSP NVARCHAR(200),
    NamSX INT, -- Năm thu hoạch / đóng gói
    SoLuongTon INT, -- Số lượng tồn kho (tính theo kg / hộp / túi)
    GiaBan DECIMAL(18,2),
    MoTa NVARCHAR(MAX),
    HinhDaiDien NVARCHAR(255),
    MaLoai INT FOREIGN KEY REFERENCES LoaiSanPham(MaLoai),
    MaNCC INT FOREIGN KEY REFERENCES NhaCungCap(MaNCC)
);

CREATE TABLE HinhAnh (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    MaSP INT FOREIGN KEY REFERENCES SanPham(MaSP),
    TenHinh NVARCHAR(255)
);

CREATE TABLE KhachHang (
    MaKH INT IDENTITY(1,1) PRIMARY KEY,
    TenKH NVARCHAR(100),
    MatKhau NVARCHAR(100),
    GioiTinh NVARCHAR(10),
    NamSinh INT,
    Avatar NVARCHAR(255),
    DienThoai NVARCHAR(20),
    Email NVARCHAR(100),
    DiaChi NVARCHAR(255)
);

CREATE TABLE VaiTro (
    IDVaiTro INT IDENTITY(1,1) PRIMARY KEY,
    TenVaiTro NVARCHAR(50),
    MoTa NVARCHAR(255)
);

CREATE TABLE NhanVien (
    MaNV INT IDENTITY(1,1) PRIMARY KEY,
    MatKhau NVARCHAR(100),
    TenNV NVARCHAR(100),
    GioiTinh NVARCHAR(10),
    NamSinh INT,
    VaiTro INT FOREIGN KEY REFERENCES VaiTro(IDVaiTro)
);

CREATE TABLE TinhTrang (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    TinhTrangHoaDon NVARCHAR(50)
);

CREATE TABLE HoaDon (
    MaHD INT IDENTITY(1,1) PRIMARY KEY,
    MaKH INT FOREIGN KEY REFERENCES KhachHang(MaKH),
    MaNV INT FOREIGN KEY REFERENCES NhanVien(MaNV),
    NgayLap DATETIME,
    TongTien DECIMAL(18,2),
    TinhTrang INT FOREIGN KEY REFERENCES TinhTrang(ID),
    DiaChiGiaoHang NVARCHAR(255),
    DaThanhToan BIT
);

CREATE TABLE ChiTietHoaDon (
    MaHD INT FOREIGN KEY REFERENCES HoaDon(MaHD),
    MaSP INT FOREIGN KEY REFERENCES SanPham(MaSP),
    SoLuong INT,
    GiaBan DECIMAL(18,2),
    PRIMARY KEY (MaHD, MaSP)
);
GO


-- ========================================
-- DỮ LIỆU MẪU
-- ========================================

INSERT INTO NhaCungCap (TenNCC, DiaChi, DienThoai)
VALUES 
(N'Hợp tác xã Rau Sạch Đà Lạt', N'Đà Lạt, Lâm Đồng', '02633821456'),
(N'Nông Trại Trái Cây Miền Tây', N'Cái Bè, Tiền Giang', '02733987654'),
(N'Công ty Nông Sản Hữu Cơ Tây Nguyên', N'Buôn Ma Thuột, Đắk Lắk', '02623669999');

INSERT INTO LoaiSanPham (TenLoai, MoTa)
VALUES 
(N'Rau củ tươi', N'Các loại rau ăn lá và củ quả canh tác theo tiêu chuẩn VietGAP, hữu cơ'),
(N'Trái cây đặc sản', N'Trái cây tươi ngon thu hoạch tại vườn từ các vùng miền'),
(N'Ngũ cốc & Hạt dinh dưỡng', N'Các loại gạo đặc sản, đậu và hạt sấy tự nhiên'),
(N'Nông sản chế biến & Khô', N'Trái cây sấy dẻo, mật ong nguyên chất, trà và cà phê rang mộc');

-- ========================================
-- 20 SẢN PHẨM NÔNG SẢN
-- ========================================

INSERT INTO SanPham (TenSP, NamSX, SoLuongTon, GiaBan, MoTa, MaLoai, HinhDaiDien, MaNCC)
VALUES
(N'Cà Chua Bi Hữu Cơ Đà Lạt (500g)', 2026, 120, 35000, N'Canh tác trong nhà kính theo tiêu chuẩn hữu cơ, quả căng mọng, vị ngọt thanh tự nhiên, thích hợp ăn sống hoặc làm salad.', 1, N'hinh1.jpg', 1),
(N'Cà Rốt Đà Lạt Loại 1 (1kg)', 2026, 150, 28000, N'Củ chắc, màu cam đậm tự nhiên, giàu vitamin A, không sử dụng chất bảo quản sau thu hoạch.', 1, N'hinh2.jpg', 1),
(N'Bông Cải Xanh Hữu Cơ (500g)', 2026, 80, 42000, N'Bông cải xanh tươi giòn, thu hoạch mỗi sáng sớm tại nông trại Đà Lạt, vận chuyển xe lạnh trong ngày.', 1, N'hinh3.jpg', 1),
(N'Khoai Lang Mật Tà Nung (1kg)', 2026, 200, 38000, N'Khoai lang ruột vàng cam, dẻo ngọt và tươm mật khi nướng hoặc hấp chín.', 1, N'hinh4.jpg', 1),
(N'Rau Xà Lách Thủy Canh (500g)', 2026, 90, 32000, N'Rau xà lách giòn ngọt, trồng theo phương pháp thủy canh hồi lưu sạch khuẩn, an toàn tuyệt đối.', 1, N'hinh5.jpg', 1),
(N'Xoài Cát Hòa Lộc Loại Đặc Biệt (1kg)', 2026, 100, 85000, N'Đặc sản Cái Bè Tiền Giang, thịt xoài dày, dẻo mịn, vị ngọt đậm và hương thơm nồng nàn.', 2, N'hinh6.jpg', 2),
(N'Bưởi Da Xanh Bến Tre (Trái ~1.5kg)', 2026, 75, 95000, N'Tép bưởi hồng đỏ, mọng nước, vị ngọt thanh không hạt, đạt chuẩn xuất khẩu.', 2, N'hinh7.jpg', 2),
(N'Sầu Riêng Ri6 Cơm Vàng (1kg)', 2026, 60, 145000, N'Cơm vàng ươm, hạt lép, vị béo ngậy và ngọt sắc, cắt già tự nhiên tại vườn miền Tây.', 2, N'hinh8.jpg', 2),
(N'Thanh Long Ruột Đỏ Long An (1kg)', 2026, 130, 45000, N'Trái to tròn, vỏ mỏng, ruột đỏ đậm giàu chất chống oxy hóa, vị ngọt mát.', 2, N'hinh9.jpg', 2),
(N'Bơ Sáp 034 Lâm Đồng (1kg)', 2026, 85, 75000, N'Quả dáng dài, hạt nhỏ, thịt bơ vàng dẻo quánh và béo ngậy tự nhiên.', 2, N'hinh10.jpg', 1),
(N'Gạo ST25 Sóc Trăng Túi 5kg', 2026, 110, 195000, N'Gạo ngon nhất thế giới, hạt dài trắng trong, cơm dẻo mềm, thơm nhẹ hương lá dứa và cốm non.', 3, N'hinh11.jpg', 2),
(N'Hạt Macca Đắk Lắk Nứt Vỏ (500g)', 2026, 95, 165000, N'Hạt macca thu hoạch tại Tây Nguyên, sấy lạnh giữ nguyên độ giòn béo và dưỡng chất.', 3, N'hinh12.jpg', 3),
(N'Hạt Điều Rang Muối Bình Phước (500g)', 2026, 120, 155000, N'Hạt điều loại A nguyên hạt, rang củi truyền thống với lượng muối vừa phải, giòn rụm.', 3, N'hinh13.jpg', 3),
(N'Đậu Đen Xanh Lòng Hữu Cơ (1kg)', 2026, 140, 65000, N'Hạt đều, mẩy, ruột xanh giàu dinh dưỡng, thích hợp nấu chè, hầm xương hoặc rang nước uống.', 3, N'hinh14.jpg', 3),
(N'Gạo Lứt Huyết Rồng Hữu Cơ (2kg)', 2026, 100, 88000, N'Giữ nguyên lớp cám giàu vitamin nhóm B và chất xơ, hỗ trợ thực dưỡng và kiểm soát đường huyết.', 3, N'hinh15.jpg', 2),
(N'Mật Ong Hoa Cà Phê Nguyên Chất (500ml)', 2026, 70, 180000, N'Khai thác trực tiếp từ mùa hoa cà phê Tây Nguyên, màu vàng hổ phách, vị ngọt dịu không gắt.', 4, N'hinh16.jpg', 3)

-- ========================================
-- HÌNH ẢNH PHỤ
-- ========================================

INSERT INTO HinhAnh (MaSP, TenHinh)
VALUES
(1, N'hinh1a.jpg'), (1, N'hinh1b.jpg'),
(2, N'hinh2a.jpg'),
(3, N'hinh3a.jpg'), (3, N'hinh3b.jpg'),
(4, N'hinh4a.jpg'),
(6, N'hinh6a.jpg'), (6, N'hinh6b.jpg'),
(8, N'hinh8a.jpg'),
(11, N'hinh11a.jpg'),
(16, N'hinh16a.jpg');

-- ========================================
-- KHÁCH HÀNG / NHÂN VIÊN / HÓA ĐƠN
-- ========================================

INSERT INTO KhachHang (TenKH, MatKhau, GioiTinh, NamSinh, Avatar, DienThoai, Email, DiaChi)
VALUES 
(N'Lê Ngọc Anh', N'123456', N'Nữ', 1999, N'avt1.jpg', '0909123456', 'anh@gmail.com', N'TP. Hồ Chí Minh'),
(N'Phạm Thanh Tùng', N'abcdef', N'Nam', 1995, N'avt2.jpg', '0911222333', 'tung@gmail.com', N'Hà Nội'),
(N'Nguyễn Thị Lan', N'pass123', N'Nữ', 2000, N'avt3.jpg', '0987654321', 'lan@yahoo.com', N'Đà Nẵng');

INSERT INTO VaiTro (TenVaiTro, MoTa)
VALUES 
(N'Admin', N'Quản lý hệ thống'),
(N'Nhân viên', N'Quản lý đơn hàng và kho nông sản');

INSERT INTO NhanVien (MatKhau, TenNV, GioiTinh, NamSinh, VaiTro)
VALUES 
(N'admin123', N'Nguyễn Minh Đức', N'Nam', 1990, 1),
(N'nv123', N'Trần Thị Hoa', N'Nữ', 1993, 2),
(N'nv456', N'Lê Văn Cường', N'Nam', 1994, 2);

INSERT INTO TinhTrang (TinhTrangHoaDon)
VALUES 
(N'Đang chờ xử lý'),
(N'Đã giao hàng'),
(N'Đã hủy');

-- Dữ liệu hóa đơn khớp chính xác với tổng tiền trong chi tiết hóa đơn
INSERT INTO HoaDon (MaKH, MaNV, NgayLap, TongTien, TinhTrang, DiaChiGiaoHang, DaThanhToan)
VALUES 
(1, 1, '2026-11-20 08:30:00', 105000, 2, N'Quận 1, TP. Hồ Chí Minh', 1), -- 3 * 35.000
(2, 2, '2026-11-22 14:15:00', 280000, 2, N'Cầu Giấy, Hà Nội', 1),        -- 1 * 195.000 + 1 * 85.000
(3, 2, '2026-11-25 09:45:00', 345000, 1, N'Hải Châu, Đà Nẵng', 0),       -- 1 * 165.000 + 1 * 180.000
(1, 3, '2026-11-28 16:20:00', 145000, 3, N'Tân Phú, TP. Hồ Chí Minh', 0); -- 1 * 145.000

INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, GiaBan)
VALUES 
(1, 1, 3, 35000),
(2, 11, 1, 195000),
(2, 6, 1, 85000),
(3, 12, 1, 165000),
(3, 16, 1, 180000),
(4, 8, 1, 145000);
GO