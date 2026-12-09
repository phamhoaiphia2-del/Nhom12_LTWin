----------------------------------------------------------------------------------
-- HUTECH - KHOA CÔNG NGHỆ THÔNG TIN
-- ÐỒ ÁN MÔN HỌC: LẬP TRÌNH WINDOWS
-- TÊN ÐỀ TÀI: Phân tích và Quản trị CSDL Quản lý lịch trình Xe Khách Liên tỉnh và Đặt Vé Bến xe
-- NHÓM THỰC HIỆN: Nhóm 12 (Lớp: 24DATA1)
----------------------------------------------------------------------------------

--
=============================================================
==================
-- PHẦN 1: TẠO CSDL VÀ SỬ DỤNG DATABASE
--
=============================================================
==================
USE master
GO
IF EXISTS (SELECT name FROM sys.databases WHERE name =
N'QL_BenXeKhach')
DROP DATABASE QL_BenXeKhach
GO
CREATE DATABASE QLBenXeKhach
GO
USE QLBenXeKhach
GO

--
=============================================================
==================
-- PHẦN 2: TẠO BẢNG VÀ CÁC RÀNG BUỘC TOÀN VẸN (PK, FK, CHECK, DEFAULT, UNIQUE)
--
=============================================================
==================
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
    VaiTro NVARCHAR(30) CONSTRAINT CK_NhanVien_VaiTro CHECK (VaiTro IN (N'Tài xế', N'Phụ xe', N'Bán vé', N'Ðiều độ')),
    HangBangLai VARCHAR(5) NULL,
    NgayHetHanBang DATE NULL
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
    TrangThaiChuyen NVARCHAR(30) CONSTRAINT DF_ChuyenXe_TrangThai DEFAULT N'Ðang mở bán'
        CONSTRAINT CK_ChuyenXe_TrangThai CHECK (TrangThaiChuyen IN (N'Ðang mở bán', N'Đã xuất bến', N'Hoàn thành', N'Hủy chuyến')),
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
    TrangThaiThanhToan NVARCHAR(30) CONSTRAINT DF_HoaDon_TrangThaiTT DEFAULT N'Ðã thanh toán'
        CONSTRAINT CK_HoaDon_TrangThaiTT CHECK (TrangThaiThanhToan IN (N'Chờ thanh toán', N'Ðã thanh toán', N'Ðã hủy'))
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
EXEC sp_helpconstraint 'dbo.CHUYENXE';
INSERT INTO TUYENXE VALUES ('T99999', N'Tuyến lỗi', N'Bến A', N'Bến B', -50, 2.5, 150000);
--
=============================================================
==================
-- PHẦN 3: CHÈN DỮ LIỆU MẪU THỬ NGHIỆM (INSERT SAMPLE DATA)
-- (Yêu cầu mỗi bảng tối thiểu 5 - 10 dòng dữ liệu hợp lệ)
--
=============================================================
==================
IF OBJECT_ID('tempdb..#Numbers') IS NOT NULL DROP TABLE #Numbers;
WITH E1(N) AS (SELECT 1 FROM (VALUES (1),(1),(1),(1),(1),(1),(1),(1),(1),(1)) DT(N)),
     E2(N) AS (SELECT 1 FROM E1 a CROSS JOIN E1 b),
     E4(N) AS (SELECT 1 FROM E2 a CROSS JOIN E2 b), 
     Tally(N) AS (SELECT ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) FROM E4 a CROSS JOIN E1 b)
SELECT N INTO #Numbers FROM Tally WHERE N <= 100000;
CREATE CLUSTERED INDEX CIX_Numbers ON #Numbers(N);
GO

INSERT INTO TUYENXE (MaTuyen, TenTuyen, BenDi, BenDen, CuLy, ThoiGianChayChuan, GiaVeNiemYet)
SELECT 
    'T' + RIGHT('00000' + CAST(N AS VARCHAR(5)), 5) AS MaTuyen,
    CONCAT(
        CHOOSE((N % 6) + 1, N'TP.HCM', N'Hà Nội', N'Ðà Nẵng', N'Cần Thơ', N'Nha Trang', N'Ðà Lạt'),
        N' - ',
        CHOOSE(((N + 2) % 6) + 1, N'Vũng Tàu', N'Hải Phòng', N'Huế', N'Cà Mau', N'Quy Nhơn', N'Buôn Ma Thuột'),
        N' (Tuyến số ', N, N')'
    ) AS TenTuyen,
    CHOOSE((N % 6) + 1, N'Bến xe Miền Ðông Mới', N'Bến xe Mỹ Ðình', N'Bến xe Trung tâm Ðà Nẵng', N'Bến xe Trung tâm Cần Thơ', N'Bến xe Phía Nam Nha Trang', N'Bến xe Liên tỉnh Ðà Lạt') AS BenDi,
    CHOOSE(((N + 2) % 6) + 1, N'Bến xe Vũng Tàu', N'Bến xe Niệm Nghĩa', N'Bến xe Phía Nam Huế', N'Bến xe Cà Mau', N'Bến xe Quy Nhơn', N'Bến xe Phía Nam BMT') AS BenDen,
    50 + (N % 950) AS CuLy,
    ROUND(1.5 + ((N % 950) / 50.0), 1) AS ThoiGianChayChuan,
    120000 + ((N % 40) * 15000) AS GiaVeNiemYet
FROM #Numbers
WHERE N <= 20000;
GO

INSERT INTO XEKHACH (BienSoXe, MaLoaiXe, TenLoaiXe, TongSoGhe, HanDangKiem)
SELECT 
    CONCAT(CHOOSE((N % 5) + 1, '51B-', '29B-', '43B-', '65B-', '49B-'), RIGHT('00000' + CAST(N AS VARCHAR(5)), 5)) AS BienSoXe,
    CHOOSE((N % 3) + 1, 'LX01', 'LX02', 'LX03') AS MaLoaiXe,
    CHOOSE((N % 3) + 1, N'Giường nằm 34 chỗ', N'Limousine 22 phòng', N'Ghế ngồi 45 chỗ') AS TenLoaiXe,
    CHOOSE((N % 3) + 1, 34, 22, 45) AS TongSoGhe,
    DATEADD(DAY, (N % 700) + 30, '2026-10-01') AS HanDangKiem
FROM #Numbers
WHERE N <= 30000;
GO

INSERT INTO NHANVIEN (MaNV, HoTen, SoDienThoai, CCCD, VaiTro, HangBangLai, NgayHetHanBang)
SELECT 
    'NV' + RIGHT('00000' + CAST(N AS VARCHAR(5)), 5) AS MaNV,
    CONCAT(
        CHOOSE((N % 8) + 1, N'Nguyễn ', N'Trần ', N'Lê ', N'Phạm ', N'Hoàng ', N'Huỳnh ', N'Phan ', N'Vũ '),
        CHOOSE(((N / 8) % 6) + 1, N'Văn ', N'Hữu ', N'Minh ', N'Ðức ', N'Thị ', N'Ngọc '),
        CHOOSE(((N / 48) % 8) + 1, N'Hùng', N'Dũng', N'Tuấn', N'Nam', N'Hải', N'Linh', N'Trang', N'Kiên'),
        ' ', N
    ) AS HoTen,
    '09' + RIGHT('00000000' + CAST(N AS VARCHAR(8)), 8) AS SoDienThoai,
    EncryptByPassPhrase(N'TechBus_SecretKey_2026!', '0790' + RIGHT('00000000' + CAST(N AS VARCHAR(8)), 8)) AS CCCD,
    CASE 
        WHEN N <= 15000 THEN N'Tài xế'
        WHEN N <= 25000 THEN N'Bán vé'
        WHEN N <= 28000 THEN N'Phụ xe'
        ELSE N'Ðiều độ'
    END AS VaiTro,
    CASE WHEN N <= 15000 THEN CHOOSE((N % 2) + 1, 'D', 'E') ELSE NULL END AS HangBangLai,
    CASE WHEN N <= 15000 THEN DATEADD(DAY, (N % 1000) + 100, '2026-10-01') ELSE NULL END AS NgayHetHanBang
FROM #Numbers
WHERE N <= 30000;
GO

INSERT INTO HANHKHACH (MaHK, HoTen, SoDienThoai, Email, PhanHangKhachHang)
SELECT 
    'HK' + RIGHT('00000' + CAST(N AS VARCHAR(5)), 5) AS MaHK,
    CONCAT(
        CHOOSE((N % 8) + 1, N'Nguyễn ', N'Trần ', N'Lê ', N'Phạm ', N'Ðặng ', N'Bùi ', N'Ðỗ ', N'Hồ '),
        CHOOSE(((N / 8) % 6) + 1, N'Thanh ', N'Hoàng ', N'Gia ', N'Bảo ', N'Phương ', N'Thu '),
        CHOOSE(((N / 48) % 8) + 1, N'Bình', N'An', N'Khánh', N'Vy', N'Thảo', N'Phúc', N'Tâm', N'Phát'),
        ' ', N
    ) AS HoTen,
    '03' + RIGHT('00000000' + CAST(N AS VARCHAR(8)), 8) AS SoDienThoai,
    CONCAT('hanhkhach', N, '@gmail.com') AS Email,
    CASE WHEN N % 10 = 0 THEN N'VIP' ELSE N'Thường' END AS PhanHangKhachHang
FROM #Numbers
WHERE N <= 50000;
GO

INSERT INTO CHUYENXE (MaChuyen, MaTuyen, BienSoXe, MaTaiXe, ThoiGianKhoiHanh, ThoiGianDenDuKien, GiaVeApDung, TrangThaiChuyen)
SELECT 
    'CX' + RIGHT('000000' + CAST(N AS VARCHAR(6)), 6) AS MaChuyen,
    'T' + RIGHT('00000' + CAST(((N - 1) % 20000) + 1 AS VARCHAR(5)), 5) AS MaTuyen,
    CONCAT(CHOOSE(((N - 1) % 30000 + 1) % 5 + 1, '51B-', '29B-', '43B-', '65B-', '49B-'), RIGHT('00000' + CAST(((N - 1) % 30000) + 1 AS VARCHAR(5)), 5)) AS BienSoXe,
    'NV' + RIGHT('00000' + CAST(((N - 1) % 15000) + 1 AS VARCHAR(5)), 5) AS MaTaiXe,
    DATEADD(HOUR, N % 5000, '2026-01-01 06:00:00') AS ThoiGianKhoiHanh,
    DATEADD(HOUR, (N % 5000) + 4 + (N % 12), '2026-01-01 06:00:00') AS ThoiGianDenDuKien,
    150000 + ((N % 30) * 10000) AS GiaVeApDung,
    CASE 
        WHEN N <= 30000 THEN N'Hoàn thành'
        WHEN N <= 38000 THEN N'Đang mở bán'
        ELSE N'Đã xuất bến'
    END AS TrangThaiChuyen
FROM #Numbers
WHERE N <= 40000;
GO

INSERT INTO HOADON (MaDatVe, MaHK, MaNVLap, NgayDat, TongTien, HinhThucThanhToan, TrangThaiThanhToan)
SELECT 
    'HD' + RIGHT('000000' + CAST(N AS VARCHAR(6)), 6) AS MaDatVe,
    'HK' + RIGHT('00000' + CAST(((N - 1) % 50000) + 1 AS VARCHAR(5)), 5) AS MaHK,
    'NV' + RIGHT('00000' + CAST(15000 + ((N - 1) % 10000) + 1 AS VARCHAR(5)), 5) AS MaNVLap,
    DATEADD(MINUTE, N * 5, '2026-01-01 07:00:00') AS NgayDat,
    200000 + ((N % 20) * 10000) AS TongTien,
    CHOOSE((N % 3) + 1, N'Tiền mặt', N'Chuyển khoản', N'Ví điện tử') AS HinhThucThanhToan,
    CASE WHEN N % 20 = 0 THEN N'Chờ thanh toán' ELSE N'Ðã thanh toán' END AS TrangThaiThanhToan
FROM #Numbers
WHERE N <= 50000;
GO

INSERT INTO CHITIETVE (MaVe, MaDatVe, MaChuyen, MaViTriGhe, GiaVeThucTe, DiemDon, DiemTra, TrangThaiVe)
SELECT 
    'VE' + RIGHT('000000' + CAST(N AS VARCHAR(6)), 6) AS MaVe,
    'HD' + RIGHT('000000' + CAST(((N - 1) % 50000) + 1 AS VARCHAR(6)), 6) AS MaDatVe,
    'CX' + RIGHT('000000' + CAST(((N - 1) % 40000) + 1 AS VARCHAR(6)), 6) AS MaChuyen,
    CASE WHEN N <= 40000 THEN 'A01' ELSE 'B02' END AS MaViTriGhe,
    200000 + ((N % 20) * 10000) AS GiaVeThucTe,
    CHOOSE((N % 4) + 1, N'Bến xe xuất phát', N'Ngã tư Bình Phước', N'Ngã tư Thủ Đức', N'Trạm dừng chân Quốc lộ 1A') AS DiemDon,
    CHOOSE((N % 4) + 1, N'Bến xe trung tâm (Bến đến)', N'Ngã ba Trung Lương', N'Vòng xoay trung tâm thành phố', N'Trạm thu phí đầu tuyến') AS DiemTra,
    CASE WHEN N <= 40000 THEN N'Hợp lệ' ELSE N'Đã hủy' END AS TrangThaiVe
FROM #Numbers
WHERE N <= 60000;
GO

INSERT INTO PHIEUHOANVE (MaPhieuHoan, MaVeCanHuy, ThoiGianYeuCau, LyDo, PhiPhatHuyVe, SoTienHoanLai)
SELECT 
    'PH' + RIGHT('000000' + CAST(N AS VARCHAR(6)), 6) AS MaPhieuHoan,
    'VE' + RIGHT('000000' + CAST(40000 + N AS VARCHAR(6)), 6) AS MaVeCanHuy,
    DATEADD(MINUTE, N * 10, '2026-02-01 08:00:00') AS ThoiGianYeuCau,
    CHOOSE((N % 4) + 1, N'Thay đổi lịch công tác đột xuất', N'Bận việc gia đình', N'Đặt nhầm ngày khởi hành', N'Sức khỏe không đảm bảo') AS LyDo,
    40000 AS PhiPhatHuyVe,
    160000 + (((40000 + N) % 20) * 10000) AS SoTienHoanLai
FROM #Numbers
WHERE N <= 20000;
GO

INSERT INTO LENHXUATBEN (SoLenh, MaChuyen, BienSoXe, HoTenTaiXe, TongSoKhachThucTe, XacNhanDieuDo)
SELECT 
    'LXB' + RIGHT('000000' + CAST(N AS VARCHAR(6)), 6) AS SoLenh,
    cx.MaChuyen,
    cx.BienSoXe,
    nv.HoTen AS HoTenTaiXe,
    15 + (N % 18) AS TongSoKhachThucTe,
    N'Ðã xác nhận xuất bến' AS XacNhanDieuDo
FROM #Numbers num
INNER JOIN CHUYENXE cx ON cx.MaChuyen = 'CX' + RIGHT('000000' + CAST(num.N AS VARCHAR(6)), 6)
INNER JOIN NHANVIEN nv ON cx.MaTaiXe = nv.MaNV
WHERE num.N <= 30000;
GO

DROP TABLE #Numbers;
SELECT *FROM TUYENXE
SELECT *FROM XEKHACH
SELECT *FROM NHANVIEN
SELECT *FROM HANHKHACH
SELECT *FROM CHUYENXE
SELECT *FROM HOADON
SELECT *FROM CHITIETVE
SELECT *FROM PHIEUHOANVE
SELECT *FROM LENHXUATBEN

