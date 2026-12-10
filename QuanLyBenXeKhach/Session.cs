namespace QuanLyBenXeKhach
{
    /// <summary>
    /// Lưu thông tin người dùng đang đăng nhập trong phiên làm việc.
    /// </summary>
    public static class Session
    {
        public static string TenDangNhap { get; set; }
        public static string HoTen { get; set; }
        public static string VaiTro { get; set; }

        static Session()
        {
            TenDangNhap = "admin";
            HoTen = "Quản trị viên";
            VaiTro = "Quản trị";
        }

        public static void DangXuat()
        {
            TenDangNhap = null;
            HoTen = null;
            VaiTro = null;
        }
    }
}
