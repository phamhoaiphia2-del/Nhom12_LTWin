using System;
using System.Collections.Generic;
using QuanLyBenXeKhach.Models;

namespace QuanLyBenXeKhach.Data
{
    /// <summary>
    /// Cổng truy cập dữ liệu cho các form:
    /// - Nếu kết nối được SQL Server QLBenXeKhach thì đọc dữ liệu thật.
    /// - Nếu không (ví dụ máy khác chưa cài CSDL) thì tự động quay về MockData
    ///   để ứng dụng vẫn chạy được, kèm cảnh báo trên giao diện.
    /// </summary>
    public static class DataService
    {
        private static bool? _coCsdl;

        public static string LoiKetNoi { get; private set; }

        /// <summary>True nếu lần đọc gần nhất đang dùng dữ liệu mẫu.</summary>
        public static bool DangDungDuLieuMau { get; private set; }

        public static bool CoCsdl
        {
            get
            {
                if (!_coCsdl.HasValue)
                {
                    string loi;
                    _coCsdl = Db.ThuKetNoi(out loi);
                    LoiKetNoi = loi;
                }
                return _coCsdl.Value;
            }
        }

        public static List<ChuyenXe> LayDanhSachChuyen()
        {
            if (CoCsdl)
            {
                try
                {
                    DangDungDuLieuMau = false;
                    return ChuyenXeRepository.LayDanhSach();
                }
                catch (Exception ex)
                {
                    LoiKetNoi = ex.Message;
                }
            }

            DangDungDuLieuMau = true;
            return MockData.GetDanhSachChuyen();
        }

        public static List<TuyenXe> LayDanhSachTuyen()
        {
            if (CoCsdl)
            {
                try
                {
                    DangDungDuLieuMau = false;
                    return ChuyenXeRepository.LayDanhSachTuyen();
                }
                catch (Exception ex)
                {
                    LoiKetNoi = ex.Message;
                }
            }

            DangDungDuLieuMau = true;
            return MockData.GetDanhSachTuyen();
        }

        public static List<XeKhach> LayDanhSachXe()
        {
            if (CoCsdl)
            {
                try
                {
                    DangDungDuLieuMau = false;
                    return ChuyenXeRepository.LayDanhSachXe();
                }
                catch (Exception ex)
                {
                    LoiKetNoi = ex.Message;
                }
            }

            DangDungDuLieuMau = true;
            return MockData.GetDanhSachXe();
        }

        public static List<NhanVien> LayDanhSachTaiXe()
        {
            if (CoCsdl)
            {
                try
                {
                    DangDungDuLieuMau = false;
                    return ChuyenXeRepository.LayDanhSachTaiXe();
                }
                catch (Exception ex)
                {
                    LoiKetNoi = ex.Message;
                }
            }

            DangDungDuLieuMau = true;
            return MockData.GetDanhSachTaiXe();
        }

        public static HashSet<string> LayGheDaBan(string maChuyen)
        {
            if (CoCsdl)
            {
                try
                {
                    return BanVeRepository.LayGheDaBan(maChuyen);
                }
                catch (Exception ex)
                {
                    LoiKetNoi = ex.Message;
                }
            }
            return new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        }
    }
}
