using System;

namespace QuanLyBenXeKhach.Models
{
    /// <summary>
    /// Một chuyến xe (ánh xạ bảng CHUYENXE + thông tin hiển thị từ TUYENXE, XEKHACH).
    /// Dữ liệu hiện đang lấy từ MockData, khi nối SQL Server sẽ đổ vào đây bằng SqlDataReader.
    /// </summary>
    public class ChuyenXe
    {
        public string MaChuyen { get; set; }
        public string MaTuyen { get; set; }
        public string TenTuyen { get; set; }
        public string BienSoXe { get; set; }
        public string MaTaiXe { get; set; }
        public string TenTaiXe { get; set; }
        public DateTime KhoiHanh { get; set; }
        public DateTime DenDuKien { get; set; }
        public decimal GiaVe { get; set; }
        public int SoGhe { get; set; }
        public int GheDaBan { get; set; }
        public string TrangThai { get; set; }

        public int GheTrong
        {
            get { return SoGhe - GheDaBan; }
        }

        public string GioKhoiHanh
        {
            get { return KhoiHanh.ToString("dd/MM/yyyy HH:mm"); }
        }
    }

    /// <summary>
    /// Một vé đã chọn trên form bán vé (ánh xạ bảng CHITIETVE).
    /// </summary>
    public class VeXe
    {
        public string MaVe { get; set; }
        public string MaChuyen { get; set; }
        public string ViTriGhe { get; set; }
        public decimal GiaVe { get; set; }
        public string DiemDon { get; set; }
        public string DiemTra { get; set; }
    }

    /// <summary>
    /// Một nhân viên (ánh xạ bảng NHANVIEN).
    /// </summary>
    public class NhanVien
    {
        public string MaNV { get; set; }
        public string HoTen { get; set; }
        public string VaiTro { get; set; }

        public override string ToString()
        {
            return HoTen;
        }
    }

    /// <summary>
    /// Một xe khách (ánh xạ bảng XEKHACH).
    /// </summary>
    public class XeKhach
    {
        public string BienSoXe { get; set; }
        public string TenLoaiXe { get; set; }
        public int TongSoGhe { get; set; }

        public override string ToString()
        {
            return BienSoXe;
        }
    }

    /// <summary>
    /// Một tuyến xe (ánh xạ bảng TUYENXE).
    /// </summary>
    public class TuyenXe
    {
        public string MaTuyen { get; set; }
        public string TenTuyen { get; set; }
        public string BenDi { get; set; }
        public string BenDen { get; set; }
        public int CuLy { get; set; }
        public double ThoiGianChayChuan { get; set; }
        public decimal GiaVeNiemYet { get; set; }

        public override string ToString()
        {
            return MaTuyen + " - " + TenTuyen;
        }
    }
}
