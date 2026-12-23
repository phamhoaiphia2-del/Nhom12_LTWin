# BÁO CÁO NHIỆM VỤ TUẦN 4

Đồ án **Quản lý bến xe khách** — Nhóm 12, lớp 24DATA1, Khoa CNTT, HUTECH.

## Mục 2 — Thực hiện ít nhất 01 chức năng có tương tác CSDL

Đã nối ứng dụng với CSDL SQL Server **`QLBenXeKhach`** (`.\SQLEXPRESS`) và thực hiện
**4 chức năng** có đọc/ghi CSDL thật (vượt yêu cầu tối thiểu 01 chức năng):

| # | Chức năng | Form | File xử lý CSDL | Bảng / thao tác |
|---|---|---|---|---|
| 1 | Đăng nhập | `frmDangNhap` | `Data/TaiKhoanRepository.cs` | `TAIKHOAN` + `NHANVIEN` — `SELECT` có tham số |
| 2 | Thống kê & chuyến sắp khởi hành | `frmMain` | `Data/ChuyenXeRepository.cs` | `CHUYENXE`, `TUYENXE`, `XEKHACH`, `NHANVIEN`, `CHITIETVE` — `SELECT` |
| 3 | Bán vé / đặt vé | `frmBanVe` | `Data/BanVeRepository.cs` | `SELECT` ghế đã bán; `INSERT` `HANHKHACH` + `HOADON` + `CHITIETVE` trong **transaction** |
| 4 | Quản lý chuyến xe | `frmQuanLyChuyenXe` | `Data/ChuyenXeRepository.cs` | `CHUYENXE` — `SELECT`, `INSERT`, `UPDATE`, `DELETE` |

Điểm đáng chú ý:

- Sơ đồ ghế ở form Bán vé lấy đúng các ghế đã bán từ `CHITIETVE.MaViTriGhe`
  (điều kiện `TrangThaiVe = N'Hợp lệ'`).
- Bán vé ghi khách hàng mới (nếu số điện thoại chưa có), hóa đơn và từng vé trong cùng
  một transaction: lỗi giữa chừng sẽ rollback, không để dữ liệu rác.
- Số ghế của chuyến lấy theo `XEKHACH.TongSoGhe`.
- Xóa chuyến đã có vé/lệnh xuất bến bị khóa ngoại chặn → ứng dụng báo lỗi thân thiện.
- Chuỗi kết nối đặt ở `QuanLyBenXeKhach/App.config`; tầng CSDL nằm trong `QuanLyBenXeKhach/Data/`.
- Nếu máy không có SQL Server, ứng dụng tự quay về dữ liệu mẫu (`Models/MockData.cs`)
  để các form vẫn mở được.

## Mục 3 — Thực hiện chức năng đăng nhập, quan tâm SQL Injection

### Cách làm

- Bảng `TAIKHOAN` (đã thêm vào `QuanLyBenXeKhach_FullScript.sql`) gồm:
  `TenDangNhap`, `MatKhauHash`, `MaNV`, `VaiTro`, `TrangThai`.
- Mật khẩu **không lưu dạng gốc** mà lưu băm **SHA-256** (64 ký tự hex).
  Script sinh bằng `HASHBYTES('SHA2_256', N'...')`; C# băm bằng `Encoding.Unicode`
  để khớp đúng UTF-16LE với SQL Server.
- Truy vấn đăng nhập trong `Data/TaiKhoanRepository.cs` dùng **tham số hóa**:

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

- Không nối chuỗi người dùng nhập vào câu SQL. Chuỗi kiểu `admin' OR '1'='1` chỉ được
  truyền như **giá trị** của tham số `@TenDangNhap`, nên không làm thay đổi câu lệnh.
- Các repository khác (`ChuyenXeRepository`, `BanVeRepository`) cũng đều dùng tham số hóa.

### Tài khoản demo

| Tên đăng nhập | Mật khẩu | Vai trò |
|---|---|---|
| `admin` | `123456` | Quản trị |
| `banve` | `123456` | Bán vé (`NV00006`) |
| `dieudo` | `123456` | Điều độ (`NV00008`) |

### Kịch bản kiểm thử SQL Injection

| Nhập tên đăng nhập | Nhập mật khẩu | Kết quả mong đợi | Kết quả đã kiểm thử |
|---|---|---|---|
| `admin` | `123456` | Đăng nhập thành công | Thành công |
| `admin` | `sai` | Báo sai tên đăng nhập / mật khẩu | Báo lỗi |
| `admin' OR '1'='1` | `x' OR '1'='1` | Báo sai tên đăng nhập / mật khẩu (không bị qua mặt) | Báo lỗi |

## Cách chạy nhanh để demo

1. Chạy script CSDL:
   `sqlcmd -S ".\SQLEXPRESS" -E -C -b -i "QuanLyBenXeKhach_FullScript.sql" -f 65001`
2. Mở `QuanLyBenXeKhach.sln` bằng Visual Studio, nhấn **F5**.
3. Đăng nhập `admin` / `123456`.
4. Mở **Quản lý chuyến xe**: thêm / sửa / xóa một chuyến → kiểm tra lại trong SQL Server.
5. Mở **Bán vé**: chọn chuyến, chọn ghế trống, nhập họ tên + SĐT, thanh toán → kiểm tra
   `HOADON` và `CHITIETVE` có dòng mới; quay lại sơ đồ ghế thấy ghế vừa bán bị khóa.
6. Thử đăng nhập với `admin' OR '1'='1` để minh họa chống SQL Injection.
