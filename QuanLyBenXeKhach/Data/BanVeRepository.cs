using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyBenXeKhach.Data
{
    /// <summary>
    /// Nghiệp vụ bán vé có tương tác CSDL: đọc ghế đã bán và ghi
    /// HANHKHACH + HOADON + CHITIETVE trong một transaction.
    /// Tất cả câu lệnh đều dùng tham số hóa.
    /// </summary>
    public static class BanVeRepository
    {
        /// <summary>
        /// Lấy danh sách vị trí ghế đã bán (vé còn hợp lệ) của một chuyến.
        /// </summary>
        public static HashSet<string> LayGheDaBan(string maChuyen)
        {
            const string sql = @"
SELECT MaViTriGhe
FROM CHITIETVE
WHERE MaChuyen = @MaChuyen
  AND TrangThaiVe = N'Hợp lệ';";

            var ketQua = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var ketNoi = Db.MoKetNoi())
            using (var lenh = new SqlCommand(sql, ketNoi))
            {
                lenh.Parameters.Add("@MaChuyen", SqlDbType.VarChar, 15).Value = maChuyen;
                using (var doc = lenh.ExecuteReader())
                {
                    while (doc.Read())
                    {
                        ketQua.Add(doc.GetString(0).Trim());
                    }
                }
            }
            return ketQua;
        }

        /// <summary>
        /// Ghi một giao dịch bán vé vào CSDL, trả về mã hóa đơn (MaDatVe).
        /// </summary>
        public static string BanVe(
            string maChuyen,
            IList<string> dsGhe,
            decimal giaVe,
            string hoTen,
            string soDienThoai,
            string email,
            bool khachVIP,
            string hinhThucThanhToan,
            string maNVLap)
        {
            if (dsGhe == null || dsGhe.Count == 0)
            {
                throw new ArgumentException("Chưa chọn ghế nào.");
            }

            var maNhanVien = string.IsNullOrWhiteSpace(maNVLap) ? "NV00006" : maNVLap;

            using (var ketNoi = Db.MoKetNoi())
            using (var giaoDich = ketNoi.BeginTransaction())
            {
                try
                {
                    // 1. Tìm khách hàng theo số điện thoại, chưa có thì tạo mới.
                    var maHK = TimHoacTaoKhachHang(ketNoi, giaoDich, hoTen, soDienThoai, email, khachVIP);

                    // 2. Sinh mã hóa đơn và chèn HOADON.
                    var maDatVe = SinhMaHoaDon(ketNoi, giaoDich);
                    var giaThucTe = khachVIP ? Math.Round(giaVe * 0.9m, 0) : giaVe;
                    var tongTien = giaThucTe * dsGhe.Count;

                    const string sqlHoaDon = @"
INSERT INTO HOADON
    (MaDatVe, MaHK, MaNVLap, NgayDat, TongTien, HinhThucThanhToan, TrangThaiThanhToan)
VALUES
    (@MaDatVe, @MaHK, @MaNVLap, GETDATE(), @TongTien, @HinhThuc, N'Đã thanh toán');";

                    using (var lenh = new SqlCommand(sqlHoaDon, ketNoi, giaoDich))
                    {
                        lenh.Parameters.Add("@MaDatVe", SqlDbType.VarChar, 15).Value = maDatVe;
                        lenh.Parameters.Add("@MaHK", SqlDbType.VarChar, 10).Value = maHK;
                        lenh.Parameters.Add("@MaNVLap", SqlDbType.VarChar, 10).Value = maNhanVien;
                        lenh.Parameters.Add("@TongTien", SqlDbType.Decimal).Value = tongTien;
                        lenh.Parameters.Add("@HinhThuc", SqlDbType.NVarChar, 30).Value = hinhThucThanhToan;
                        lenh.ExecuteNonQuery();
                    }

                    // 3. Lấy điểm đón/trả theo tuyến để lưu vào vé.
                    string diemDon;
                    string diemTra;
                    LayDiemDonTra(ketNoi, giaoDich, maChuyen, out diemDon, out diemTra);

                    // 4. Chèn từng vé vào CHITIETVE.
                    const string sqlVe = @"
INSERT INTO CHITIETVE
    (MaVe, MaDatVe, MaChuyen, MaViTriGhe, GiaVeThucTe, DiemDon, DiemTra, TrangThaiVe)
VALUES
    (@MaVe, @MaDatVe, @MaChuyen, @MaViTriGhe, @GiaVe, @DiemDon, @DiemTra, N'Hợp lệ');";

                    foreach (var ghe in dsGhe)
                    {
                        var maVe = SinhMaVe(ketNoi, giaoDich);
                        using (var lenh = new SqlCommand(sqlVe, ketNoi, giaoDich))
                        {
                            lenh.Parameters.Add("@MaVe", SqlDbType.VarChar, 15).Value = maVe;
                            lenh.Parameters.Add("@MaDatVe", SqlDbType.VarChar, 15).Value = maDatVe;
                            lenh.Parameters.Add("@MaChuyen", SqlDbType.VarChar, 15).Value = maChuyen;
                            lenh.Parameters.Add("@MaViTriGhe", SqlDbType.VarChar, 10).Value = ghe;
                            lenh.Parameters.Add("@GiaVe", SqlDbType.Decimal).Value = giaThucTe;
                            lenh.Parameters.Add("@DiemDon", SqlDbType.NVarChar, 150).Value =
                                string.IsNullOrWhiteSpace(diemDon) ? (object)DBNull.Value : diemDon;
                            lenh.Parameters.Add("@DiemTra", SqlDbType.NVarChar, 150).Value =
                                string.IsNullOrWhiteSpace(diemTra) ? (object)DBNull.Value : diemTra;
                            lenh.ExecuteNonQuery();
                        }
                    }

                    giaoDich.Commit();
                    return maDatVe;
                }
                catch
                {
                    giaoDich.Rollback();
                    throw;
                }
            }
        }

        private static string TimHoacTaoKhachHang(
            SqlConnection ketNoi,
            SqlTransaction giaoDich,
            string hoTen,
            string soDienThoai,
            string email,
            bool khachVIP)
        {
            const string sqlTim = @"
SELECT TOP 1 MaHK
FROM HANHKHACH
WHERE SoDienThoai = @SoDienThoai
ORDER BY MaHK;";

            using (var lenh = new SqlCommand(sqlTim, ketNoi, giaoDich))
            {
                lenh.Parameters.Add("@SoDienThoai", SqlDbType.VarChar, 15).Value = soDienThoai;
                var daCo = lenh.ExecuteScalar();
                if (daCo != null && daCo != DBNull.Value)
                {
                    return Convert.ToString(daCo);
                }
            }

            const string sqlMaMoi = @"
SELECT ISNULL(MAX(CAST(SUBSTRING(MaHK, 3, 20) AS INT)), 0) + 1
FROM HANHKHACH;";

            int soMoi;
            using (var lenh = new SqlCommand(sqlMaMoi, ketNoi, giaoDich))
            {
                soMoi = Convert.ToInt32(lenh.ExecuteScalar());
            }
            var maHK = "HK" + soMoi.ToString("D6");

            const string sqlThem = @"
INSERT INTO HANHKHACH (MaHK, HoTen, SoDienThoai, Email, PhanHangKhachHang)
VALUES (@MaHK, @HoTen, @SoDienThoai, @Email, @PhanHang);";

            using (var lenh = new SqlCommand(sqlThem, ketNoi, giaoDich))
            {
                lenh.Parameters.Add("@MaHK", SqlDbType.VarChar, 10).Value = maHK;
                lenh.Parameters.Add("@HoTen", SqlDbType.NVarChar, 100).Value = hoTen;
                lenh.Parameters.Add("@SoDienThoai", SqlDbType.VarChar, 15).Value = soDienThoai;
                lenh.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value =
                    string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email;
                lenh.Parameters.Add("@PhanHang", SqlDbType.NVarChar, 20).Value = khachVIP ? "VIP" : "Thường";
                lenh.ExecuteNonQuery();
            }

            return maHK;
        }

        private static string SinhMaHoaDon(SqlConnection ketNoi, SqlTransaction giaoDich)
        {
            const string sql = @"
SELECT ISNULL(MAX(CAST(SUBSTRING(MaDatVe, 3, 20) AS INT)), 0) + 1
FROM HOADON;";

            using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
            {
                var soMoi = Convert.ToInt32(lenh.ExecuteScalar());
                return "HD" + soMoi.ToString("D6");
            }
        }

        private static string SinhMaVe(SqlConnection ketNoi, SqlTransaction giaoDich)
        {
            const string sql = @"
SELECT ISNULL(MAX(CAST(SUBSTRING(MaVe, 3, 20) AS INT)), 0) + 1
FROM CHITIETVE;";

            using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
            {
                var soMoi = Convert.ToInt32(lenh.ExecuteScalar());
                return "VE" + soMoi.ToString("D6");
            }
        }

        private static void LayDiemDonTra(
            SqlConnection ketNoi,
            SqlTransaction giaoDich,
            string maChuyen,
            out string diemDon,
            out string diemTra)
        {
            const string sql = @"
SELECT tx.BenDi, tx.BenDen
FROM CHUYENXE cx
INNER JOIN TUYENXE tx ON tx.MaTuyen = cx.MaTuyen
WHERE cx.MaChuyen = @MaChuyen;";

            diemDon = null;
            diemTra = null;
            using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
            {
                lenh.Parameters.Add("@MaChuyen", SqlDbType.VarChar, 15).Value = maChuyen;
                using (var doc = lenh.ExecuteReader())
                {
                    if (doc.Read())
                    {
                        diemDon = doc.IsDBNull(0) ? null : doc.GetString(0);
                        diemTra = doc.IsDBNull(1) ? null : doc.GetString(1);
                    }
                }
            }
        }
    }
}
