using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuanLyBenXeKhach.Data;
using QuanLyBenXeKhach.Models;

namespace QuanLyBenXeKhach.Forms
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
            NoiSuKienMenu();
        }

        private void NoiSuKienMenu()
        {
            itemDangXuat.Click += btnDangXuat_Click;
            itemThoat.Click += (s, e) => Close();

            itemBanVe.Click += btnBanVe_Click;
            itemChuyenXe.Click += btnChuyenXe_Click;
            itemTuyenXe.Click += btnTuyenXe_Click;
            itemXeKhach.Click += btnXeKhach_Click;
            itemNhanVien.Click += btnNhanVien_Click;
            itemKhachHang.Click += (s, e) => ChuaXayDung("Quản lý khách hàng");
            itemLenhXuatBen.Click += (s, e) => ChuaXayDung("Lập lệnh xuất bến");
            itemHoanVe.Click += (s, e) => ChuaXayDung("Hủy vé - hoàn tiền");
            itemThongKe.Click += btnBaoCao_Click;
            itemGioiThieu.Click += (s, e) => MessageBox.Show(
                "PHẦN MỀM QUẢN LÝ BẾN XE KHÁCH\r\n\r\n" +
                "Đồ án môn Lập trình Windows\r\n" +
                "Nhóm 12 - Lớp 24DATA1 - Khoa CNTT, HUTECH\r\n" +
                "Giảng viên hướng dẫn: ThS. Dương Thành Phết",
                "Giới thiệu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            lblXinChao.Text = "Xin chào: " + (Session.HoTen ?? "Người dùng");

            var dsChuyen = DataService.LayDanhSachChuyen();

            var chuyenTrongNgay = dsChuyen.Count(c => c.KhoiHanh.Date == DateTime.Today);
            var veDaBan = dsChuyen.Sum(c => c.GheDaBan);
            var doanhThu = dsChuyen.Sum(c => c.GheDaBan * c.GiaVe);

            lblSo1.Text = chuyenTrongNgay.ToString("0");
            lblSo2.Text = veDaBan.ToString("0");
            lblSo3.Text = doanhThu.ToString("#,##0");
            lblSo4.Text = dsChuyen.Select(c => c.BienSoXe).Distinct().Count().ToString();

            lblTrangThaiStatus.Text = DataService.DangDungDuLieuMau
                ? "Chưa kết nối CSDL - đang dùng dữ liệu mẫu"
                : "Đã kết nối CSDL QLBenXeKhach (" + Session.TenDangNhap + " - " + Session.VaiTro + ")";

            dgvHoatDong.Rows.Clear();
            foreach (var chuyen in dsChuyen.OrderBy(c => c.KhoiHanh))
            {
                dgvHoatDong.Rows.Add(
                    chuyen.MaChuyen,
                    chuyen.TenTuyen,
                    chuyen.BienSoXe,
                    chuyen.KhoiHanh.ToString("dd/MM/yyyy HH:mm"),
                    chuyen.GheDaBan + "/" + chuyen.SoGhe,
                    chuyen.TrangThai);
            }

            CapNhatDongHo();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            CapNhatDongHo();
        }

        private void CapNhatDongHo()
        {
            lblGioStatus.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void btnBanVe_Click(object sender, EventArgs e)
        {
            MoForm(new frmBanVe(), "Bán vé - đặt vé");
        }

        private void btnChuyenXe_Click(object sender, EventArgs e)
        {
            MoForm(new frmQuanLyChuyenXe(), "Quản lý chuyến xe");
        }

        private void btnTuyenXe_Click(object sender, EventArgs e)
        {
            ChuaXayDung("Quản lý tuyến xe");
        }

        private void btnXeKhach_Click(object sender, EventArgs e)
        {
            ChuaXayDung("Quản lý xe khách");
        }

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            ChuaXayDung("Quản lý nhân viên");
        }

        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            ChuaXayDung("Báo cáo - thống kê");
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            var traLoi = MessageBox.Show("Bạn có chắc muốn đăng xuất khỏi hệ thống?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (traLoi == DialogResult.Yes)
            {
                Session.DangXuat();
                Application.Restart();
            }
        }

        private void MoForm(Form formCon, string tenChucNang)
        {
            lblTrangThaiStatus.Text = "Đang mở: " + tenChucNang;
            formCon.StartPosition = FormStartPosition.CenterParent;
            formCon.ShowDialog(this);
            lblTrangThaiStatus.Text = "Sẵn sàng";
        }

        private void ChuaXayDung(string tenChucNang)
        {
            MessageBox.Show("Chức năng \"" + tenChucNang + "\" đang được xây dựng.",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
