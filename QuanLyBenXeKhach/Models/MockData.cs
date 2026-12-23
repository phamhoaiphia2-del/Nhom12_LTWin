using System;
using System.Collections.Generic;
using System.Linq;

namespace QuanLyBenXeKhach.Models
{
    /// <summary>
    /// Dữ liệu mẫu dùng tạm thời (chưa kết nối SQL Server).
    /// Khi nối CSDL QLBenXeKhach, chỉ cần thay các phương thức ở đây
    /// bằng câu lệnh SELECT tương ứng trên các bảng TUYENXE, CHUYENXE, CHITIETVE...
    /// </summary>
    public static class MockData
    {
        public static readonly List<string> DsTuyen = new List<string>
        {
            "Tất cả tuyến",
            "TP.HCM - Vũng Tàu",
            "TP.HCM - Đà Lạt",
            "TP.HCM - Nha Trang",
            "TP.HCM - Cần Thơ",
            "Hà Nội - Hải Phòng",
            "Hà Nội - Huế",
            "Đà Nẵng - Quy Nhơn",
            "Cần Thơ - Cà Mau"
        };

        public static readonly List<string> DsTrangThai = new List<string>
        {
            "Tất cả trạng thái",
            "Đang mở bán",
            "Đã xuất bến",
            "Hoàn thành",
            "Hủy chuyến"
        };

        public static readonly List<string> DsHinhThucThanhToan = new List<string>
        {
            "Tiền mặt",
            "Chuyển khoản",
            "Ví điện tử"
        };

        public static List<ChuyenXe> GetDanhSachChuyen()
        {
            var ds = new List<ChuyenXe>
            {
                new ChuyenXe { MaChuyen = "CX000001", MaTuyen = "T00001", TenTuyen = "TP.HCM - Vũng Tàu", BienSoXe = "51B-12345", TenTaiXe = "Nguyễn Văn Hùng", KhoiHanh = DateTime.Today.AddHours(6), DenDuKien = DateTime.Today.AddHours(8).AddMinutes(30), GiaVe = 180000, SoGhe = 34, GheDaBan = 28, TrangThai = "Hoàn thành" },
                new ChuyenXe { MaChuyen = "CX000002", MaTuyen = "T00002", TenTuyen = "TP.HCM - Đà Lạt", BienSoXe = "29B-23456", TenTaiXe = "Trần Hữu Dũng", KhoiHanh = DateTime.Today.AddHours(7), DenDuKien = DateTime.Today.AddHours(14), GiaVe = 320000, SoGhe = 22, GheDaBan = 19, TrangThai = "Hoàn thành" },
                new ChuyenXe { MaChuyen = "CX000003", MaTuyen = "T00003", TenTuyen = "TP.HCM - Nha Trang", BienSoXe = "43B-34567", TenTaiXe = "Lê Minh Tuấn", KhoiHanh = DateTime.Today.AddHours(20), DenDuKien = DateTime.Today.AddDays(1).AddHours(5).AddMinutes(30), GiaVe = 400000, SoGhe = 45, GheDaBan = 41, TrangThai = "Đã xuất bến" },
                new ChuyenXe { MaChuyen = "CX000004", MaTuyen = "T00004", TenTuyen = "TP.HCM - Cần Thơ", BienSoXe = "65B-45678", TenTaiXe = "Phạm Đức Nam", KhoiHanh = DateTime.Today.AddDays(1).AddHours(5).AddMinutes(30), DenDuKien = DateTime.Today.AddDays(1).AddHours(9), GiaVe = 220000, SoGhe = 34, GheDaBan = 12, TrangThai = "Đang mở bán" },
                new ChuyenXe { MaChuyen = "CX000005", MaTuyen = "T00005", TenTuyen = "Hà Nội - Hải Phòng", BienSoXe = "49B-56789", TenTaiXe = "Hoàng Thị Hải", KhoiHanh = DateTime.Today.AddDays(1).AddHours(6).AddMinutes(30), DenDuKien = DateTime.Today.AddDays(1).AddHours(9), GiaVe = 150000, SoGhe = 22, GheDaBan = 8, TrangThai = "Đang mở bán" },
                new ChuyenXe { MaChuyen = "CX000006", MaTuyen = "T00006", TenTuyen = "Hà Nội - Huế", BienSoXe = "51B-67890", TenTaiXe = "Nguyễn Văn Hùng", KhoiHanh = DateTime.Today.AddDays(1).AddHours(18), DenDuKien = DateTime.Today.AddDays(2).AddHours(7), GiaVe = 550000, SoGhe = 45, GheDaBan = 30, TrangThai = "Đang mở bán" },
                new ChuyenXe { MaChuyen = "CX000007", MaTuyen = "T00007", TenTuyen = "Đà Nẵng - Quy Nhơn", BienSoXe = "29B-78901", TenTaiXe = "Trần Hữu Dũng", KhoiHanh = DateTime.Today.AddDays(2).AddHours(7).AddMinutes(30), DenDuKien = DateTime.Today.AddDays(2).AddHours(14).AddMinutes(30), GiaVe = 280000, SoGhe = 34, GheDaBan = 5, TrangThai = "Đang mở bán" },
                new ChuyenXe { MaChuyen = "CX000008", MaTuyen = "T00008", TenTuyen = "Nha Trang - Buôn Ma Thuột", BienSoXe = "43B-89012", TenTaiXe = "Lê Minh Tuấn", KhoiHanh = DateTime.Today.AddDays(2).AddHours(8), DenDuKien = DateTime.Today.AddDays(2).AddHours(12).AddMinutes(30), GiaVe = 250000, SoGhe = 22, GheDaBan = 0, TrangThai = "Hủy chuyến" },
                new ChuyenXe { MaChuyen = "CX000009", MaTuyen = "T00009", TenTuyen = "Cần Thơ - Cà Mau", BienSoXe = "65B-90123", TenTaiXe = "Phạm Đức Nam", KhoiHanh = DateTime.Today.AddDays(3).AddHours(9), DenDuKien = DateTime.Today.AddDays(3).AddHours(12).AddMinutes(30), GiaVe = 200000, SoGhe = 45, GheDaBan = 17, TrangThai = "Đang mở bán" },
                new ChuyenXe { MaChuyen = "CX000010", MaTuyen = "T00001", TenTuyen = "TP.HCM - Vũng Tàu", BienSoXe = "49B-01234", TenTaiXe = "Hoàng Thị Hải", KhoiHanh = DateTime.Today.AddDays(3).AddHours(13), DenDuKien = DateTime.Today.AddDays(3).AddHours(19).AddMinutes(30), GiaVe = 180000, SoGhe = 34, GheDaBan = 22, TrangThai = "Đang mở bán" }
            };
            return ds;
        }

        public static List<TuyenXe> GetDanhSachTuyen()
        {
            return new List<TuyenXe>
            {
                new TuyenXe { MaTuyen = "T00001", TenTuyen = "TP.HCM - Vũng Tàu", BenDi = "Bến xe Miền Đông Mới", BenDen = "Bến xe Vũng Tàu", CuLy = 120, ThoiGianChayChuan = 2.5, GiaVeNiemYet = 180000 },
                new TuyenXe { MaTuyen = "T00002", TenTuyen = "TP.HCM - Đà Lạt", BenDi = "Bến xe Miền Đông Mới", BenDen = "Bến xe Liên tỉnh Đà Lạt", CuLy = 310, ThoiGianChayChuan = 7.0, GiaVeNiemYet = 320000 },
                new TuyenXe { MaTuyen = "T00003", TenTuyen = "TP.HCM - Nha Trang", BenDi = "Bến xe Miền Đông Mới", BenDen = "Bến xe Phía Nam Nha Trang", CuLy = 430, ThoiGianChayChuan = 9.5, GiaVeNiemYet = 400000 },
                new TuyenXe { MaTuyen = "T00004", TenTuyen = "TP.HCM - Cần Thơ", BenDi = "Bến xe Miền Tây", BenDen = "Bến xe Trung tâm Cần Thơ", CuLy = 170, ThoiGianChayChuan = 3.5, GiaVeNiemYet = 220000 },
                new TuyenXe { MaTuyen = "T00005", TenTuyen = "Hà Nội - Hải Phòng", BenDi = "Bến xe Mỹ Đình", BenDen = "Bến xe Niệm Nghĩa", CuLy = 120, ThoiGianChayChuan = 2.5, GiaVeNiemYet = 150000 },
                new TuyenXe { MaTuyen = "T00006", TenTuyen = "Hà Nội - Huế", BenDi = "Bến xe Mỹ Đình", BenDen = "Bến xe Phía Nam Huế", CuLy = 660, ThoiGianChayChuan = 13.0, GiaVeNiemYet = 550000 },
                new TuyenXe { MaTuyen = "T00007", TenTuyen = "Đà Nẵng - Quy Nhơn", BenDi = "Bến xe Trung tâm Đà Nẵng", BenDen = "Bến xe Quy Nhơn", CuLy = 310, ThoiGianChayChuan = 7.0, GiaVeNiemYet = 280000 },
                new TuyenXe { MaTuyen = "T00008", TenTuyen = "Nha Trang - Buôn Ma Thuột", BenDi = "Bến xe Phía Nam Nha Trang", BenDen = "Bến xe Phía Nam Buôn Ma Thuột", CuLy = 190, ThoiGianChayChuan = 4.5, GiaVeNiemYet = 250000 },
                new TuyenXe { MaTuyen = "T00009", TenTuyen = "Cần Thơ - Cà Mau", BenDi = "Bến xe Trung tâm Cần Thơ", BenDen = "Bến xe Cà Mau", CuLy = 180, ThoiGianChayChuan = 3.5, GiaVeNiemYet = 200000 },
                new TuyenXe { MaTuyen = "T00010", TenTuyen = "Đà Lạt - Vũng Tàu", BenDi = "Bến xe Liên tỉnh Đà Lạt", BenDen = "Bến xe Vũng Tàu", CuLy = 280, ThoiGianChayChuan = 6.5, GiaVeNiemYet = 300000 }
            };
        }

        public static decimal[] GetThongKe()
        {
            var dsChuyen = GetDanhSachChuyen();
            var chuyenTrongNgay = dsChuyen.Count(c => c.KhoiHanh.Date == DateTime.Today);
            var veDaBan = dsChuyen.Sum(c => c.GheDaBan);
            var doanhThu = dsChuyen.Sum(c => c.GheDaBan * c.GiaVe);
            return new decimal[] { chuyenTrongNgay, dsChuyen.Count, veDaBan, doanhThu };
        }

        /// <summary>
        /// Danh sách tài xế dùng cho combo khi chưa kết nối được SQL Server.
        /// </summary>
        public static List<NhanVien> GetDanhSachTaiXe()
        {
            return GetDanhSachChuyen()
                .Select(c => c.TenTaiXe)
                .Distinct()
                .OrderBy(x => x)
                .Select(ten => new NhanVien { MaNV = null, HoTen = ten, VaiTro = "Tài xế" })
                .ToList();
        }

        /// <summary>
        /// Danh sách xe khách dùng cho combo khi chưa kết nối được SQL Server.
        /// </summary>
        public static List<XeKhach> GetDanhSachXe()
        {
            return GetDanhSachChuyen()
                .GroupBy(c => c.BienSoXe)
                .Select(g => new XeKhach
                {
                    BienSoXe = g.Key,
                    TenLoaiXe = g.First().SoGhe + " chỗ",
                    TongSoGhe = g.First().SoGhe
                })
                .OrderBy(x => x.BienSoXe)
                .ToList();
        }
    }
}
