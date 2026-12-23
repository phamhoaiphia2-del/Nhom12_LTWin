using System;
using System.Configuration;
using System.Data.SqlClient;

namespace QuanLyBenXeKhach.Data
{
    /// <summary>
    /// Quản lý kết nối SQL Server cho toàn bộ ứng dụng.
    /// Chuỗi kết nối đọc từ App.config (mục connectionStrings, tên "QLBenXeKhach"),
    /// nếu không có thì dùng chuỗi mặc định tới .\SQLEXPRESS.
    /// </summary>
    public static class Db
    {
        private const string ChuoiMacDinh =
            @"Server=.\SQLEXPRESS;Database=QLBenXeKhach;Integrated Security=True;TrustServerCertificate=True;";

        public static string ChuoiKetNoi
        {
            get
            {
                var cauHinh = ConfigurationManager.ConnectionStrings["QLBenXeKhach"];
                if (cauHinh != null && !string.IsNullOrWhiteSpace(cauHinh.ConnectionString))
                {
                    return cauHinh.ConnectionString;
                }
                return ChuoiMacDinh;
            }
        }

        /// <summary>
        /// Mở một kết nối mới (người gọi tự đóng bằng using).
        /// </summary>
        public static SqlConnection MoKetNoi()
        {
            var ketNoi = new SqlConnection(ChuoiKetNoi);
            ketNoi.Open();
            return ketNoi;
        }

        /// <summary>
        /// Thử kết nối CSDL, trả về false kèm thông điệp lỗi nếu thất bại.
        /// </summary>
        public static bool ThuKetNoi(out string thongDiepLoi)
        {
            try
            {
                using (var ketNoi = MoKetNoi())
                {
                    thongDiepLoi = null;
                    return true;
                }
            }
            catch (Exception ex)
            {
                thongDiepLoi = ex.Message;
                return false;
            }
        }
    }
}
