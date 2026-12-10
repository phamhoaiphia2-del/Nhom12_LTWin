# HƯỚNG DẪN PHẦN MỀM QUẢN LÝ BẾN XE KHÁCH

Đồ án môn **Lập trình Windows** — Nhóm 12, lớp 24DATA1, khoa CNTT, HUTECH.

## 1. Cách mở và chạy

1. Mở file `QuanLyBenXeKhach.sln` bằng Visual Studio (2019 / 2022 / 2026 đều được).
2. Chọn cấu hình `Debug` — `Any CPU`, nhấn **F5** (hoặc Ctrl + F5).
3. Đăng nhập bằng một trong các tài khoản mẫu:

   | Tên đăng nhập | Mật khẩu | Vai trò |
   |---|---|---|
   | `admin` | `123456` | Quản trị |
   | `banve` | `123456` | Bán vé |

> Yêu cầu máy có **.NET Framework 4.8** (Windows 10/11 đã có sẵn).
> Có thể build bằng dòng lệnh: `msbuild QuanLyBenXeKhach.sln` hoặc `dotnet build QuanLyBenXeKhach.sln`.

## 2. Bốn màn hình đã hoàn thiện

| # | Form | File | Chức năng |
|---|------|------|-----------|
| 1 | Đăng nhập | `Forms/frmDangNhap.cs` | Kiểm tra tài khoản, hiện/ẩn mật khẩu, thông báo lỗi |
| 2 | Form chính | `Forms/frmMain.cs` | Menu, 4 thẻ thống kê, 6 nút chức năng nhanh, bảng chuyến sắp khởi hành, đồng hồ trạng thái |
| 3 | Bán vé / Đặt vé | `Forms/frmBanVe.cs` | Lọc tuyến — ngày — chuyến, sơ đồ ghế (trống / đã bán / đang chọn), thông tin khách, danh sách vé, giảm giá VIP, tổng tiền, thanh toán, in vé |
| 4 | Quản lý chuyến xe | `Forms/frmQuanLyChuyenXe.cs` | Tìm kiếm, lọc trạng thái, bảng danh sách, panel chi tiết, thêm / sửa / xóa / lưu / hủy có kiểm tra dữ liệu |

Các chức năng còn lại trong biểu đồ use case (tuyến xe, xe khách, nhân viên, khách hàng,
lệnh xuất bến, hoàn vé, báo cáo) đã có mục menu và sẽ hiện thông báo “đang được xây dựng”.

## 3. Cấu trúc thư mục

```
QuanLyBenXeKhach/
├─ QuanLyBenXeKhach.csproj      # Project .NET Framework 4.8 (mở được bằng VS Designer)
├─ QuanLyBenXeKhach.sln         # Solution (nằm ở thư mục cha D:\Nhom12_LTWin)
├─ app.manifest                 # Khai báo Windows 10/11, DPI aware
├─ Program.cs                   # Mở form đăng nhập trước, thành công mới mở form chính
├─ Session.cs                   # Lưu người dùng đang đăng nhập
├─ Models/
│  ├─ Entities.cs               # ChuyenXe, VeXe, TuyenXe (ánh xạ bảng CSDL)
│  └─ MockData.cs               # Dữ liệu mẫu, khớp 10 dòng trong script SQL
├─ Properties/AssemblyInfo.cs
└─ Forms/                       # Mỗi form gồm .cs (xử lý) + .Designer.cs (giao diện)
```

## 4. Dữ liệu và việc kết nối SQL Server sau này

Hiện phần mềm **chưa kết nối SQL Server**, toàn bộ dữ liệu lấy từ `Models/MockData.cs`
(10 chuyến, 10 tuyến, đúng theo script `QuanLyBenXeKhach_FullScript.sql`).

Khi cần nối CSDL, chỉ phải sửa những chỗ đã ghi `// TODO`:

| Vị trí | Việc cần làm |
|---|---|
| `frmDangNhap.btnDangNhap_Click` | `SELECT` từ bảng tài khoản / `NHANVIEN` để kiểm tra mật khẩu |
| `MockData.GetDanhSachChuyen()` | `SELECT CHUYENXE JOIN TUYENXE JOIN XEKHACH JOIN NHANVIEN` |
| `MockData.GetDanhSachTuyen()` | `SELECT * FROM TUYENXE` |
| `MockData.GetThongKe()` | `SELECT COUNT / SUM` trên `HOADON`, `CHITIETVE` |
| `frmBanVe.btnThanhToan_Click` | `INSERT HOADON` + `INSERT CHITIETVE`, cập nhật ghế đã bán |
| `frmQuanLyChuyenXe.btnLuu_Click`, `btnXoa_Click` | `INSERT / UPDATE / DELETE CHUYENXE` |

Gợi ý chuỗi kết nối:

```csharp
string conn = @"Data Source=.\SQLEXPRESS;Initial Catalog=QLBenXeKhach;Integrated Security=True";
```

## 5. Quy ước giao diện

- Font: Segoe UI.
- Màu chủ đạo: `#1E3A8A` (xanh đậm), `#2563EB` (xanh), `#F59E0B` (cam nhấn).
- Nền: `#F1F5F9`; chữ: `#0F172A`; chữ phụ: `#64748B`.
- Trạng thái: xanh lá `#16A34A` (thành công), đỏ `#DC2626` (xóa / cảnh báo).
