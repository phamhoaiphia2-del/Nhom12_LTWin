using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuanLyBenXeKhach.Data;
using QuanLyBenXeKhach.Models;

namespace QuanLyBenXeKhach.Forms
{
    public partial class frmBanVe : Form
    {
        private readonly List<ChuyenXe> _dsChuyen = new List<ChuyenXe>();
        private readonly List<ChuyenXe> _chuyenDangLoc = new List<ChuyenXe>();
        private readonly HashSet<string> _gheDangChon = new HashSet<string>();
        private readonly HashSet<string> _gheDaBan = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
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

            dtpNgay.Value = DateTime.Today;
            NapDuLieu();

            _dangNapDuLieu = false;
            LocDanhSachChuyen();
        }

        /// <summary>
        /// Nạp danh sách chuyến + tuyến + hình thức thanh toán từ CSDL (hoặc dữ liệu mẫu).
        /// </summary>
        private void NapDuLieu()
        {
            _dsChuyen.Clear();
            _dsChuyen.AddRange(DataService.LayDanhSachChuyen());

            var dsTuyen = new List<string> { "Tất cả tuyến" };
            dsTuyen.AddRange(_dsChuyen
                .Select(c => c.TenTuyen)
                .Distinct()
                .OrderBy(x => x));

            var tuyenDangChon = cboTuyen.SelectedItem as string;
            cboTuyen.DataSource = dsTuyen;
            if (tuyenDangChon != null && dsTuyen.Contains(tuyenDangChon))
            {
                cboTuyen.SelectedItem = tuyenDangChon;
            }

            var hinhThucDangChon = cboHinhThuc.SelectedItem as string;
            cboHinhThuc.DataSource = MockData.DsHinhThucThanhToan;
            if (hinhThucDangChon != null && MockData.DsHinhThucThanhToan.Contains(hinhThucDangChon))
            {
                cboHinhThuc.SelectedItem = hinhThucDangChon;
            }
            else
            {
                cboHinhThuc.SelectedIndex = 0;
            }
        }

        private static string TenGheThuTu(int i)
        {
            const int soCot = 4;
            var hang = i / soCot;
            var cot = i % soCot;
            return "ABCD"[cot].ToString() + (hang + 1).ToString("D2");
        }

        /// <summary>
        /// Lấy danh sách ghế đã bán của chuyến đang chọn từ bảng CHITIETVE.
        /// </summary>
        private void NapGheDaBan()
        {
            _gheDaBan.Clear();
            if (_chuyenDangChon == null)
            {
                return;
            }

            var tuCsdl = DataService.LayGheDaBan(_chuyenDangChon.MaChuyen);
            foreach (var ghe in tuCsdl)
            {
                _gheDaBan.Add(ghe);
            }

            // Dự phòng: không đọc được CSDL thì đánh dấu N ghế đầu như dữ liệu mẫu.
            if (_gheDaBan.Count == 0 && _chuyenDangChon.GheDaBan > 0)
            {
                var soGhe = Math.Min(_chuyenDangChon.GheDaBan, _chuyenDangChon.SoGhe);
                for (var i = 0; i < soGhe; i++)
                {
                    _gheDaBan.Add(TenGheThuTu(i));
                }
            }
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
            NapGheDaBan();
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
            NapGheDaBan();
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
                var tenGhe = TenGheThuTu(i);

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

                var daBan = _gheDaBan.Contains(tenGhe);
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

            var giaMotVe = _chuyenDangChon.GiaVe;
            if (chkKhachVIP.Checked)
            {
                giaMotVe = Math.Round(giaMotVe * 0.9m, 0);
            }

            var tong = giaMotVe * _gheDangChon.Count;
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

            var soDienThoai = txtSDT.Text.Trim();
            if (soDienThoai.Length == 0)
            {
                MessageBox.Show("Vui lòng nhập số điện thoại khách hàng.",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return;
            }

            var dsGhe = _gheDangChon.OrderBy(g => g).ToList();
            var maDatVe = "";
            var luuVaoCsdl = DataService.CoCsdl;

            if (luuVaoCsdl)
            {
                // Ghi thật vào SQL Server: HANHKHACH + HOADON + CHITIETVE (transaction, tham số hóa).
                try
                {
                    maDatVe = BanVeRepository.BanVe(
                        _chuyenDangChon.MaChuyen,
                        dsGhe,
                        _chuyenDangChon.GiaVe,
                        txtHoTen.Text.Trim(),
                        soDienThoai,
                        txtEmail.Text.Trim(),
                        chkKhachVIP.Checked,
                        cboHinhThuc.SelectedItem as string,
                        Session.MaNV);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không lưu được vé vào CSDL:\r\n" + ex.Message,
                        "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                maDatVe = "HD" + DateTime.Now.ToString("yyyyMMddHHmmss");
            }

            var noiDung = "Thanh toán thành công!\r\n\r\n"
                          + "Mã đặt vé: " + maDatVe + "\r\n"
                          + "Khách hàng: " + txtHoTen.Text.Trim() + "\r\n"
                          + "Chuyến: " + _chuyenDangChon.MaChuyen + " - " + _chuyenDangChon.TenTuyen + "\r\n"
                          + "Ghế: " + string.Join(", ", dsGhe) + "\r\n"
                          + "Số vé: " + dsGhe.Count + "\r\n"
                          + "Tổng tiền: " + lblTongTien.Text + "\r\n"
                          + "Hình thức: " + cboHinhThuc.SelectedItem
                          + (luuVaoCsdl ? "\r\n\r\n(Đã ghi vào CSDL QLBenXeKhach)" : "\r\n\r\n(Đang ở chế độ dữ liệu mẫu)");

            MessageBox.Show(noiDung, "Kết quả bán vé", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (luuVaoCsdl)
            {
                btnLamMoi_Click(sender, e);
                _dangNapDuLieu = true;
                NapDuLieu();
                _dangNapDuLieu = false;
                LocDanhSachChuyen();
            }
            else
            {
                foreach (var ghe in dsGhe)
                {
                    _gheDaBan.Add(ghe);
                }
                btnLamMoi_Click(sender, e);
            }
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
