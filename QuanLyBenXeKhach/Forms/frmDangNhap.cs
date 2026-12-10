using System;
using System.Drawing;
using System.Windows.Forms;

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

            // TODO: thay bằng truy vấn bảng TAIKHOAN trên SQL Server.
            var hopLe = (tenDangNhap == "admin" && matKhau == "123456")
                        || (tenDangNhap == "banve" && matKhau == "123456");

            if (!hopLe)
            {
                HienThongBao("Tên đăng nhập hoặc mật khẩu không đúng.");
                txtMatKhau.SelectAll();
                txtMatKhau.Focus();
                return;
            }

            Session.TenDangNhap = tenDangNhap;
            Session.HoTen = tenDangNhap == "admin" ? "Quản trị viên" : "Nhân viên bán vé";
            Session.VaiTro = tenDangNhap == "admin" ? "Quản trị" : "Bán vé";

            DialogResult = DialogResult.OK;
            Close();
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
