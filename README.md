# Quản lý bến xe khách — Nhóm 12 (24DATA1)

Đồ án môn **Lập trình Windows** — Khoa CNTT, HUTECH.

Phần mềm WinForms (C#, .NET Framework 4.8) quản lý bến xe khách. Hiện đã xong **4 màn hình**:
Đăng nhập, Form chính, Bán vé / Đặt vé, Quản lý chuyến xe.

- **Đăng nhập** kiểm tra tài khoản trong bảng `TAIKHOAN` trên SQL Server, dùng truy vấn
  tham số hóa để chống **SQL Injection**, mật khẩu lưu dạng băm SHA-256.
- **Bán vé**, **Quản lý chuyến xe**, **Form chính** đọc/ghi trực tiếp CSDL `QLBenXeKhach`
  (bán vé ghi `HANHKHACH` + `HOADON` + `CHITIETVE` trong transaction).
- Nếu máy chưa có SQL Server, ứng dụng tự quay về dữ liệu mẫu (`Models/MockData.cs`)
  để vẫn chạy được các form.

## Cách chạy

1. Cài **Visual Studio** có workload **.NET desktop development** (kèm .NET Framework 4.8 targeting pack).
2. Clone repo:
   ```bash
   git clone https://github.com/phamhoaiphia2-del/Nhom12_LTWin.git
   ```
3. Tạo CSDL (SQL Server Express): chạy `QuanLyBenXeKhach_FullScript.sql` bằng SSMS hoặc
   `sqlcmd -S ".\SQLEXPRESS" -E -C -b -i "QuanLyBenXeKhach_FullScript.sql" -f 65001`.
   Nếu dùng instance SQL khác, sửa chuỗi kết nối trong `QuanLyBenXeKhach/App.config`.
4. Mở `QuanLyBenXeKhach.sln` bằng Visual Studio → chọn `Debug | Any CPU` → nhấn **F5**.

Tài khoản (mật khẩu `123456` cho cả 3):

| Tên đăng nhập | Vai trò |
|---|---|
| `admin` | Quản trị |
| `banve` | Bán vé (`NV00006`) |
| `dieudo` | Điều độ (`NV00008`) |

> Khi không kết nối được CSDL, chỉ đăng nhập được bằng tài khoản demo `admin` / `banve`.

## Cấu trúc

```
QuanLyBenXeKhach.sln
QuanLyBenXeKhach_FullScript.sql     # Script tạo CSDL QLBenXeKhach (10 bảng, ≤10 dòng/bảng)
QuanLyBenXeKhach/                   # Project WinForms (.NET Framework 4.8)
├─ Forms/                           # frmDangNhap, frmMain, frmBanVe, frmQuanLyChuyenXe
├─ Data/                            # Db, TaiKhoanRepository, ChuyenXeRepository, BanVeRepository, DataService
├─ Models/                          # Entities.cs, MockData.cs (dữ liệu mẫu dự phòng)
├─ Program.cs, Session.cs, app.manifest, App.config
└─ HUONG_DAN.md                     # Hướng dẫn chi tiết + mô tả kết nối CSDL & chống SQL Injection
BieuDoUseCase/                      # Biểu đồ use case tổng quát (PlantUML + PNG + SVG)
```

## Ghi chú

- Không commit thư mục `bin/`, `obj/`, `.vs/` (đã có `.gitignore`).
- Mỗi form gồm cặp file `.cs` (xử lý) và `.Designer.cs` (giao diện) nên mở được bằng **WinForms Designer** của Visual Studio.
- Chi tiết kết nối CSDL, tài khoản và cách chống SQL Injection: xem mục 4 trong `QuanLyBenXeKhach/HUONG_DAN.md`.
