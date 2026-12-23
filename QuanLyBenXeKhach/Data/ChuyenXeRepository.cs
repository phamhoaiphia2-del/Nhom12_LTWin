using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QuanLyBenXeKhach.Models;

namespace QuanLyBenXeKhach.Data
{
    /// <summary>
    /// Đọc/ghi bảng CHUYENXE (kèm thông tin tuyến, xe, tài xế và số ghế đã bán).
    /// Mọi câu lệnh đều dùng tham số hóa.
    /// </summary>
    public static class ChuyenXeRepository
    {
        public static List<ChuyenXe> LayDanhSach()
        {
            const string sql = @"
SELECT cx.MaChuyen,
       cx.MaTuyen,
       tx.TenTuyen,
       cx.BienSoXe,
       cx.MaTaiXe,
       nv.HoTen AS TenTaiXe,
       cx.ThoiGianKhoiHanh,
       cx.ThoiGianDenDuKien,
       cx.GiaVeApDung,
       xk.TongSoGhe,
       cx.TrangThaiChuyen,
       (SELECT COUNT(*) FROM CHITIETVE ct
        WHERE ct.MaChuyen = cx.MaChuyen AND ct.TrangThaiVe = N'Hợp lệ') AS GheDaBan
FROM CHUYENXE cx
INNER JOIN TUYENXE  tx ON tx.MaTuyen  = cx.MaTuyen
INNER JOIN XEKHACH  xk ON xk.BienSoXe = cx.BienSoXe
INNER JOIN NHANVIEN nv ON nv.MaNV     = cx.MaTaiXe
ORDER BY cx.ThoiGianKhoiHanh;";

            var ketQua = new List<ChuyenXe>();
            using (var ketNoi = Db.MoKetNoi())
            using (var lenh = new SqlCommand(sql, ketNoi))
            using (var doc = lenh.ExecuteReader())
            {
                while (doc.Read())
                {
                    ketQua.Add(DocChuyenXe(doc));
                }
            }
            return ketQua;
        }

        private static ChuyenXe DocChuyenXe(SqlDataReader doc)
        {
            return new ChuyenXe
            {
                MaChuyen = doc.GetString(0),
                MaTuyen = doc.GetString(1),
                TenTuyen = doc.GetString(2),
                BienSoXe = doc.GetString(3),
                MaTaiXe = doc.GetString(4),
                TenTaiXe = doc.GetString(5),
                KhoiHanh = doc.GetDateTime(6),
                DenDuKien = doc.GetDateTime(7),
                GiaVe = doc.GetDecimal(8),
                SoGhe = doc.GetInt32(9),
                TrangThai = doc.GetString(10),
                GheDaBan = doc.GetInt32(11)
            };
        }

        public static List<TuyenXe> LayDanhSachTuyen()
        {
            const string sql = @"
SELECT MaTuyen, TenTuyen, BenDi, BenDen, CuLy, ThoiGianChayChuan, GiaVeNiemYet
FROM TUYENXE
ORDER BY TenTuyen;";

            var ketQua = new List<TuyenXe>();
            using (var ketNoi = Db.MoKetNoi())
            using (var lenh = new SqlCommand(sql, ketNoi))
            using (var doc = lenh.ExecuteReader())
            {
                while (doc.Read())
                {
                    ketQua.Add(new TuyenXe
                    {
                        MaTuyen = doc.GetString(0),
                        TenTuyen = doc.GetString(1),
                        BenDi = doc.GetString(2),
                        BenDen = doc.GetString(3),
                        CuLy = doc.GetInt32(4),
                        ThoiGianChayChuan = doc.GetDouble(5),
                        GiaVeNiemYet = doc.GetDecimal(6)
                    });
                }
            }
            return ketQua;
        }

        public static List<XeKhach> LayDanhSachXe()
        {
            const string sql = @"
SELECT BienSoXe, TenLoaiXe, TongSoGhe
FROM XEKHACH
ORDER BY BienSoXe;";

            var ketQua = new List<XeKhach>();
            using (var ketNoi = Db.MoKetNoi())
            using (var lenh = new SqlCommand(sql, ketNoi))
            using (var doc = lenh.ExecuteReader())
            {
                while (doc.Read())
                {
                    ketQua.Add(new XeKhach
                    {
                        BienSoXe = doc.GetString(0),
                        TenLoaiXe = doc.GetString(1),
                        TongSoGhe = doc.GetInt32(2)
                    });
                }
            }
            return ketQua;
        }

        public static List<NhanVien> LayDanhSachTaiXe()
        {
            const string sql = @"
SELECT MaNV, HoTen, VaiTro
FROM NHANVIEN
WHERE VaiTro = N'Tài xế'
ORDER BY HoTen;";

            var ketQua = new List<NhanVien>();
            using (var ketNoi = Db.MoKetNoi())
            using (var lenh = new SqlCommand(sql, ketNoi))
            using (var doc = lenh.ExecuteReader())
            {
                while (doc.Read())
                {
                    ketQua.Add(new NhanVien
                    {
                        MaNV = doc.GetString(0),
                        HoTen = doc.GetString(1),
                        VaiTro = doc.GetString(2)
                    });
                }
            }
            return ketQua;
        }

        public static void Them(ChuyenXe chuyen)
        {
            const string sql = @"
INSERT INTO CHUYENXE
    (MaChuyen, MaTuyen, BienSoXe, MaTaiXe, ThoiGianKhoiHanh, ThoiGianDenDuKien, GiaVeApDung, TrangThaiChuyen)
VALUES
    (@MaChuyen, @MaTuyen, @BienSoXe, @MaTaiXe, @KhoiHanh, @DenDuKien, @GiaVe, @TrangThai);";

            using (var ketNoi = Db.MoKetNoi())
            using (var lenh = new SqlCommand(sql, ketNoi))
            {
                GanThamSo(lenh, chuyen);
                lenh.ExecuteNonQuery();
            }
        }

        public static void Sua(ChuyenXe chuyen)
        {
            const string sql = @"
UPDATE CHUYENXE
SET MaTuyen = @MaTuyen,
    BienSoXe = @BienSoXe,
    MaTaiXe = @MaTaiXe,
    ThoiGianKhoiHanh = @KhoiHanh,
    ThoiGianDenDuKien = @DenDuKien,
    GiaVeApDung = @GiaVe,
    TrangThaiChuyen = @TrangThai
WHERE MaChuyen = @MaChuyen;";

            using (var ketNoi = Db.MoKetNoi())
            using (var lenh = new SqlCommand(sql, ketNoi))
            {
                GanThamSo(lenh, chuyen);
                lenh.ExecuteNonQuery();
            }
        }

        private static void GanThamSo(SqlCommand lenh, ChuyenXe chuyen)
        {
            lenh.Parameters.Add("@MaChuyen", SqlDbType.VarChar, 15).Value = chuyen.MaChuyen;
            lenh.Parameters.Add("@MaTuyen", SqlDbType.VarChar, 10).Value = chuyen.MaTuyen;
            lenh.Parameters.Add("@BienSoXe", SqlDbType.VarChar, 15).Value = chuyen.BienSoXe;
            lenh.Parameters.Add("@MaTaiXe", SqlDbType.VarChar, 10).Value = chuyen.MaTaiXe;
            lenh.Parameters.Add("@KhoiHanh", SqlDbType.DateTime).Value = chuyen.KhoiHanh;
            lenh.Parameters.Add("@DenDuKien", SqlDbType.DateTime).Value = chuyen.DenDuKien;
            lenh.Parameters.Add("@GiaVe", SqlDbType.Decimal).Value = chuyen.GiaVe;
            lenh.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 30).Value = chuyen.TrangThai;
        }

        public static void Xoa(string maChuyen)
        {
            const string sql = "DELETE FROM CHUYENXE WHERE MaChuyen = @MaChuyen;";

            using (var ketNoi = Db.MoKetNoi())
            using (var lenh = new SqlCommand(sql, ketNoi))
            {
                lenh.Parameters.Add("@MaChuyen", SqlDbType.VarChar, 15).Value = maChuyen;
                lenh.ExecuteNonQuery();
            }
        }
    }
}
