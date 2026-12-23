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
   | `dieudo` | `123456` | Điều độ |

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
├─ App.config                    # Chuỗi kết nối SQL Server (connectionStrings)
├─ app.manifest                 # Khai báo Windows 10/11, DPI aware
├─ Program.cs                   # Mở form đăng nhập trước, thành công mới mở form chính
├─ Session.cs                   # Lưu người dùng đang đăng nhập (kèm MaNV)
├─ Data/                        # Tầng truy cập CSDL (ADO.NET, tham số hóa)
│  ├─ Db.cs                     # Mở kết nối SqlConnection theo App.config
│  ├─ TaiKhoanRepository.cs     # Đăng nhập từ bảng TAIKHOAN (chống SQL Injection)
│  ├─ ChuyenXeRepository.cs     # Đọc/ghi CHUYENXE, TUYENXE, XEKHACH, NHANVIEN
│  ├─ BanVeRepository.cs        # Đọc ghế đã bán + bán vé (transaction)
│  └─ DataService.cs            # Cổng dữ liệu, tự quay về MockData nếu không có CSDL
├─ Models/
│  ├─ Entities.cs               # ChuyenXe, VeXe, TuyenXe, NhanVien, XeKhach
│  └─ MockData.cs               # Dữ liệu mẫu dự phòng (khi không kết nối được SQL)
├─ Properties/AssemblyInfo.cs
└─ Forms/                       # Mỗi form gồm .cs (xử lý) + .Designer.cs (giao diện)
```

## 4. Kết nối SQL Server (nhiệm vụ tuần 4)

### 4.1. Chuẩn bị CSDL

Chạy `QuanLyBenXeKhach_FullScript.sql` (ở thư mục gốc repo) trên SQL Server để tạo database
`QLBenXeKhach` gồm 10 bảng (có thêm bảng `TAIKHOAN`), mỗi bảng tối đa 10 dòng dữ liệu mẫu:

```powershell
sqlcmd -S ".\SQLEXPRESS" -E -C -b -i "QuanLyBenXeKhach_FullScript.sql" -f 65001
```

Chuỗi kết nối đặt trong `App.config` (có thể sửa nếu máy dùng instance SQL khác):

```xml
<connectionStrings>
  <add name="QLBenXeKhach"
       connectionString="Server=.\SQLEXPRESS;Database=QLBenXeKhach;Integrated Security=True;TrustServerCertificate=True;"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

> Nếu không kết nối được SQL Server, ứng dụng tự động quay về dữ liệu mẫu
> (`Models/MockData.cs`) và hiện cảnh báo — nhờ vậy người clone repo vẫn mở được các form.
> Khi đó chỉ đăng nhập được bằng tài khoản demo `admin` / `banve` (mật khẩu `123456`).

### 4.2. Tài khoản đăng nhập (bảng `TAIKHOAN`)

| Tên đăng nhập | Mật khẩu | Vai trò | Ghi chú |
|---|---|---|---|
| `admin` | `123456` | Quản trị | Không gắn nhân viên (`MaNV = NULL`) |
| `banve` | `123456` | Bán vé | Gắn `NV00006` – Huỳnh Ngọc Linh |
| `dieudo` | `123456` | Điều độ | Gắn `NV00008` – Vũ Hữu Kiên |

Mật khẩu **không lưu dạng gốc** mà lưu băm SHA-256 (`MatKhauHash CHAR(64)`), sinh bằng
`HASHBYTES('SHA2_256', N'...')` trong script (hàm này băm theo UTF-16LE, khớp với
`Encoding.Unicode` trong C#).

### 4.3. Các chức năng đã tương tác CSDL (mục 2 – tuần 4)

| Chức năng | Form | Bảng tác động | Thao tác |
|---|---|---|---|
| Đăng nhập | `frmDangNhap` | `TAIKHOAN` + `NHANVIEN` | `SELECT` có tham số (`Data/TaiKhoanRepository.cs`) |
| Thống kê + chuyến sắp khởi hành | `frmMain` | `CHUYENXE`, `TUYENXE`, `XEKHACH`, `NHANVIEN`, `CHITIETVE` | `SELECT` |
| Bán vé / đặt vé | `frmBanVe` | `HANHKHACH`, `HOADON`, `CHITIETVE` | `SELECT` ghế đã bán; `INSERT` khách + hóa đơn + vé trong **transaction** |
| Quản lý chuyến xe | `frmQuanLyChuyenXe` | `CHUYENXE` (join `TUYENXE`, `XEKHACH`, `NHANVIEN`) | `SELECT`, `INSERT`, `UPDATE`, `DELETE` |

Ghi chú:
- Sơ đồ ghế ở `frmBanVe` đánh dấu ghế đã bán theo đúng `CHITIETVE.MaViTriGhe`
  (với `TrangThaiVe = N'Hợp lệ'`).
- Số ghế của chuyến lấy theo `XEKHACH.TongSoGhe` nên ô "Số ghế" bị khóa khi đã có CSDL.
- Xóa chuyến đã có vé / lệnh xuất bến sẽ bị khóa ngoại chặn và ứng dụng báo lỗi thân thiện.
- Toàn bộ tầng CSDL nằm trong thư mục `Data/`.

### 4.4. Đăng nhập và chống SQL Injection (mục 3 – tuần 4)

Cách làm trong `Data/TaiKhoanRepository.cs`:

```csharp
const string sql = @"
SELECT tk.TenDangNhap, tk.VaiTro, tk.MaNV, ISNULL(nv.HoTen, N'Quản trị viên') AS HoTen
FROM TAIKHOAN tk
LEFT JOIN NHANVIEN nv ON nv.MaNV = tk.MaNV
WHERE tk.TenDangNhap = @TenDangNhap
  AND tk.MatKhauHash  = @MatKhauHash
  AND tk.TrangThai    = N'Hoạt động';";

lenh.Parameters.Add("@TenDangNhap", SqlDbType.VarChar, 50).Value = tenDangNhap;
lenh.Parameters.Add("@MatKhauHash", SqlDbType.Char, 64).Value = BamMatKhau(matKhau);
```

- Dùng **truy vấn tham số hóa** (`SqlParameter`), không nối chuỗi người dùng nhập vào SQL.
- Nếu nhập `admin' OR '1'='1` vào ô tên đăng nhập, toàn bộ chuỗi đó chỉ là **giá trị**
  của tham số `@TenDangNhap`, câu lệnh không bị đổi nghĩa → đăng nhập thất bại.
- Mật khẩu được băm SHA-256 trước khi so sánh, không lưu mật khẩu gốc trong CSDL.
- Mọi repository khác (`ChuyenXeRepository`, `BanVeRepository`) cũng dùng tham số hóa.

Có thể kiểm thử nhanh: nhập `admin` / `123456` → vào được; nhập `admin' OR '1'='1` /
`x' OR '1'='1` → báo "Tên đăng nhập hoặc mật khẩu không đúng.".

## 5. Quy ước giao diện

- Font: Segoe UI.
- Màu chủ đạo: `#1E3A8A` (xanh đậm), `#2563EB` (xanh), `#F59E0B` (cam nhấn).
- Nền: `#F1F5F9`; chữ: `#0F172A`; chữ phụ: `#64748B`.
- Trạng thái: xanh lá `#16A34A` (thành công), đỏ `#DC2626` (xóa / cảnh báo).
