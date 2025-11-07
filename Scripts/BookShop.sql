Create database BookShop
Use BookShop
Go

Create table tbl_SanPham
(
	MaSanPham int primary key,
	TenSP nvarchar(100),
	DonGia decimal,
	HinhAnh nvarchar(100),
	MoTa nvarchar(100),
	SoLuongTon int
)

Create table tbl_KhachHang
(
	MaKhachHang int primary key,
	TenKH nvarchar(100),
	DiaChi nvarchar(100),
	SoDienThoai char(10)
)

Create table tbl_HoaDon
(
	MaHoaDon int primary key,
	NgayHoaDon datetime,
	MaKH int,
	Foreign key (MaKH) references tbl_KhachHang (MaKhachHang)
)

Create table tbl_ChiTiet
(
	MaHD int,
	MaSP int,
	SoLuong int,
	Primary key (MaHD, MaSP),
	Foreign key (MaHD) references tbl_HoaDon (MaHoaDon),
	Foreign key (MaSP) references tbl_SanPham (MaSanPham)
)

ALTER TABLE tbl_KhachHang
ADD MatKhau NVARCHAR(50) NULL;

INSERT INTO tbl_KhachHang (MaKhachHang, TenKH, DiaChi, SoDienThoai, MatKhau)
VALUES (1, N'Nguyễn Văn A', N'Hà Nội', '0123456789', '123456');

INSERT INTO tbl_SanPham (MaSanPham, TenSP, DonGia, HinhAnh, MoTa, SoLuongTon) VALUES 
	(1, N'Là Não Em Không Biết', 64200, 'lenaoemkhongbiet.jpg', 'Sách hay', 10),
	(2, N'Đạo Tình', 77000, 'daotinh.jpg', 'Tiểu thuyết', 15),
	(3, N'Em Là Nhà', 58800, 'emlanha.jpg', 'Tản văn', 20),
	(4, N'Yêu', 53200, 'yeu.jpg', 'Thơ', 12),
	(5, N'Khu Vườn Ngôn Từ', 71250, 'khuvuonngontu.jpg', 'Tiểu thuyết', 8),
	(6, N'Kỳ Án Ánh Trăng', 115500, 'kyananhtrang.jpg', 'Hồi ký', 5),
	(7, N'Người Truyền Ký Ức', 49640, 'nguoitruyenkyuc.jpg', 'Khoa học viễn tưởng', 7),
	(8, N'Cuộc Sống Không Giới Hạn', 74000, 'cuocsong.jpg', 'Tự truyện', 9);