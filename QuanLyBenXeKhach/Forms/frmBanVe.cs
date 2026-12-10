using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuanLyBenXeKhach.Models;

namespace QuanLyBenXeKhach.Forms
{
    public partial class frmBanVe : Form
    {
        private readonly List<ChuyenXe> _dsChuyen = new List<ChuyenXe>();
        private readonly List<ChuyenXe> _chuyenDangLoc = new List<ChuyenXe>();
        private readonly HashSet<string> _gheDangChon = new HashSet<string>();
        private readonly Dictionary<string, Button> _nutGhe = new Dictionary<string, Button>();
        private ChuyenXe _chuyenDangChon;
        private bool _dangNapDuLieu;

        private static readonly Color MauGheTrong = Color.White;
        private static readonly Color MauGheDaBan = Color.FromArgb(203, 213, 225);
        private static readonly Color MauGheDangChon = Color.FromArgb(245, 158, 11);
        private static readonly Color MauChuTrong = Color.FromArgb(30, 58, 138);
        private static readonly Color MauChuDaBan = Color.FromArgb(148, 163, 184);

        public frmBanVe()
        {
            InitializeComponent();
        }

        private void frmBanVe_Load(object sender, EventArgs e)
        {
            _dangNapDuLieu = true;

            cboTuyen.DataSource = MockData.DsTuyen;
            cboHinhThuc.DataSource = MockData.DsHinhThucThanhToan;
            cboHinhThuc.SelectedIndex = 0;
            dtpNgay.Value = DateTime.Today;

            _dsChuyen.AddRange(MockData.GetDanhSachChuyen());

            _dangNapDuLieu = false;
            LocDanhSachChuyen();
        }

        private void LocDanhSachChuyen()
        {
            _dangNapDuLieu = true;

            var tenTuyen = cboTuyen.SelectedItem as string;
            var ngayDi = dtpNgay.Value.Date;

            _chuyenDangLoc.Clear();
            _chuyenDangLoc.AddRange(_dsChuyen
                .Where(c => c.TrangThai == "Đang mở bán")
                .Where(c => string.IsNullOrEmpty(tenTuyen)
                            || tenTuyen == "Tất cả tuyến"
                            || c.TenTuyen == tenTuyen)
                .Where(c => c.KhoiHanh.Date >= ngayDi)
                .OrderBy(c => c.KhoiHanh)
                .ToList());

            cboChuyen.DataSource = null;
            cboChuyen.DataSource = _chuyenDangLoc
                .Select(c => c.MaChuyen + "  •  " + c.KhoiHanh.ToString("dd/MM HH:mm") + "  •  " + c.TenTuyen)
                .ToList();

            lblKetQua.Text = _chuyenDangLoc.Count + " chuyến đang mở bán";

            if (_chuyenDangLoc.Count > 0)
            {
                cboChuyen.SelectedIndex = 0;
                _chuyenDangChon = _chuyenDangLoc[0];
            }
            else
            {
                _chuyenDangChon = null;
            }

            _dangNapDuLieu = false;

            // Vẽ lại sơ đồ ghế theo chuyến đang được chọn (sự kiện SelectedIndexChanged
            // ở trên bị bỏ qua vì cờ _dangNapDuLieu đang bật).
            _gheDangChon.Clear();
            TaoSoDoGhe();
            CapNhatDanhSachVe();
        }

        private void cboChuyen_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_dangNapDuLieu)
            {
                return;
            }

            var viTri = cboChuyen.SelectedIndex;
            _chuyenDangChon = viTri >= 0 && viTri < _chuyenDangLoc.Count ? _chuyenDangLoc[viTri] : null;
            _gheDangChon.Clear();
            TaoSoDoGhe();
            CapNhatDanhSachVe();
        }

        private void TaoSoDoGhe()
        {
            panelSeats.SuspendLayout();
            panelSeats.Controls.Clear();
            _nutGhe.Clear();

            if (_chuyenDangChon == null)
            {
                panelSeats.ResumeLayout();
                return;
            }

            const int soCot = 4;
            const int rong = 60;
            const int cao = 44;

            for (var i = 0; i < _chuyenDangChon.SoGhe; i++)
            {
                var hang = i / soCot;
                var cot = i % soCot;
                var tenGhe = "ABCD"[cot].ToString() + (hang + 1).ToString("D2");

                var nut = new Button
                {
                    Text = tenGhe,
                    Size = new Size(rong, cao),
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand,
                    Tag = tenGhe,
                    // 2 ghế bên trái + lối đi + 2 ghế bên phải
                    Location = new Point(38 + (cot * 68) + (cot >= 2 ? 20 : 0), 16 + (hang * 54))
                };
                nut.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);

                var daBan = i < _chuyenDangChon.GheDaBan;
                if (daBan)
                {
                    nut.BackColor = MauGheDaBan;
                    nut.ForeColor = MauChuDaBan;
                    nut.Enabled = false;
                    nut.FlatAppearance.BorderColor = MauGheDaBan;
                }
                else
                {
                    nut.BackColor = MauGheTrong;
                    nut.ForeColor = MauChuTrong;
                }

                nut.Click += NutGhe_Click;
                panelSeats.Controls.Add(nut);
                _nutGhe[tenGhe] = nut;
            }

            panelSeats.ResumeLayout();
        }

        private void NutGhe_Click(object sender, EventArgs e)
        {
            var nut = (Button)sender;
            var tenGhe = (string)nut.Tag;

            if (_gheDangChon.Contains(tenGhe))
            {
                _gheDangChon.Remove(tenGhe);
                nut.BackColor = MauGheTrong;
                nut.ForeColor = MauChuTrong;
            }
            else
            {
                _gheDangChon.Add(tenGhe);
                nut.BackColor = MauGheDangChon;
                nut.ForeColor = Color.White;
            }

            CapNhatDanhSachVe();
        }

        private void CapNhatDanhSachVe()
        {
            dgvVe.Rows.Clear();

            if (_chuyenDangChon != null)
            {
                foreach (var ghe in _gheDangChon.OrderBy(g => g))
                {
                    dgvVe.Rows.Add(ghe, _chuyenDangChon.MaChuyen, _chuyenDangChon.GiaVe.ToString("#,##0"));
                }
            }

            lblSoVe.Text = _gheDangChon.Count == 0
                ? "Chưa chọn vé nào."
                : "Đã chọn " + _gheDangChon.Count + " vé: " + string.Join(", ", _gheDangChon.OrderBy(g => g));

            CapNhatTongTien();
        }

        private void CapNhatTongTien()
        {
            if (_chuyenDangChon == null)
            {
                lblTongTien.Text = "0 đ";
                return;
            }

            var tong = _chuyenDangChon.GiaVe * _gheDangChon.Count;
            if (chkKhachVIP.Checked)
            {
                tong = tong * 0.9m;
            }

            lblTongTien.Text = tong.ToString("#,##0") + " đ";
        }

        private void chkKhachVIP_CheckedChanged(object sender, EventArgs e)
        {
            CapNhatTongTien();
        }

        private void btnLocChuyen_Click(object sender, EventArgs e)
        {
            LocDanhSachChuyen();
        }

        private void btnXoaVe_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dong in dgvVe.SelectedRows)
            {
                var tenGhe = dong.Cells[0].Value as string;
                if (tenGhe != null && _nutGhe.ContainsKey(tenGhe))
                {
                    _gheDangChon.Remove(tenGhe);
                    var nut = _nutGhe[tenGhe];
                    nut.BackColor = MauGheTrong;
                    nut.ForeColor = MauChuTrong;
                }
            }

            CapNhatDanhSachVe();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtHoTen.Clear();
            txtSDT.Clear();
            txtEmail.Clear();
            chkKhachVIP.Checked = false;
            _gheDangChon.Clear();
            TaoSoDoGhe();
            CapNhatDanhSachVe();
            txtHoTen.Focus();
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (_chuyenDangChon == null)
            {
                MessageBox.Show("Vui lòng chọn chuyến xe trước khi bán vé.",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_gheDangChon.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một ghế trống.",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtHoTen.Text.Trim().Length == 0)
            {
                MessageBox.Show("Vui lòng nhập họ tên khách hàng.",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }

            // TODO: khi nối SQL Server sẽ INSERT vào HOADON + CHITIETVE và cập nhật lại sơ đồ ghế.
            var maDatVe = "HD" + DateTime.Now.ToString("yyyyMMddHHmmss");

            var noiDung = "Thanh toán thành công!\r\n\r\n"
                          + "Mã đặt vé: " + maDatVe + "\r\n"
                          + "Khách hàng: " + txtHoTen.Text.Trim() + "\r\n"
                          + "Chuyến: " + _chuyenDangChon.MaChuyen + " - " + _chuyenDangChon.TenTuyen + "\r\n"
                          + "Ghế: " + string.Join(", ", _gheDangChon.OrderBy(g => g)) + "\r\n"
                          + "Số vé: " + _gheDangChon.Count + "\r\n"
                          + "Tổng tiền: " + lblTongTien.Text + "\r\n"
                          + "Hình thức: " + cboHinhThuc.SelectedItem;

            MessageBox.Show(noiDung, "Kết quả bán vé", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnLamMoi_Click(sender, e);
        }

        private void btnInVe_Click(object sender, EventArgs e)
        {
            if (_gheDangChon.Count == 0)
            {
                MessageBox.Show("Chưa có vé nào để in.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            MessageBox.Show("Đã gửi " + _gheDangChon.Count + " vé tới máy in.",
                "In vé", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
