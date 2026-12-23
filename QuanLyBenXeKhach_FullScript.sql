----------------------------------------------------------------------------------
-- HUTECH - KHOA CÔNG NGHỆ THÔNG TIN
-- ĐỒ ÁN MÔN HỌC: LẬP TRÌNH WINDOWS
-- TÊN ĐỀ TÀI: Quản lý bến xe khách
-- NHÓM THỰC HIỆN: Nhóm 12 (Lớp: 24DATA1)
----------------------------------------------------------------------------------
----------------------------------------------------------------------------------

-- =============================================================================
-- PHẦN 1: TẠO CSDL VÀ SỬ DỤNG DATABASE
-- =============================================================================
USE master
GO
IF DB_ID(N'QLBenXeKhach') IS NOT NULL
BEGIN
    ALTER DATABASE QLBenXeKhach SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QLBenXeKhach;
END
GO
CREATE DATABASE QLBenXeKhach
GO
USE QLBenXeKhach
GO

-- =============================================================================
-- PHẦN 2: TẠO BẢNG VÀ CÁC RÀNG BUỘC TOÀN VẸN (PK, FK, CHECK, DEFAULT, UNIQUE)
-- =============================================================================
-- Tạo các bảng danh mục trước, bảng nghiệp vụ sau
CREATE TABLE TUYENXE (
    MaTuyen VARCHAR(10) PRIMARY KEY,
    TenTuyen NVARCHAR(100) NOT NULL,
    BenDi NVARCHAR(100) NOT NULL,
    BenDen NVARCHAR(100) NOT NULL,
    CuLy INT CONSTRAINT CK_TuyenXe_CuLy CHECK (CuLy > 0),
    ThoiGianChayChuan FLOAT CONSTRAINT CK_TuyenXe_TGChay CHECK (ThoiGianChayChuan > 0),
    GiaVeNiemYet DECIMAL(18, 2) CONSTRAINT CK_TuyenXe_GiaVe CHECK (GiaVeNiemYet >= 0)
);
GO
CREATE TABLE XEKHACH (
    BienSoXe VARCHAR(15) PRIMARY KEY,
    MaLoaiXe VARCHAR(10) NOT NULL,
    TenLoaiXe NVARCHAR(100) NOT NULL,
    TongSoGhe INT CONSTRAINT CK_XeKhach_TongSoGhe CHECK (TongSoGhe > 0),
    HanDangKiem DATE NOT NULL
);
GO
CREATE TABLE NHANVIEN (
    MaNV VARCHAR(10) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    SoDienThoai VARCHAR(15) NOT NULL UNIQUE,
    CCCD VARBINARY(256) NULL,
    VaiTro NVARCHAR(30) CONSTRAINT CK_NhanVien_VaiTro
        CHECK (VaiTro IN (N'Tài xế', N'Phụ xe', N'Bán vé', N'Điều độ')),
    HangBangLai VARCHAR(5) NULL,
    NgayHetHanBang DATE NULL
);
GO
-- Bảng tài khoản đăng nhập: mật khẩu chỉ lưu dạng băm SHA-256 (không lưu mật khẩu gốc).
CREATE TABLE TAIKHOAN (
    TenDangNhap VARCHAR(50) PRIMARY KEY,
    MatKhauHash CHAR(64) NOT NULL,
    MaNV VARCHAR(10) NULL FOREIGN KEY REFERENCES NHANVIEN(MaNV),
    VaiTro NVARCHAR(30) NOT NULL
        CONSTRAINT CK_TaiKhoan_VaiTro CHECK (VaiTro IN (N'Quản trị', N'Bán vé', N'Điều độ')),
    TrangThai NVARCHAR(20) CONSTRAINT DF_TaiKhoan_TrangThai DEFAULT N'Hoạt động'
        CONSTRAINT CK_TaiKhoan_TrangThai CHECK (TrangThai IN (N'Hoạt động', N'Bị khóa'))
);
GO
CREATE TABLE HANHKHACH (
    MaHK VARCHAR(10) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    SoDienThoai VARCHAR(15) NOT NULL,
    Email VARCHAR(100) NULL,
    PhanHangKhachHang NVARCHAR(20) CONSTRAINT DF_HanhKhach_PhanHang DEFAULT N'Thường'
        CONSTRAINT CK_HanhKhach_PhanHang CHECK (PhanHangKhachHang IN (N'Thường', N'VIP'))
);
GO
CREATE TABLE CHUYENXE (
    MaChuyen VARCHAR(15) PRIMARY KEY,
    MaTuyen VARCHAR(10) NOT NULL FOREIGN KEY REFERENCES TUYENXE(MaTuyen),
    BienSoXe VARCHAR(15) NOT NULL FOREIGN KEY REFERENCES XEKHACH(BienSoXe),
    MaTaiXe VARCHAR(10) NOT NULL FOREIGN KEY REFERENCES NHANVIEN(MaNV),
    ThoiGianKhoiHanh DATETIME NOT NULL,
    ThoiGianDenDuKien DATETIME NOT NULL,
    GiaVeApDung DECIMAL(18, 2) NOT NULL CONSTRAINT CK_ChuyenXe_GiaVe CHECK (GiaVeApDung >= 0),
    TrangThaiChuyen NVARCHAR(30) CONSTRAINT DF_ChuyenXe_TrangThai DEFAULT N'Đang mở bán'
        CONSTRAINT CK_ChuyenXe_TrangThai
        CHECK (TrangThaiChuyen IN (N'Đang mở bán', N'Đã xuất bến', N'Hoàn thành', N'Hủy chuyến')),
    CONSTRAINT CK_ChuyenXe_ThoiGian CHECK (ThoiGianDenDuKien > ThoiGianKhoiHanh)
);
GO
CREATE TABLE HOADON (
    MaDatVe VARCHAR(15) PRIMARY KEY,
    MaHK VARCHAR(10) NOT NULL FOREIGN KEY REFERENCES HANHKHACH(MaHK),
    MaNVLap VARCHAR(10) NOT NULL FOREIGN KEY REFERENCES NHANVIEN(MaNV),
    NgayDat DATETIME CONSTRAINT DF_HoaDon_NgayDat DEFAULT GETDATE(),
    TongTien DECIMAL(18, 2) CONSTRAINT DF_HoaDon_TongTien DEFAULT 0 CHECK (TongTien >= 0),
    HinhThucThanhToan NVARCHAR(30) CONSTRAINT DF_HoaDon_HTTT DEFAULT N'Tiền mặt'
        CONSTRAINT CK_HoaDon_HTTT CHECK (HinhThucThanhToan IN (N'Tiền mặt', N'Chuyển khoản', N'Ví điện tử')),
    TrangThaiThanhToan NVARCHAR(30) CONSTRAINT DF_HoaDon_TrangThaiTT DEFAULT N'Đã thanh toán'
        CONSTRAINT CK_HoaDon_TrangThaiTT
        CHECK (TrangThaiThanhToan IN (N'Chờ thanh toán', N'Đã thanh toán', N'Đã hủy'))
);
GO
CREATE TABLE CHITIETVE (
    MaVe VARCHAR(15) PRIMARY KEY,
    MaDatVe VARCHAR(15) NOT NULL FOREIGN KEY REFERENCES HOADON(MaDatVe),
    MaChuyen VARCHAR(15) NOT NULL FOREIGN KEY REFERENCES CHUYENXE(MaChuyen),
    MaViTriGhe VARCHAR(10) NOT NULL,
    GiaVeThucTe DECIMAL(18, 2) NOT NULL CONSTRAINT CK_ChiTietVe_Gia CHECK (GiaVeThucTe >= 0),
    DiemDon NVARCHAR(150) NULL,
    DiemTra NVARCHAR(150) NULL,
    TrangThaiVe NVARCHAR(20) CONSTRAINT DF_ChiTietVe_TrangThai DEFAULT N'Hợp lệ'
        CONSTRAINT CK_ChiTietVe_TrangThai CHECK (TrangThaiVe IN (N'Hợp lệ', N'Đã hủy'))
);
GO
CREATE TABLE PHIEUHOANVE (
    MaPhieuHoan VARCHAR(15) CONSTRAINT PK_PhieuHoanVe PRIMARY KEY NONCLUSTERED,
    MaVeCanHuy VARCHAR(15) NOT NULL UNIQUE FOREIGN KEY REFERENCES CHITIETVE(MaVe),
    ThoiGianYeuCau DATETIME CONSTRAINT DF_PhieuHoan_ThoiGian DEFAULT GETDATE(),
    LyDo NVARCHAR(200) NULL,
    PhiPhatHuyVe DECIMAL(18, 2) CONSTRAINT DF_PhieuHoan_PhiPhat DEFAULT 0 CHECK (PhiPhatHuyVe >= 0),
    SoTienHoanLai DECIMAL(18, 2) CONSTRAINT CK_PhieuHoan_TienHoan CHECK (SoTienHoanLai >= 0)
);
GO
CREATE TABLE LENHXUATBEN (
    SoLenh VARCHAR(15) PRIMARY KEY,
    MaChuyen VARCHAR(15) NOT NULL UNIQUE FOREIGN KEY REFERENCES CHUYENXE(MaChuyen),
    BienSoXe VARCHAR(15) NOT NULL FOREIGN KEY REFERENCES XEKHACH(BienSoXe),
    HoTenTaiXe NVARCHAR(100) NOT NULL,
    TongSoKhachThucTe INT CONSTRAINT CK_LenhXB_SoKhach CHECK (TongSoKhachThucTe >= 0),
    XacNhanDieuDo NVARCHAR(50) CONSTRAINT DF_LenhXB_XacNhan DEFAULT N'Đã xác nhận xuất bến'
);
GO

-- Kiểm thử ràng buộc CHECK: dòng có CuLy = -50 phải bị từ chối.
-- (Đặt trong TRY...CATCH để script vẫn chạy tiếp chứ không bị dừng.)
BEGIN TRY
    INSERT INTO TUYENXE (MaTuyen, TenTuyen, BenDi, BenDen, CuLy, ThoiGianChayChuan, GiaVeNiemYet)
    VALUES ('T99999', N'Tuyến lỗi', N'Bến A', N'Bến B', -50, 2.5, 150000);
    PRINT N'-> CẢNH BÁO: dữ liệu sai (CuLy = -50) vẫn được chèn, cần kiểm tra lại ràng buộc.';
END TRY
BEGIN CATCH
    PRINT N'-> OK: ràng buộc CK_TuyenXe_CuLy đã chặn dữ liệu sai.';
END CATCH
GO

-- =============================================================================
-- PHẦN 3: CHÈN DỮ LIỆU MẪU (MỖI BẢNG TỐI ĐA 10 DÒNG)
-- =============================================================================

-- 3.1. TUYENXE (10 dòng)
INSERT INTO TUYENXE (MaTuyen, TenTuyen, BenDi, BenDen, CuLy, ThoiGianChayChuan, GiaVeNiemYet) VALUES
('T00001', N'TP.HCM - Vũng Tàu',        N'Bến xe Miền Đông Mới',              N'Bến xe Vũng Tàu',                  120,  2.5, 180000),
('T00002', N'TP.HCM - Đà Lạt',          N'Bến xe Miền Đông Mới',              N'Bến xe Liên tỉnh Đà Lạt',          310,  7.0, 320000),
('T00003', N'TP.HCM - Nha Trang',       N'Bến xe Miền Đông Mới',              N'Bến xe Phía Nam Nha Trang',        430,  9.5, 400000),
('T00004', N'TP.HCM - Cần Thơ',         N'Bến xe Miền Tây',                   N'Bến xe Trung tâm Cần Thơ',         170,  3.5, 220000),
('T00005', N'Hà Nội - Hải Phòng',       N'Bến xe Mỹ Đình',                    N'Bến xe Niệm Nghĩa',                120,  2.5, 150000),
('T00006', N'Hà Nội - Huế',             N'Bến xe Mỹ Đình',                    N'Bến xe Phía Nam Huế',              660, 13.0, 550000),
('T00007', N'Đà Nẵng - Quy Nhơn',       N'Bến xe Trung tâm Đà Nẵng',          N'Bến xe Quy Nhơn',                  310,  7.0, 280000),
('T00008', N'Nha Trang - Buôn Ma Thuột', N'Bến xe Phía Nam Nha Trang',        N'Bến xe Phía Nam Buôn Ma Thuột',    190,  4.5, 250000),
('T00009', N'Cần Thơ - Cà Mau',         N'Bến xe Trung tâm Cần Thơ',          N'Bến xe Cà Mau',                    180,  3.5, 200000),
('T00010', N'Đà Lạt - Vũng Tàu',        N'Bến xe Liên tỉnh Đà Lạt',           N'Bến xe Vũng Tàu',                  280,  6.5, 300000);
GO

-- 3.2. XEKHACH (10 dòng)
INSERT INTO XEKHACH (BienSoXe, MaLoaiXe, TenLoaiXe, TongSoGhe, HanDangKiem) VALUES
('51B-12345', 'LX01', N'Giường nằm 34 chỗ',     34, '2027-05-20'),
('29B-23456', 'LX02', N'Limousine 22 phòng',    22, '2027-01-15'),
('43B-34567', 'LX03', N'Ghế ngồi 45 chỗ',       45, '2026-12-30'),
('65B-45678', 'LX01', N'Giường nằm 34 chỗ',     34, '2027-08-10'),
('49B-56789', 'LX02', N'Limousine 22 phòng',    22, '2027-03-25'),
('51B-67890', 'LX03', N'Ghế ngồi 45 chỗ',       45, '2027-06-12'),
('29B-78901', 'LX01', N'Giường nằm 34 chỗ',     34, '2027-02-28'),
('43B-89012', 'LX02', N'Limousine 22 phòng',    22, '2027-09-05'),
('65B-90123', 'LX03', N'Ghế ngồi 45 chỗ',       45, '2027-04-18'),
('49B-01234', 'LX01', N'Giường nằm 34 chỗ',     34, '2027-07-22');
GO

-- 3.3. NHANVIEN (10 dòng)
-- NV00001 - NV00005: Tài xế (được phân công trong CHUYENXE)
-- NV00006 - NV00007: Bán vé (lập HOADON)  |  NV00008: Điều độ  |  NV00009 - NV00010: Phụ xe
INSERT INTO NHANVIEN (MaNV, HoTen, SoDienThoai, CCCD, VaiTro, HangBangLai, NgayHetHanBang) VALUES
('NV00001', N'Nguyễn Văn Hùng',     '0901000001', EncryptByPassPhrase(N'TechBus_SecretKey_2026!', '079012345001'), N'Tài xế',  'D', '2029-01-01'),
('NV00002', N'Trần Hữu Dũng',       '0901000002', EncryptByPassPhrase(N'TechBus_SecretKey_2026!', '079012345002'), N'Tài xế',  'E', '2028-06-15'),
('NV00003', N'Lê Minh Tuấn',        '0901000003', EncryptByPassPhrase(N'TechBus_SecretKey_2026!', '079012345003'), N'Tài xế',  'D', '2029-03-20'),
('NV00004', N'Phạm Đức Nam',        '0901000004', EncryptByPassPhrase(N'TechBus_SecretKey_2026!', '079012345004'), N'Tài xế',  'E', '2027-11-30'),
('NV00005', N'Hoàng Thị Hải',       '0901000005', EncryptByPassPhrase(N'TechBus_SecretKey_2026!', '079012345005'), N'Tài xế',  'D', '2028-09-10'),
('NV00006', N'Huỳnh Ngọc Linh',     '0901000006', NULL, N'Bán vé',  NULL, NULL),
('NV00007', N'Phan Văn Trang',      '0901000007', NULL, N'Bán vé',  NULL, NULL),
('NV00008', N'Vũ Hữu Kiên',         '0901000008', NULL, N'Điều độ', NULL, NULL),
('NV00009', N'Nguyễn Thanh Bình',   '0901000009', NULL, N'Phụ xe',  NULL, NULL),
('NV00010', N'Trần Hoàng An',       '0901000010', NULL, N'Phụ xe',  NULL, NULL);
GO

-- 3.3b. TAIKHOAN (3 dòng) - mật khẩu demo là "123456" cho cả 3 tài khoản.
-- Lưu ý: HASHBYTES('SHA2_256', N'...') băm theo UTF-16LE, khớp với Encoding.Unicode trong C#.
INSERT INTO TAIKHOAN (TenDangNhap, MatKhauHash, MaNV, VaiTro, TrangThai) VALUES
('admin', CONVERT(CHAR(64), HASHBYTES('SHA2_256', N'123456'), 2), NULL,      N'Quản trị', N'Hoạt động'),
('banve', CONVERT(CHAR(64), HASHBYTES('SHA2_256', N'123456'), 2), 'NV00006', N'Bán vé',   N'Hoạt động'),
('dieudo', CONVERT(CHAR(64), HASHBYTES('SHA2_256', N'123456'), 2), 'NV00008', N'Điều độ', N'Hoạt động');
GO

-- 3.4. HANHKHACH (10 dòng)
INSERT INTO HANHKHACH (MaHK, HoTen, SoDienThoai, Email, PhanHangKhachHang) VALUES
('HK00001', N'Nguyễn Thanh Bình',  '0391000001', 'hanhkhach1@gmail.com',  N'Thường'),
('HK00002', N'Trần Hoàng An',      '0391000002', 'hanhkhach2@gmail.com',  N'Thường'),
('HK00003', N'Lê Gia Khánh',       '0391000003', 'hanhkhach3@gmail.com',  N'Thường'),
('HK00004', N'Phạm Bảo Vy',        '0391000004', 'hanhkhach4@gmail.com',  N'VIP'),
('HK00005', N'Đặng Phương Thảo',   '0391000005', 'hanhkhach5@gmail.com',  N'Thường'),
('HK00006', N'Bùi Thu Phúc',       '0391000006', 'hanhkhach6@gmail.com',  N'Thường'),
('HK00007', N'Đỗ Ngọc Tâm',        '0391000007', 'hanhkhach7@gmail.com',  N'VIP'),
('HK00008', N'Hồ Minh Phát',       '0391000008', 'hanhkhach8@gmail.com',  N'Thường'),
('HK00009', N'Vũ Hoàng Nam',       '0391000009', 'hanhkhach9@gmail.com',  N'Thường'),
('HK00010', N'Nguyễn Thị Linh',    '0391000010', 'hanhkhach10@gmail.com', N'Thường');
GO

-- 3.5. CHUYENXE (10 dòng) - trạng thái trải đều 4 giá trị của CHECK
INSERT INTO CHUYENXE (MaChuyen, MaTuyen, BienSoXe, MaTaiXe, ThoiGianKhoiHanh, ThoiGianDenDuKien, GiaVeApDung, TrangThaiChuyen) VALUES
('CX000001', 'T00001', '51B-12345', 'NV00001', '2026-12-15T06:00:00', '2026-12-15T08:30:00', 180000, N'Hoàn thành'),
('CX000002', 'T00002', '29B-23456', 'NV00002', '2026-12-15T07:00:00', '2026-12-15T14:00:00', 320000, N'Hoàn thành'),
('CX000003', 'T00003', '43B-34567', 'NV00003', '2026-12-15T20:00:00', '2026-12-16T05:30:00', 400000, N'Đã xuất bến'),
('CX000004', 'T00004', '65B-45678', 'NV00004', '2026-12-16T05:30:00', '2026-12-16T09:00:00', 220000, N'Đang mở bán'),
('CX000005', 'T00005', '49B-56789', 'NV00005', '2026-12-16T06:30:00', '2026-12-16T09:00:00', 150000, N'Đang mở bán'),
('CX000006', 'T00006', '51B-67890', 'NV00001', '2026-12-16T18:00:00', '2026-12-17T07:00:00', 550000, N'Đang mở bán'),
('CX000007', 'T00007', '29B-78901', 'NV00002', '2026-12-17T07:30:00', '2026-12-17T14:30:00', 280000, N'Đang mở bán'),
('CX000008', 'T00008', '43B-89012', 'NV00003', '2026-12-17T08:00:00', '2026-12-17T12:30:00', 250000, N'Hủy chuyến'),
('CX000009', 'T00009', '65B-90123', 'NV00004', '2026-12-18T09:00:00', '2026-12-18T12:30:00', 200000, N'Đang mở bán'),
('CX000010', 'T00010', '49B-01234', 'NV00005', '2026-12-18T13:00:00', '2026-12-18T19:30:00', 300000, N'Đang mở bán');
GO

-- 3.6. HOADON (10 dòng) - mỗi hóa đơn ứng với 1 vé ở CHITIETVE
INSERT INTO HOADON (MaDatVe, MaHK, MaNVLap, NgayDat, TongTien, HinhThucThanhToan, TrangThaiThanhToan) VALUES
('HD000001', 'HK00001', 'NV00006', '2026-12-10T08:00:00', 180000, N'Tiền mặt',     N'Đã thanh toán'),
('HD000002', 'HK00002', 'NV00006', '2026-12-10T08:15:00', 320000, N'Chuyển khoản', N'Đã thanh toán'),
('HD000003', 'HK00003', 'NV00007', '2026-12-10T08:30:00', 400000, N'Ví điện tử',   N'Đã thanh toán'),
('HD000004', 'HK00004', 'NV00007', '2026-12-10T09:00:00', 220000, N'Tiền mặt',     N'Đã thanh toán'),
('HD000005', 'HK00005', 'NV00006', '2026-12-10T09:20:00', 150000, N'Chuyển khoản', N'Chờ thanh toán'),
('HD000006', 'HK00006', 'NV00007', '2026-12-10T09:45:00', 550000, N'Tiền mặt',     N'Đã thanh toán'),
('HD000007', 'HK00007', 'NV00006', '2026-12-10T10:10:00', 280000, N'Ví điện tử',   N'Đã thanh toán'),
('HD000008', 'HK00008', 'NV00007', '2026-12-10T10:30:00', 250000, N'Tiền mặt',     N'Đã hủy'),
('HD000009', 'HK00009', 'NV00006', '2026-12-10T10:50:00', 200000, N'Chuyển khoản', N'Đã hủy'),
('HD000010', 'HK00010', 'NV00007', '2026-12-10T11:15:00', 300000, N'Ví điện tử',   N'Đã hủy');
GO

-- 3.7. CHITIETVE (10 dòng) - 7 vé hợp lệ, 3 vé đã hủy (dùng cho PHIEUHOANVE)
INSERT INTO CHITIETVE (MaVe, MaDatVe, MaChuyen, MaViTriGhe, GiaVeThucTe, DiemDon, DiemTra, TrangThaiVe) VALUES
('VE000001', 'HD000001', 'CX000001', 'A01', 180000, N'Bến xe Miền Đông Mới',   N'Bến xe Vũng Tàu',               N'Hợp lệ'),
('VE000002', 'HD000002', 'CX000002', 'A05', 320000, N'Bến xe Miền Đông Mới',   N'Bến xe Liên tỉnh Đà Lạt',       N'Hợp lệ'),
('VE000003', 'HD000003', 'CX000003', 'B03', 400000, N'Bến xe Miền Đông Mới',   N'Bến xe Phía Nam Nha Trang',     N'Hợp lệ'),
('VE000004', 'HD000004', 'CX000004', 'A02', 220000, N'Ngã tư Bình Phước',      N'Bến xe Trung tâm Cần Thơ',      N'Hợp lệ'),
('VE000005', 'HD000005', 'CX000005', 'A01', 150000, N'Bến xe Mỹ Đình',         N'Bến xe Niệm Nghĩa',             N'Hợp lệ'),
('VE000006', 'HD000006', 'CX000006', 'B01', 550000, N'Bến xe Mỹ Đình',         N'Bến xe Phía Nam Huế',           N'Hợp lệ'),
('VE000007', 'HD000007', 'CX000007', 'A04', 280000, N'Ngã tư Thủ Đức',         N'Bến xe Quy Nhơn',               N'Hợp lệ'),
('VE000008', 'HD000008', 'CX000008', 'B02', 250000, N'Bến xe Phía Nam Nha Trang', N'Bến xe Phía Nam Buôn Ma Thuột', N'Đã hủy'),
('VE000009', 'HD000009', 'CX000009', 'A03', 200000, N'Bến xe Trung tâm Cần Thơ',  N'Bến xe Cà Mau',               N'Đã hủy'),
('VE000010', 'HD000010', 'CX000010', 'B04', 300000, N'Bến xe Liên tỉnh Đà Lạt',   N'Bến xe Vũng Tàu',             N'Đã hủy');
GO

-- 3.8. PHIEUHOANVE (3 dòng) - chỉ hoàn cho các vé đã hủy
INSERT INTO PHIEUHOANVE (MaPhieuHoan, MaVeCanHuy, ThoiGianYeuCau, LyDo, PhiPhatHuyVe, SoTienHoanLai) VALUES
('PH000001', 'VE000008', '2026-12-11T08:00:00', N'Thay đổi lịch công tác đột xuất', 50000, 200000),
('PH000002', 'VE000009', '2026-12-11T09:30:00', N'Bận việc gia đình',               40000, 160000),
('PH000003', 'VE000010', '2026-12-11T10:15:00', N'Sức khỏe không đảm bảo',          60000, 240000);
GO

-- 3.9. LENHXUATBEN (3 dòng) - chỉ lập cho chuyến đã xuất bến / hoàn thành
INSERT INTO LENHXUATBEN (SoLenh, MaChuyen, BienSoXe, HoTenTaiXe, TongSoKhachThucTe, XacNhanDieuDo) VALUES
('LXB000001', 'CX000001', '51B-12345', N'Nguyễn Văn Hùng', 28, N'Đã xác nhận xuất bến'),
('LXB000002', 'CX000002', '29B-23456', N'Trần Hữu Dũng',   19, N'Đã xác nhận xuất bến'),
('LXB000003', 'CX000003', '43B-34567', N'Lê Minh Tuấn',    41, N'Đã xác nhận xuất bến');
GO

-- =============================================================================
-- PHẦN 4: KIỂM TRA KẾT QUẢ
-- =============================================================================
SELECT * FROM TUYENXE;
SELECT * FROM XEKHACH;
SELECT * FROM NHANVIEN;
SELECT * FROM HANHKHACH;
SELECT * FROM TAIKHOAN;
SELECT * FROM CHUYENXE;
SELECT * FROM HOADON;
SELECT * FROM CHITIETVE;
SELECT * FROM PHIEUHOANVE;
SELECT * FROM LENHXUATBEN;
GO

-- Thống kê nhanh số dòng từng bảng
SELECT N'TUYENXE' AS Bang, COUNT(*) AS SoDong FROM TUYENXE
UNION ALL SELECT N'XEKHACH',      COUNT(*) FROM XEKHACH
UNION ALL SELECT N'NHANVIEN',     COUNT(*) FROM NHANVIEN
UNION ALL SELECT N'HANHKHACH',    COUNT(*) FROM HANHKHACH
UNION ALL SELECT N'TAIKHOAN',      COUNT(*) FROM TAIKHOAN
UNION ALL SELECT N'CHUYENXE',     COUNT(*) FROM CHUYENXE
UNION ALL SELECT N'HOADON',       COUNT(*) FROM HOADON
UNION ALL SELECT N'CHITIETVE',    COUNT(*) FROM CHITIETVE
UNION ALL SELECT N'PHIEUHOANVE',  COUNT(*) FROM PHIEUHOANVE
UNION ALL SELECT N'LENHXUATBEN',  COUNT(*) FROM LENHXUATBEN;
GO
