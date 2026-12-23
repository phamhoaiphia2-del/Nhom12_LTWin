# PHÂN TÍCH BIỂU ĐỒ USE CASE
## Hệ thống Quản lý Bến xe khách — Nhóm 12 (24DATA1)

Tài liệu được xây dựng theo **Bài thực hành 01 – Xây dựng biểu đồ Use Case**
(ThS. Dương Thành Phết, Khoa CNTT – HUTECH), áp dụng đúng 3 bước:

| Bước | Nội dung | Kết quả |
|---|---|---|
| 1 | Tìm các Actor | Mục 1 |
| 2 | Tìm các Use case | Mục 2 |
| 3 | Xác định các quan hệ | Mục 3 |

---

## 1. BƯỚC 1 — XÁC ĐỊNH ACTOR

Trả lời 2 câu hỏi: *Ai sử dụng hệ thống?* và *Hệ thống nào tương tác với hệ thống này?*

| # | Actor | Loại | Vai trò trong hệ thống | Cơ sở dữ liệu liên quan |
|---|---|---|---|---|
| 1 | **Khách hàng** | Actor chính | Tra cứu chuyến, đặt vé, yêu cầu hủy vé | `HANHKHACH` |
| 2 | **Nhân viên bến xe** | Actor trừu tượng (lớp cha) | Gom các quyền chung của nhân viên | `NHANVIEN` |
| 3 | **Nhân viên bán vé** | Kế thừa từ *Nhân viên bến xe* | Bán vé, đặt vé hộ khách, hủy vé, in vé | `HOADON`, `CHITIETVE` |
| 4 | **Điều độ viên** | Kế thừa từ *Nhân viên bến xe* | Lập lịch chuyến, phân công xe – tài xế, lập lệnh xuất bến | `CHUYENXE`, `LENHXUATBEN` |
| 5 | **Tài xế** | Kế thừa từ *Nhân viên bến xe* | Nhận lệnh xuất bến, báo sự cố chuyến | `NHANVIEN.VaiTro`, `LENHXUATBEN` |
| 6 | **Quản trị hệ thống** | Kế thừa từ *Nhân viên bến xe* | Toàn quyền như nhân viên + quản lý người dùng, phân quyền | `NHANVIEN.VaiTro` |
| 7 | **Cổng thanh toán** | Actor phụ (hệ thống ngoài) | Xử lý giao dịch chuyển khoản / ví điện tử | `HOADON.HinhThucThanhToan` |

> **Ghi chú thiết kế:** *Quản trị hệ thống* kế thừa *Nhân viên bến xe* (giống mô hình
> `QuanTri` kế thừa `ThuThu` trong Lab01) nên có thể thực hiện **mọi** use case của
> nhân viên, đồng thời có thêm use case riêng là quản lý tài khoản – phân quyền.

---

## 2. BƯỚC 2 — XÁC ĐỊNH USE CASE

### 2.1. Use case mức tổng quát (15 use case)

| Mã | Use case | Actor sử dụng | Bảng dữ liệu |
|---|---|---|---|
| UC01 | Đăng nhập | Tất cả nhân viên | *(xem ghi chú cuối tài liệu)* |
| UC02 | Tra cứu chuyến xe | Khách hàng | `TUYENXE`, `CHUYENXE` |
| UC03 | Đặt vé xe | Khách hàng, Nhân viên bán vé | `HOADON`, `CHITIETVE` |
| UC04 | Bán vé tại bến | Nhân viên bán vé | `HOADON`, `CHITIETVE` |
| UC05 | Thanh toán | Khách hàng, Nhân viên bán vé, Cổng thanh toán | `HOADON.HinhThucThanhToan`, `TrangThaiThanhToan` |
| UC06 | Hủy vé và hoàn tiền | Khách hàng, Nhân viên bán vé | `CHITIETVE`, `PHIEUHOANVE` |
| UC07 | In vé | Nhân viên bán vé | `CHITIETVE` |
| UC08 | Quản lý chuyến xe | Điều độ viên | `CHUYENXE` |
| UC09 | Lập lệnh xuất bến | Điều độ viên, Tài xế | `LENHXUATBEN` |
| UC10 | Quản lý tuyến xe | Quản trị hệ thống | `TUYENXE` |
| UC11 | Quản lý xe khách | Quản trị hệ thống | `XEKHACH` |
| UC12 | Quản lý nhân viên | Quản trị hệ thống | `NHANVIEN` |
| UC13 | Quản lý khách hàng | Quản trị hệ thống | `HANHKHACH` |
| UC14 | Thống kê – báo cáo | Quản trị hệ thống | Tổng hợp 9 bảng |
| UC15 | Quản lý tài khoản và phân quyền | Quản trị hệ thống | `NHANVIEN.VaiTro` |

### 2.2. Use case phân rã

**a) Nhóm Bán vé – Đặt vé – Hủy vé** (`02_PhanRa_BanVe`)

| Use case con | Quan hệ với use case cha | Dữ liệu |
|---|---|---|
| Kiểm tra chỗ trống | `<<include>>` của *Đặt vé xe* | `CHITIETVE.MaViTriGhe`, `MaChuyen` |
| Chọn chuyến và vị trí ghế | `<<include>>` của *Đặt vé xe*, *Lập hóa đơn* | `CHUYENXE`, `CHITIETVE` |
| Lập hóa đơn | `<<include>>` của *Bán vé tại bến* | `HOADON` |
| Tính tiền và giảm giá VIP | `<<include>>` của *Đặt vé*, *Lập hóa đơn* | `HANHKHACH.PhanHangKhachHang` |
| Thanh toán | `<<include>>` của *Đặt vé xe* | `HOADON.HinhThucThanhToan` |
| In vé | `<<extend>>` của *Bán vé tại bến* (bán xong mới in, không in cũng được) | `CHITIETVE` |
| Tính phí hủy vé | `<<include>>` của *Hủy vé và hoàn tiền* | `PHIEUHOANVE.PhiPhatHuyVe` |
| Hoàn tiền cho khách | `<<include>>` của *Hủy vé và hoàn tiền* | `PHIEUHOANVE.SoTienHoanLai` |

**b) Nhóm Quản lý chuyến xe** (`PhanRa/03_PhanRa_LapLichChuyen`)

`Quản lý chuyến xe` **include**: Chọn tuyến xe, Chọn xe khách, Phân công tài xế,
Ấn định giờ khởi hành, Tính giá vé áp dụng, Kiểm tra trùng lịch xe, Lưu chuyến xe.
Trong đó:
- `Chọn xe khách` **include** `Kiểm tra hạn đăng kiểm` → `XEKHACH.HanDangKiem`
- `Phân công tài xế` **include** `Kiểm tra hạn bằng lái` → `NHANVIEN.NgayHetHanBang`

**c) Nhóm Lập lệnh xuất bến** (`04_PhanRa_LenhXuatBen`)

`Lập lệnh xuất bến` **include**: Chọn chuyến xe, Kiểm tra danh sách vé hợp lệ,
Ghi nhận số khách thực tế, Xác nhận xuất bến, In lệnh xuất bến.
`Ghi nhận sự cố chuyến` **extend** `Lập lệnh xuất bến` (chỉ xảy ra khi có sự cố →
`CHUYENXE.TrangThaiChuyen = N'Hủy chuyến'`).

---

## 3. BƯỚC 3 — XÁC ĐỊNH CÁC QUAN HỆ

| Kiểu quan hệ | Cặp đối tượng | Ý nghĩa |
|---|---|---|
| **Generalization** (Actor–Actor) | `Nhân viên bán vé`, `Điều độ viên`, `Tài xế`, `Quản trị hệ thống` → `Nhân viên bến xe` | Kế thừa quyền của actor cha |
| **Association** | Khách hàng → Tra cứu chuyến, Đặt vé, Hủy vé | Actor trực tiếp dùng use case |
| **Association** | Nhân viên bán vé → Đăng nhập, Đặt vé, Bán vé tại bến, Hủy vé, In vé | Actor trực tiếp dùng use case |
| **Association** | Điều độ viên → Quản lý chuyến xe, Lập lệnh xuất bến | Actor trực tiếp dùng use case |
| **Association** | Tài xế → Lập lệnh xuất bến | Actor trực tiếp dùng use case |
| **Association** | Quản trị hệ thống → Đăng nhập + 6 use case quản trị | Actor trực tiếp dùng use case |
| **Association** | Cổng thanh toán → Thanh toán | Hệ thống ngoài tham gia xử lý |
| **Include** | Đặt vé xe → Tra cứu chuyến xe | **Bắt buộc**: muốn đặt vé phải tra cứu chuyến |
| **Include** | Đặt vé xe → Thanh toán | **Bắt buộc**: đặt vé xong phải trả tiền |
| **Include** | Bán vé tại bến → Thanh toán | **Bắt buộc**: bán vé tại quầy luôn thu tiền |
| **Extend** | In vé → Bán vé tại bến | **Tùy chọn**: bán xong mới in, khách không lấy vé giấy vẫn xong giao dịch |
| **Extend** | Ghi nhận sự cố chuyến → Lập lệnh xuất bến | **Tùy chọn**: chỉ xảy ra khi có sự cố |
| **Include** | *các use case con* → *use case cha* trong 3 sơ đồ phân rã | Module hóa chi tiết |

> **Vì sao *Đăng nhập* KHÔNG phải `<<include>>` của mọi use case?**
>
> - `<<include>>` nghĩa là hành vi **bắt buộc, luôn được thực hiện** như một phần của
>   use case gốc. Nếu *Bán vé tại bến* include *Đăng nhập* thì mỗi lần bán một vé,
>   hệ thống lại chạy lại toàn bộ luồng đăng nhập — không đúng nghiệp vụ.
> - Đăng nhập là **điều kiện tiên quyết** (precondition) của các use case nghiệp vụ,
>   nên được vẽ thành **một use case riêng**, có actor sử dụng trực tiếp.
> - Cách vẽ cũ (9 mũi tên `<<include>>` cùng trỏ về *Đăng nhập*) vừa sai bản chất
>   vừa làm biểu đồ rối, khó đọc.
>
> Trong biểu đồ hiện tại, *Đăng nhập* nối trực tiếp với 2 actor đại diện là
> **Nhân viên bán vé** và **Quản trị hệ thống** (để biểu đồ gọn, không kéo 4 mũi tên
> từ 4 actor nhân viên); với các use case nghiệp vụ khác, đăng nhập được hiểu là
> **tiền điều kiện**.

> **Vì sao *Quản lý tài khoản và phân quyền* KHÔNG phải `<<extend>>` của *Quản lý nhân viên*?**
>
> - `<<extend>>` chỉ dùng khi phần mở rộng là hành vi **tùy chọn nằm bên trong**
>   luồng của use case gốc (như *In vé* là bước tùy chọn ngay sau khi *Bán vé tại bến*).
> - *Quản lý tài khoản và phân quyền* là **chức năng độc lập**: Quản trị viên mở
>   riêng màn hình để tạo tài khoản, đổi quyền, khóa tài khoản — không phải một bước
>   tùy chọn của việc thêm/sửa nhân viên.
> - Vì vậy đây là use case độc lập, có **association** trực tiếp với *Quản trị hệ thống*.

---

## 4. DANH SÁCH FILE BIỂU ĐỒ

**File dùng để nộp (biểu đồ use case tổng quát duy nhất):**

| File | Nội dung |
|---|---|
| `BieuDoUseCase_TongQuat.png` | Biểu đồ use case tổng quát — 7 actor, 15 use case, khung hệ thống |
| `BieuDoUseCase_TongQuat.svg` | Bản vector, chèn vào báo cáo Word không vỡ nét |
| `BieuDoUseCase_TongQuat.puml` | Mã nguồn để chỉnh sửa / vẽ lại |

**Thư mục `PhanRa/` — tài liệu tham khảo thêm (không bắt buộc nộp):**

| File | Nội dung |
|---|---|
| `02_PhanRa_BanVe.*` | Phân rã nhóm **Bán vé – Đặt vé – Hủy vé** |
| `03_PhanRa_LapLichChuyen.*` | Phân rã **Quản lý chuyến xe** |
| `04_PhanRa_LenhXuatBen.*` | Phân rã **Lập lệnh xuất bến** |

- File `.svg` dùng để chèn vào báo cáo Word (không bị vỡ nét khi phóng to).
- File `.puml` là mã nguồn: sửa lại bằng **StarUML** (import), extension
  *PlantUML* trên VS Code, hoặc dán vào <https://www.plantuml.com/plantuml>.
- Vẽ lại sau khi sửa:
  ```
  java -jar plantuml.jar -charset UTF-8 -tpng *.puml
  ```

---

## 5. KỊCH BẢN USE CASE (mẫu theo Lab01)

### 5.1. Kịch bản *Đặt vé xe*

| | |
|---|---|
| **Tên use case** | Đặt vé xe |
| **Tên Actor** | Nhân viên bán vé (hoặc Khách hàng) |
| **Mức** | 1 |
| **Tiền điều kiện** | Nhân viên đã đăng nhập hệ thống |
| **Đảm bảo tối thiểu** | Không tạo vé trùng ghế trên cùng chuyến |
| **Đảm bảo thành công** | Hóa đơn và vé được ghi nhận, ghế bị chiếm |
| **Kích hoạt** | Actor yêu cầu chức năng đặt vé |

| Hành động của Actor | Phản ứng của hệ thống |
|---|---|
| 1. Nhập điểm đi, điểm đến, ngày khởi hành | 1.1. Hệ thống lấy danh sách `TUYENXE` phù hợp<br>1.2. Hiển thị các `CHUYENXE` đang mở bán |
| 2. Chọn chuyến xe | 2.1. Hệ thống kiểm tra chỗ trống (`CHITIETVE` theo `MaChuyen`)<br>2.2. Hiển thị sơ đồ ghế còn trống |
| 3. Chọn vị trí ghế | 3.1. Hệ thống đánh dấu ghế đang chọn |
| 4. Nhập thông tin khách hàng | 4.1. Nếu khách đã có → lấy `HANHKHACH`; nếu chưa → tạo mới<br>4.2. Hệ thống tính tiền, áp giảm giá nếu `PhanHangKhachHang = N'VIP'` |
| 5. Chọn hình thức thanh toán | 5.1. Sinh `HOADON` (`MaDatVe`), `CHITIETVE` (`MaVe`)<br>5.2. Cập nhật `TongTien`, `TrangThaiThanhToan` |
| 6. Yêu cầu in vé | 6.1. Hệ thống in vé |

**Luồng phụ 1** – Ghế đã bị người khác đặt: tại bước 3.1, hệ thống thông báo
*"Ghế đã có người đặt"*, quay lại bước 2.

**Luồng phụ 2** – Thanh toán chuyển khoản/ví điện tử: tại bước 5, hệ thống gọi
Actor **Cổng thanh toán**; nếu giao dịch thất bại → `TrangThaiThanhToan` =
`N'Chờ thanh toán'`.

### 5.2. Kịch bản *Quản lý chuyến xe* (lập lịch chuyến)

| | |
|---|---|
| **Tên use case** | Quản lý chuyến xe |
| **Tên Actor** | Điều độ viên |
| **Mức** | 1 |
| **Tiền điều kiện** | Điều độ viên đã đăng nhập |
| **Đảm bảo thành công** | Một dòng `CHUYENXE` mới được tạo với trạng thái `Đang mở bán` |
| **Kích hoạt** | Điều độ viên yêu cầu lập chuyến mới |

| Hành động của Actor | Phản ứng của hệ thống |
|---|---|
| 1. Yêu cầu chức năng lập chuyến | 1.1. Hệ thống lấy danh sách `TUYENXE`, `XEKHACH`, tài xế (`VaiTro = N'Tài xế'`) |
| 2. Chọn tuyến xe | 2.1. Hệ thống hiển thị cự ly, thời gian chạy chuẩn, giá vé niêm yết |
| 3. Chọn xe khách | 3.1. Hệ thống kiểm tra `HanDangKiem >= ngày khởi hành` |
| 4. Chọn tài xế | 4.1. Hệ thống kiểm tra `NgayHetHanBang >= ngày khởi hành` |
| 5. Nhập giờ khởi hành, giá vé áp dụng | 5.1. Hệ thống kiểm tra trùng lịch của xe và tài xế<br>5.2. Kiểm tra `ThoiGianDenDuKien > ThoiGianKhoiHanh` |
| 6. Yêu cầu lưu | 6.1. Sinh `MaChuyen`, lưu `CHUYENXE` |

**Luồng phụ 1** – Xe hết hạn đăng kiểm: tại bước 3.1, hệ thống từ chối và yêu cầu
chọn xe khác.

**Luồng phụ 2** – Tài xế hết hạn bằng lái: tại bước 4.1, hệ thống từ chối và yêu
cầu chọn tài xế khác.

### 5.3. Kịch bản *Lập lệnh xuất bến*

| | |
|---|---|
| **Tên use case** | Lập lệnh xuất bến |
| **Tên Actor** | Điều độ viên, Tài xế |
| **Mức** | 2 |
| **Tiền điều kiện** | Chuyến xe ở trạng thái `Đang mở bán` |
| **Kích hoạt** | Đến giờ khởi hành, điều độ viên yêu cầu lập lệnh |

| Hành động của Actor | Phản ứng của hệ thống |
|---|---|
| 1. Chọn chuyến xe | 1.1. Hệ thống hiển thị tuyến, xe, tài xế của chuyến |
| 2. Yêu cầu kiểm tra danh sách khách | 2.1. Hệ thống đếm vé có `TrangThaiVe = N'Hợp lệ'` |
| 3. Ghi nhận số khách thực tế | 3.1. Hệ thống đối chiếu với `XEKHACH.TongSoGhe` |
| 4. Xác nhận xuất bến | 4.1. Sinh `SoLenh`, lưu `LENHXUATBEN`<br>4.2. Cập nhật `CHUYENXE.TrangThaiChuyen = N'Đã xuất bến'` |
| 5. Yêu cầu in lệnh | 5.1. Hệ thống in lệnh xuất bến |

**Luồng phụ (extend)** – *Ghi nhận sự cố chuyến*: nếu có sự cố, điều độ viên ghi
nhận nguyên nhân và hệ thống chuyển `TrangThaiChuyen = N'Hủy chuyến'`.

---

## 6. GHI CHÚ VỀ SỰ KHỚP GIỮA USE CASE VÀ CSDL

1. **Bảng tài khoản:** ban đầu CSDL chưa có bảng lưu tài khoản đăng nhập; hiện đã bổ sung
   `TAIKHOAN` vào `QuanLyBenXeKhach_FullScript.sql` để phục vụ use case **UC01 – Đăng nhập**:

   ```sql
   CREATE TABLE TAIKHOAN (
       TenDangNhap VARCHAR(50) PRIMARY KEY,
       MatKhauHash CHAR(64) NOT NULL,             -- băm SHA-256, không lưu mật khẩu gốc
       MaNV        VARCHAR(10) NULL FOREIGN KEY REFERENCES NHANVIEN(MaNV),
       VaiTro      NVARCHAR(30) NOT NULL
           CONSTRAINT CK_TaiKhoan_VaiTro
           CHECK (VaiTro IN (N'Quản trị', N'Bán vé', N'Điều độ')),
       TrangThai   NVARCHAR(20) NOT NULL DEFAULT N'Hoạt động'
           CONSTRAINT CK_TaiKhoan_TrangThai
           CHECK (TrangThai IN (N'Hoạt động', N'Bị khóa'))
   );
   ```

   Ứng dụng kiểm tra đăng nhập bằng truy vấn tham số hóa trên bảng này (xem
   `Data/TaiKhoanRepository.cs`), không nối chuỗi SQL để tránh SQL Injection.

2. **`MaViTriGhe` chưa được ràng buộc duy nhất theo chuyến:** use case *Kiểm tra
   chỗ trống* cần đảm bảo một ghế trên một chuyến chỉ bán 1 lần. Nên thêm:

   ```sql
   ALTER TABLE CHITIETVE
       ADD CONSTRAINT UQ_ChiTietVe_Ghe UNIQUE (MaChuyen, MaViTriGhe);
   ```

3. **`LENHXUATBEN` chưa ràng buộc trạng thái chuyến:** use case *Lập lệnh xuất bến*
   chỉ nên lập cho chuyến `Đang mở bán`. Có thể kiểm tra bằng trigger hoặc xử lý
   ở tầng ứng dụng.
