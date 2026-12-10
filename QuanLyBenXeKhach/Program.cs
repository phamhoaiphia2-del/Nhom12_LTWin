using System;
using System.Windows.Forms;
using QuanLyBenXeKhach.Forms;

namespace QuanLyBenXeKhach
{
    internal static class Program
    {
        /// <summary>
        /// Điểm khởi đầu của ứng dụng: mở form đăng nhập trước,
        /// chỉ khi đăng nhập thành công mới mở form chính.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (var formDangNhap = new frmDangNhap())
            {
                if (formDangNhap.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
            }

            Application.Run(new frmMain());
        }
    }
}
