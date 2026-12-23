using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuanLyBenXeKhach.Data;
using QuanLyBenXeKhach.Models;

namespace QuanLyBenXeKhach.Forms
{
    public partial class frmQuanLyChuyenXe : Form
    {
        private enum KieuThaoTac
        {
            Xem,
            Them,
            Sua
        }

        private readonly List<ChuyenXe> _tatCaChuyen = new List<ChuyenXe>();
        private readonly BindingList<ChuyenXe> _chuyenHienThi = new BindingList<ChuyenXe>();
        private KieuThaoTac _kieuThaoTac = KieuThaoTac.Xem;
        private ChuyenXe _chuyenDangChon;

        public frmQuanLyChuyenXe()
        {
            InitializeComponent();
        }

        private void frmQuanLyChuyenXe_Load(object sender, EventArgs e)
        {
            NapDuLieuCombo();
            _tatCaChuyen.AddRange(DataService.LayDanhSachChuyen());
            dgvChuyen.DataSource = _chuyenHienThi;
            cboXe.SelectedIndexChanged += cboXe_SelectedIndexChanged;
            LocDuLieu();
            ChuyenSangCheDoXem();
        }

        private void NapDuLieuCombo()
        {
            cboTuyen.DisplayMember = "TenTuyen";
            cboTuyen.ValueMember = "MaTuyen";
            cboTuyen.DataSource = DataService.LayDanhSachTuyen();

            cboXe.DisplayMember = "BienSoXe";
            cboXe.ValueMember = "BienSoXe";
            cboXe.DataSource = DataService.LayDanhSachXe();

            cboTaiXe.DisplayMember = "HoTen";
            cboTaiXe.ValueMember = "MaNV";
            cboTaiXe.DataSource = DataService.LayDanhSachTaiXe();

            cboTrangThai.DataSource = MockData.DsTrangThai.Where(t => t != "Tất cả trạng thái").ToList();
            cboLocTrangThai.DataSource = MockData.DsTrangThai;
            cboLocTrangThai.SelectedIndex = 0;
        }

        private void cboXe_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatSoGheTheoXe();
        }

        private void CapNhatSoGheTheoXe()
        {
            var xe = cboXe.SelectedItem as XeKhach;
            if (xe != null && xe.TongSoGhe > 0)
            {
                numSoGhe.Value = Math.Max(numSoGhe.Minimum, Math.Min(numSoGhe.Maximum, xe.TongSoGhe));
            }
        }

        private void ChonXe(string bienSoXe)
        {
            foreach (var item in cboXe.Items)
            {
                var xe = item as XeKhach;
                if (xe != null && xe.BienSoXe == bienSoXe)
                {
                    cboXe.SelectedItem = item;
                    return;
                }
            }
            cboXe.SelectedIndex = -1;
        }

        private void ChonTaiXe(string maNV, string hoTen)
        {
            foreach (var item in cboTaiXe.Items)
            {
                var nv = item as NhanVien;
                if (nv == null)
                {
                    continue;
                }

                var khopMa = !string.IsNullOrEmpty(maNV) && nv.MaNV == maNV;
                var khopTen = string.IsNullOrEmpty(maNV) && nv.HoTen == hoTen;
                if (khopMa || khopTen)
                {
                    cboTaiXe.SelectedItem = item;
                    return;
                }
            }
            cboTaiXe.SelectedIndex = -1;
        }

        private void LocDuLieu()
        {
            var tuKhoa = txtTimKiem.Text.Trim().ToLower();
            var locTrangThai = cboLocTrangThai.SelectedItem as string;

            var ketQua = _tatCaChuyen.Where(c =>
                (tuKhoa.Length == 0
                 || c.MaChuyen.ToLower().Contains(tuKhoa)
                 || c.TenTuyen.ToLower().Contains(tuKhoa))
                && (string.IsNullOrEmpty(locTrangThai)
                    || locTrangThai == "Tất cả trạng thái"
                    || c.TrangThai == locTrangThai))
                .OrderBy(c => c.KhoiHanh)
                .ToList();

            _chuyenHienThi.RaiseListChangedEvents = false;
            _chuyenHienThi.Clear();
            foreach (var chuyen in ketQua)
            {
                _chuyenHienThi.Add(chuyen);
            }
            _chuyenHienThi.RaiseListChangedEvents = true;
            _chuyenHienThi.ResetBindings();

            lblKetQua.Text = "Tìm thấy " + ketQua.Count + " chuyến xe";
        }

        private void dgvChuyen_SelectionChanged(object sender, EventArgs e)
        {
            if (_kieuThaoTac != KieuThaoTac.Xem)
            {
                return;
            }

            _chuyenDangChon = dgvChuyen.CurrentRow != null
                ? dgvChuyen.CurrentRow.DataBoundItem as ChuyenXe
                : null;

            HienThiChiTiet(_chuyenDangChon);
        }

        private void HienThiChiTiet(ChuyenXe chuyen)
        {
            if (chuyen == null)
            {
                txtMaChuyen.Clear();
                txtGiaVe.Clear();
                cboTrangThai.SelectedIndex = -1;
                dtpKhoiHanh.Value = DateTime.Now;
                numSoGhe.Value = numSoGhe.Minimum;
                return;
            }

            txtMaChuyen.Text = chuyen.MaChuyen;
            cboTuyen.SelectedValue = chuyen.MaTuyen;
            ChonXe(chuyen.BienSoXe);
            ChonTaiXe(chuyen.MaTaiXe, chuyen.TenTaiXe);
            dtpKhoiHanh.Value = chuyen.KhoiHanh;
            txtGiaVe.Text = chuyen.GiaVe.ToString("0");
            numSoGhe.Value = Math.Max(numSoGhe.Minimum, Math.Min(numSoGhe.Maximum, chuyen.SoGhe));
            cboTrangThai.SelectedItem = chuyen.TrangThai;
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            LocDuLieu();
        }

        private void btnLamMoiLoc_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            cboLocTrangThai.SelectedIndex = 0;
            LocDuLieu();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            _kieuThaoTac = KieuThaoTac.Them;
            _chuyenDangChon = null;

            txtMaChuyen.Text = SinhMaChuyenMoi();
            txtGiaVe.Text = "150000";
            dtpKhoiHanh.Value = DateTime.Now.Date.AddDays(1).AddHours(6);
            cboTuyen.SelectedIndex = 0;
            cboXe.SelectedIndex = 0;
            cboTaiXe.SelectedIndex = 0;
            cboTrangThai.SelectedIndex = 0;
            CapNhatSoGheTheoXe();

            BatTatNhapLieu(true);
            cboTuyen.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvChuyen.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn chuyến xe cần sửa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _kieuThaoTac = KieuThaoTac.Sua;
            _chuyenDangChon = dgvChuyen.CurrentRow.DataBoundItem as ChuyenXe;
            HienThiChiTiet(_chuyenDangChon);
            BatTatNhapLieu(true);
            txtGiaVe.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            var chuyen = dgvChuyen.CurrentRow != null
                ? dgvChuyen.CurrentRow.DataBoundItem as ChuyenXe
                : null;

            if (chuyen == null)
            {
                MessageBox.Show("Vui lòng chọn chuyến xe cần xóa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (chuyen.TrangThai != "Đang mở bán" && chuyen.TrangThai != "Hủy chuyến")
            {
                MessageBox.Show("Chỉ được xóa chuyến đang mở bán hoặc đã hủy.",
                    "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var traLoi = MessageBox.Show("Bạn có chắc muốn xóa chuyến " + chuyen.MaChuyen + "?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (traLoi != DialogResult.Yes)
            {
                return;
            }

            if (DataService.CoCsdl)
            {
                try
                {
                    ChuyenXeRepository.Xoa(chuyen.MaChuyen);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Không xóa được chuyến " + chuyen.MaChuyen + ".\r\n" +
                        "Chuyến có thể đã có vé hoặc lệnh xuất bến tham chiếu tới.\r\n\r\n" +
                        ex.Message,
                        "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                TaiLaiDuLieu();
                return;
            }

            _tatCaChuyen.Remove(chuyen);
            LocDuLieu();
            ChuyenSangCheDoXem();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!KiemTraNhapLieu())
            {
                return;
            }

            var tuyen = cboTuyen.SelectedItem as TuyenXe;
            var xe = cboXe.SelectedItem as XeKhach;
            var taiXe = cboTaiXe.SelectedItem as NhanVien;
            var giaVe = decimal.Parse(txtGiaVe.Text.Trim());

            var chuyen = _kieuThaoTac == KieuThaoTac.Sua && _chuyenDangChon != null
                ? _chuyenDangChon
                : new ChuyenXe { MaChuyen = txtMaChuyen.Text.Trim() };

            chuyen.MaTuyen = tuyen != null ? tuyen.MaTuyen : chuyen.MaTuyen;
            chuyen.TenTuyen = tuyen != null ? tuyen.TenTuyen : chuyen.TenTuyen;
            chuyen.BienSoXe = xe != null ? xe.BienSoXe : chuyen.BienSoXe;
            chuyen.MaTaiXe = taiXe != null ? taiXe.MaNV : chuyen.MaTaiXe;
            chuyen.TenTaiXe = taiXe != null ? taiXe.HoTen : chuyen.TenTaiXe;
            chuyen.KhoiHanh = dtpKhoiHanh.Value;
            chuyen.DenDuKien = dtpKhoiHanh.Value.AddHours(tuyen != null ? tuyen.ThoiGianChayChuan : 4);
            chuyen.GiaVe = giaVe;
            // Số ghế lấy theo xe khách đã chọn (bảng XEKHACH.TongSoGhe).
            chuyen.SoGhe = xe != null && xe.TongSoGhe > 0 ? xe.TongSoGhe : (int)numSoGhe.Value;
            chuyen.GheDaBan = _kieuThaoTac == KieuThaoTac.Sua ? chuyen.GheDaBan : 0;
            chuyen.TrangThai = cboTrangThai.SelectedItem as string ?? "Đang mở bán";

            if (DataService.CoCsdl)
            {
                try
                {
                    if (_kieuThaoTac == KieuThaoTac.Them)
                    {
                        ChuyenXeRepository.Them(chuyen);
                    }
                    else
                    {
                        ChuyenXeRepository.Sua(chuyen);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không lưu được chuyến xe vào CSDL:\r\n" + ex.Message,
                        "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else if (_kieuThaoTac == KieuThaoTac.Them)
            {
                _tatCaChuyen.Add(chuyen);
            }

            MessageBox.Show("Đã lưu chuyến xe " + chuyen.MaChuyen + ".", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (DataService.CoCsdl)
            {
                TaiLaiDuLieu();
            }
            else
            {
                ChuyenSangCheDoXem();
                LocDuLieu();
            }
        }

        /// <summary>
        /// Đọc lại danh sách chuyến từ CSDL sau khi thêm/sửa/xóa.
        /// </summary>
        private void TaiLaiDuLieu()
        {
            _tatCaChuyen.Clear();
            _tatCaChuyen.AddRange(DataService.LayDanhSachChuyen());
            LocDuLieu();
            ChuyenSangCheDoXem();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            ChuyenSangCheDoXem();
            LocDuLieu();
        }

        private bool KiemTraNhapLieu()
        {
            if (cboTuyen.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn tuyến xe.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboTuyen.Focus();
                return false;
            }

            if (cboXe.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn xe khách.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboXe.Focus();
                return false;
            }

            if (cboTaiXe.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn tài xế.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboTaiXe.Focus();
                return false;
            }

            decimal giaVe;
            if (!decimal.TryParse(txtGiaVe.Text.Trim(), out giaVe) || giaVe <= 0)
            {
                MessageBox.Show("Giá vé phải là số lớn hơn 0.", "Dữ liệu không hợp lệ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGiaVe.Focus();
                return false;
            }

            if (cboTrangThai.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn trạng thái chuyến.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboTrangThai.Focus();
                return false;
            }

            return true;
        }

        private void ChuyenSangCheDoXem()
        {
            _kieuThaoTac = KieuThaoTac.Xem;
            BatTatNhapLieu(false);

            _chuyenDangChon = dgvChuyen.CurrentRow != null
                ? dgvChuyen.CurrentRow.DataBoundItem as ChuyenXe
                : null;
            HienThiChiTiet(_chuyenDangChon);
        }

        private void BatTatNhapLieu(bool choPhepNhap)
        {
            cboTuyen.Enabled = choPhepNhap;
            cboXe.Enabled = choPhepNhap;
            cboTaiXe.Enabled = choPhepNhap;
            dtpKhoiHanh.Enabled = choPhepNhap;
            txtGiaVe.Enabled = choPhepNhap;
            // Số ghế do xe khách quy định (XEKHACH.TongSoGhe) khi có CSDL.
            numSoGhe.Enabled = choPhepNhap && !DataService.CoCsdl;
            cboTrangThai.Enabled = choPhepNhap;

            btnThem.Enabled = !choPhepNhap;
            btnSua.Enabled = !choPhepNhap;
            btnXoa.Enabled = !choPhepNhap;
            btnLuu.Enabled = choPhepNhap;
            btnHuy.Enabled = choPhepNhap;

            // Tô màu nút theo trạng thái để người dùng dễ nhận biết nút nào đang dùng được.
            var mauMo = Color.FromArgb(241, 245, 249);
            var chuMo = Color.FromArgb(148, 163, 184);

            btnThem.BackColor = choPhepNhap ? mauMo : Color.FromArgb(37, 99, 235);
            btnThem.ForeColor = choPhepNhap ? chuMo : Color.White;

            btnSua.BackColor = Color.White;
            btnSua.ForeColor = choPhepNhap ? chuMo : Color.FromArgb(71, 85, 105);

            btnXoa.BackColor = Color.White;
            btnXoa.ForeColor = choPhepNhap ? chuMo : Color.FromArgb(220, 38, 38);
            btnXoa.FlatAppearance.BorderColor = choPhepNhap
                ? Color.FromArgb(226, 232, 240)
                : Color.FromArgb(220, 38, 38);

            btnLuu.BackColor = choPhepNhap ? Color.FromArgb(22, 163, 74) : mauMo;
            btnLuu.ForeColor = choPhepNhap ? Color.White : chuMo;

            btnHuy.BackColor = Color.White;
            btnHuy.ForeColor = choPhepNhap ? Color.FromArgb(71, 85, 105) : chuMo;

            dgvChuyen.Enabled = !choPhepNhap;
        }

        private string SinhMaChuyenMoi()
        {
            var soLonNhat = 0;
            foreach (var chuyen in _tatCaChuyen)
            {
                int so;
                if (chuyen.MaChuyen.StartsWith("CX") && int.TryParse(chuyen.MaChuyen.Substring(2), out so))
                {
                    soLonNhat = Math.Max(soLonNhat, so);
                }
            }

            return "CX" + (soLonNhat + 1).ToString("D6");
        }
    }
}
