
USE QuanLyTruyenTranh;

-- ==========================
-- Bảng Truyện
-- ==========================
CREATE TABLE Truyen (
    MaTruyen INT PRIMARY KEY IDENTITY(1,1),
    TenTruyen NVARCHAR(100) NOT NULL,
    TheLoai NVARCHAR(50),
    TacGia NVARCHAR(50),
    GiaBan DECIMAL(10,2),
    SoLuong INT
);
GO

-- ==========================
-- Bảng Khách hàng
-- ==========================
CREATE TABLE KhachHang (
    MaKH INT PRIMARY KEY IDENTITY(1,1),
    TenKH NVARCHAR(100) NOT NULL,
    SDT NVARCHAR(15),
    DiaChi NVARCHAR(200)
);
GO

-- ==========================
-- Bảng Nhân viên
-- ==========================
CREATE TABLE NhanVien (
    MaNV INT PRIMARY KEY IDENTITY(1,1),
    TenNV NVARCHAR(100) NOT NULL,
    SDT NVARCHAR(20),
    ChucVu NVARCHAR(50)
);
GO

-- ==========================
-- Bảng Hóa đơn
-- ==========================
CREATE TABLE HoaDon (
    MaHD INT PRIMARY KEY IDENTITY(1,1),
    NgayLap DATE,
    MaKH INT,
    MaTruyen INT,
    SoLuong INT,
    TongTien DECIMAL(10,2),
    FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH),
    FOREIGN KEY (MaTruyen) REFERENCES Truyen(MaTruyen)
);
GO

-- ==========================
-- Thêm dữ liệu mẫu
-- ==========================

-- Truyện
INSERT INTO Truyen (TenTruyen, TheLoai, TacGia, GiaBan, SoLuong) VALUES
(N'Doraemon', N'Thiếu nhi', N'Fujiko F. Fujio', 15000, 50),
(N'One Piece', N'Phiêu lưu', N'Eiichiro Oda', 20000, 100),
(N'Conan', N'Trinh thám', N'Aoyama Gosho', 18000, 70);

-- Khách hàng
INSERT INTO KhachHang (TenKH, SDT, DiaChi) VALUES
(N'Nguyễn Thế Hùng', '0912345678', N'Thái Bình'),
(N'Đỗ Bá Quyền', '0987654321', N'Hà Nội'),
(N'Khúc Ngọc Tiến Đạt', '0901234567', N'Thái Bình');

-- Nhân viên
INSERT INTO NhanVien (TenNV, SDT, ChucVu) VALUES
(N'Nguyễn Đăng Duy', '0911111111', N'Quản lý'),
(N'Phạm Tuấn Minh', '0922222222', N'Bán hàng'),
(N'Nguyễn Thị Quỳnh Như', '0933333333', N'Thu ngân');

-- Hóa đơn
INSERT INTO HoaDon (NgayLap, MaKH, MaTruyen, SoLuong, TongTien) VALUES
('2025-09-22', 1, 1, 2, 30000),
('2025-09-22', 2, 2, 1, 20000),
('2025-09-22', 3, 3, 3, 54000);
GO

-- ==========================
-- View thống kê doanh thu
-- ==========================
IF OBJECT_ID('dbo.vw_DoanhThuNgay', 'V') IS NOT NULL DROP VIEW dbo.vw_DoanhThuNgay;
GO
CREATE VIEW vw_DoanhThuNgay AS
SELECT CAST(NgayLap AS DATE) AS Ngay, SUM(TongTien) AS DoanhThu
FROM HoaDon
GROUP BY CAST(NgayLap AS DATE);
GO

IF OBJECT_ID('dbo.vw_DoanhThuThang', 'V') IS NOT NULL DROP VIEW dbo.vw_DoanhThuThang;
GO
CREATE VIEW vw_DoanhThuThang AS
SELECT YEAR(NgayLap) AS Nam, MONTH(NgayLap) AS Thang, SUM(TongTien) AS DoanhThu
FROM HoaDon
GROUP BY YEAR(NgayLap), MONTH(NgayLap);
GO