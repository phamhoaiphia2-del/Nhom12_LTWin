using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyBenXeKhach.Data;

namespace QuanLyBenXeKhach.Forms
{
    public partial class frmDangNhap : Form
    {
        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            var tenDangNhap = txtTenDangNhap.Text.Trim();
            var matKhau = txtMatKhau.Text;

            if (tenDangNhap.Length == 0 || matKhau.Length == 0)
            {
                HienThongBao("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.");
                return;
            }

            TaiKhoan taiKhoan = null;
            var coLoiCsdl = false;

            // Ưu tiên xác thực từ bảng TAIKHOAN trên SQL Server.
            // Truy vấn dùng tham số hóa (@TenDangNhap, @MatKhauHash) nên an toàn với SQL Injection.
            if (DataService.CoCsdl)
            {
                try
                {
                    taiKhoan = TaiKhoanRepository.DangNhap(tenDangNhap, matKhau);
                }
                catch (Exception)
                {
                    coLoiCsdl = true;
                }
            }

            // Không có CSDL (hoặc CSDL lỗi): dùng tài khoản demo để form vẫn chạy được.
            if (taiKhoan == null && (!DataService.CoCsdl || coLoiCsdl))
            {
                taiKhoan = DangNhapDemo(tenDangNhap, matKhau);
            }

            if (taiKhoan == null)
            {
                HienThongBao("Tên đăng nhập hoặc mật khẩu không đúng.");
                txtMatKhau.SelectAll();
                txtMatKhau.Focus();
                return;
            }

            Session.TenDangNhap = taiKhoan.TenDangNhap;
            Session.HoTen = taiKhoan.HoTen;
            Session.VaiTro = taiKhoan.VaiTro;
            Session.MaNV = taiKhoan.MaNV;

            if (!DataService.CoCsdl || coLoiCsdl)
            {
                MessageBox.Show(
                    "Không kết nối được CSDL QLBenXeKhach trên SQL Server.\r\n" +
                    "Ứng dụng đang dùng tài khoản và dữ liệu mẫu (demo).\r\n\r\n" +
                    "Chi tiết: " + (DataService.LoiKetNoi ?? "Không rõ"),
                    "Cảnh báo kết nối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        /// <summary>
        /// Tài khoản demo chỉ dùng khi không có SQL Server.
        /// </summary>
        private static TaiKhoan DangNhapDemo(string tenDangNhap, string matKhau)
        {
            if (matKhau != "123456")
            {
                return null;
            }

            if (tenDangNhap == "admin")
            {
                return new TaiKhoan { TenDangNhap = "admin", HoTen = "Quản trị viên", VaiTro = "Quản trị", MaNV = null };
            }

            if (tenDangNhap == "banve")
            {
                return new TaiKhoan { TenDangNhap = "banve", HoTen = "Nhân viên bán vé", VaiTro = "Bán vé", MaNV = "NV00006" };
            }

            return null;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void HienThongBao(string noiDung)
        {
            lblThongBao.ForeColor = Color.FromArgb(220, 38, 38);
            lblThongBao.Text = noiDung;
        }
    }
}
