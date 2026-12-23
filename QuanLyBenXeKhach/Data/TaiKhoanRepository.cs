using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace QuanLyBenXeKhach.Data
{
    /// <summary>
    /// Tài khoản đăng nhập (ánh xạ bảng TAIKHOAN).
    /// </summary>
    public class TaiKhoan
    {
        public string TenDangNhap { get; set; }
        public string HoTen { get; set; }
        public string VaiTro { get; set; }
        public string MaNV { get; set; }
    }

    /// <summary>
    /// Truy vấn đăng nhập có tham số hóa để chống SQL Injection.
    /// TUYỆT ĐỐI không nối chuỗi người dùng nhập vào câu lệnh SQL.
    /// </summary>
    public static class TaiKhoanRepository
    {
        /// <summary>
        /// Băm mật khẩu bằng SHA-256, mã hóa Unicode (UTF-16LE) để khớp
        /// với hàm HASHBYTES('SHA2_256', N'...') của SQL Server.
        /// </summary>
        public static string BamMatKhau(string matKhau)
        {
            using (var sha = SHA256.Create())
            {
                var duLieu = Encoding.Unicode.GetBytes(matKhau);
                var bam = sha.ComputeHash(duLieu);
                var sb = new StringBuilder(bam.Length * 2);
                foreach (var b in bam)
                {
                    sb.Append(b.ToString("X2"));
                }
                return sb.ToString();
            }
        }

        /// <summary>
        /// Kiểm tra đăng nhập. Trả về null nếu sai tài khoản/mật khẩu
        /// hoặc tài khoản đang bị khóa.
        /// </summary>
        public static TaiKhoan DangNhap(string tenDangNhap, string matKhau)
        {
            // Câu lệnh dùng tham số @TenDangNhap, @MatKhauHash.
            // Kể cả khi người dùng nhập: admin' OR '1'='1
            // thì toàn bộ chuỗi đó chỉ là GIÁ TRỊ của tham số, không phải câu lệnh SQL.
            const string sql = @"
SELECT tk.TenDangNhap,
       tk.VaiTro,
       tk.MaNV,
       ISNULL(nv.HoTen, N'Quản trị viên') AS HoTen
FROM TAIKHOAN tk
LEFT JOIN NHANVIEN nv ON nv.MaNV = tk.MaNV
WHERE tk.TenDangNhap = @TenDangNhap
  AND tk.MatKhauHash  = @MatKhauHash
  AND tk.TrangThai    = N'Hoạt động';";

            using (var ketNoi = Db.MoKetNoi())
            using (var lenh = new SqlCommand(sql, ketNoi))
            {
                lenh.Parameters.Add("@TenDangNhap", SqlDbType.VarChar, 50).Value = tenDangNhap;
                lenh.Parameters.Add("@MatKhauHash", SqlDbType.Char, 64).Value = BamMatKhau(matKhau);

                using (var doc = lenh.ExecuteReader())
                {
                    if (!doc.Read())
                    {
                        return null;
                    }

                    return new TaiKhoan
                    {
                        TenDangNhap = doc.GetString(0),
                        VaiTro = doc.GetString(1),
                        MaNV = doc.IsDBNull(2) ? null : doc.GetString(2),
                        HoTen = doc.GetString(3)
                    };
                }
            }
        }
    }
}
