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

        /// <summary>Mã nhân viên gắn với tài khoản (có thể null với tài khoản quản trị).</summary>
        public static string MaNV { get; set; }

        static Session()
        {
            DangXuat();
        }

        public static void DangXuat()
        {
            TenDangNhap = null;
            HoTen = null;
            VaiTro = null;
            MaNV = null;
        }
    }
}
