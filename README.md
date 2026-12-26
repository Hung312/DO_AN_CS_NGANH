# Ứng dụng quản lý cửa hàng bán máy tính

Ứng dụng Windows Forms viết bằng C# (.NET 10) kết nối SQL Server, dùng để quản lý hoạt động bán hàng tại cửa hàng máy tính: quản lý kho máy tính, khách hàng, đơn hàng, bảo hành, sửa chữa và thống kê doanh thu theo Quý/Năm.

## Thông tin đồ án

- **Đề tài:** Xây dựng ứng dụng quản lý cửa hàng bán máy tính 
- **Sinh viên thực hiện:** Nguyễn Trường Hưng
- **Lớp:** DA24TTA
- **Giảng viên hướng dẫn:** TS. Nguyễn Trần Diễm Hạnh
- **Repository:** [Hung312/DO_AN_CS_NGANH](https://github.com/Hung312/DO_AN_CS_NGANH)

**Đồ án được làm trong 7 tuần theo tiến độ sau:**

| Tuần | Thời gian (2026) | Giai đoạn | Công việc chính | Kết quả |
| :---: | :---: | :--- | :--- | :--- |
| 1 | 12/10 – 18/10 | Phân tích yêu cầu | Đọc mô tả đề tài, tìm hiểu quy trình bán hàng & kế toán, đề xuất thêm 2 chức năng (nhân viên, nhập sản phẩm). | Đặc tả yêu cầu, sơ đồ FHD và Use Case. |
| 2 | 19/10 – 25/10 | Thiết kế CSDL | Vẽ ERD, chuẩn hóa các bảng trên SQL Server và tạo dữ liệu mẫu. | File `CSN_Database.sql` với các bảng và View. |
| 3 | 26/10 – 01/11 | Giao diện & Module cơ sở | Dựng giao diện nền, viết tầng DAL/UI và code thêm/sửa/xóa cho máy tính, nhà cung cấp, khách hàng. | Hạ tầng DAL/UI, module danh mục và khách hàng. |
| 4 | 02/11 – 08/11 | Module bán hàng | Code luồng đặt hàng, giỏ hàng, thanh toán, giao hàng và CSKH. | `GiaoDich.cs`, `frmDatHang`, `frmQuanLyDonHang`. |
| 5 | 09/11 – 15/11 | Bảo hành & Sửa chữa | Code quản lý bảo hành và lập phiếu sửa chữa. | `BaoHanh.cs`, `SuaChua.cs` và các form tương ứng. |
| 6 | 16/11 – 22/11 | Báo cáo & Phân quyền | Viết truy vấn thống kê Quý/Năm, in báo cáo và hoàn thiện quản lý tài khoản, phân quyền. | `BaoCao.cs`, `frmBaoCao` và nhóm Tài khoản. |
| 7 | 23/11 – 30/11 | Kiểm thử & Báo cáo | Test hộp đen với dữ liệu mẫu, sửa lỗi tính toán/hiển thị và viết xong báo cáo. | Ứng dụng hoàn chỉnh và quyển báo cáo đồ án. |

## Cấu trúc thư mục

```text
QuanLyCuaHangMayTinh/
├── QuanLyCuaHangMayTinh.sln
├── README.md
├── assets/
│   ├── images/
│   │   └── (28 file icon PNG: icon_action_*, icon_func_*, icon_menu_*)
│   ├── presentation/
│   │   └── NguyenTruongHung_ThuyetTrinh_2026.pptx
│   ├── scripts/
│   │   └── CSN_Database.sql
│   ├── poster/
│   │   └── CSN_Poster.png
│   └── templates/
│       └── BaoCaoThongKe_Template.docx
└── QuanLyCuaHangMayTinh/
    ├── QuanLyCuaHangMayTinh.csproj
    ├── Program.cs
    ├── ThaotacCSDL.cs
    ├── UserSession.cs
    ├── IconHelper.cs
    ├── WordReportHelper.cs
    ├── UI/
    │   ├── KUITheme.cs
    │   ├── FlatWindow.cs
    │   └── FlatMenuRenderer.cs
    ├── [Các lớp nghiệp vụ]
    │   ├── MayTinh.cs  ├── NhaCungCap.cs ├── NhanVien.cs ├── KhachHang.cs
    │   └── GiaoDich.cs └── BaoHanh.cs    └── SuaChua.cs  └── BaoCao.cs   └── TaiKhoan.cs
    └── [Các WinForms (.cs + .Designer.cs + .resx)]
        ├── frmDangNhap  ├── frmMain        ├── frmTaiKhoan     ├── frmDoiMatKhau
        ├── frmMayTinh   ├── frmNhapSanPham ├── frmNhaCungCap   └── frmNhanVien
        ├── frmKhachHang ├── frmDatHang     ├── frmQuanLyDonHang
        └── frmBaoHanh   └── frmSuaChua     └── frmBaoCao
```

## Các chức năng chính

Dự án gồm 30 file `.cs` chính (tổng 44 file nếu tính cả các file `.Designer.cs`) và 14 form WinForms, chia làm 6 nhóm:

- **Quản trị danh mục:**
  - `frmMayTinh`: Xem, tìm kiếm theo mã/tên, thêm, sửa, xóa máy tính và tự sinh mã (`MT01`, `MT02`, ...).
  - `frmNhapSanPham`: Nhập thêm hàng vào kho và chỉnh sửa số lượng tồn.
  - `frmNhaCungCap`: Quản lý hãng sản xuất / nhà cung cấp (chỉ Quản lý mới được thao tác).
  - `frmNhanVien`: Quản lý thông tin và chức vụ nhân viên.
- **Bán hàng & Khách hàng:**
  - `frmKhachHang`: Quản lý khách hàng, có chọn địa chỉ 2 cấp (Tỉnh/TP và Phường/Huyện).
  - `frmDatHang`: Tạo đơn hàng, thêm vào giỏ (tự gộp nếu trùng máy), áp dụng khuyến mãi và trừ/hoàn kho bằng `SqlTransaction` để tránh sai lệch tồn kho.
  - `frmQuanLyDonHang`: Cập nhật trạng thái thanh toán, giao hàng và chăm sóc khách sau mua.
- **Bảo hành & Sửa chữa:**
  - `frmBaoHanh`: Theo dõi hạn bảo hành, phân loại bảo hành theo Hãng hoặc theo Cửa hàng.
  - `frmSuaChua`: Ghi nhận phiếu sửa chữa và chi phí kỹ thuật cho máy đã bán.
- **Báo cáo thống kê:**
  - `frmBaoCao`: Thống kê số đơn, số lượng bán và tổng doanh thu theo Quý hoặc Năm. Có hỗ trợ xem trước và in báo cáo (`PrintDocument`, `PrintPreviewDialog`).
- **Tài khoản & Phân quyền:**
  - `frmDangNhap`, `UserSession`: Bắt buộc đăng nhập khi mở app, chặn các tài khoản bị khóa (`TrangThai = false`).
  - Phân quyền trực tiếp trên `frmMain` theo 3 vai trò: Quản lý, Nhân viên bán hàng và Nhân viên kỹ thuật.
  - `frmTaiKhoan`, `frmDoiMatKhau`: Cấp tài khoản mới, khóa/mở khóa, đổi mật khẩu. Tên đăng nhập tự gợi ý theo mẫu `admin` (quản lý) hoặc `<tên>@<MaNV>` (nhân viên).
- **Giao diện dùng chung:**
  - Dùng bộ giao diện phẳng tự viết (`FlatWindow`, `FlatMenuRenderer`, `KUITheme`, `IconHelper`) và tự động đổi tiêu đề cột `DataGridView` sang tiếng Việt.





## Công nghệ sử dụng

- **Ngôn ngữ & Framework:** C#, `.NET 10.0-windows` (WinForms)
- **CSDL:** Microsoft SQL Server (tên database: `CSN`)
- **Thư viện:** `Microsoft.Data.SqlClient` (v5.2.2)
- **Kiến trúc:** Chia 3 lớp (UI: các `frm*` và thư mục `UI/`; BLL: các class thực thể như `MayTinh`, `GiaoDich`, `BaoCao`...; DAL: `ThaotacCSDL.cs` xử lý kết nối, query tham số hóa, transaction và sinh mã tự động).


## Bước thực hiện
### Danh sách tài khoản trong cơ sở dữ liệu
| Tên đăng nhập | Mật khẩu | Mã NV | Họ tên | Chức vụ | Quyền hạn |
| :---: | :---: | :--- | :--- | :--- |:--- |
| `admin` | 123 | `NV01` | Nguyễn Trường Hưng | Quản lý | Toàn quyền |
| `bao@NV02` | 123 | `NV02` | Trần Quốc Bảo | Nhân viên bán hàng | Máy tính, nhập sản phẩm, khách hàng, đặt hàng, đơn hàng, bảo hành, đổi mật khẩu |
| `tuan@NV03` | 123 | `NV03` | Lê Minh Tuấn | Nhân viên kỹ thuật | Bảo hành, sửa chữa, đổi mật khẩu |

###1. Cài đặt

**Yêu cầu**
- Windows 10/11
- `.NET10 SDK` (hoặc `.NET10.0-Windows`)
- Microsoft SQL Server
---
1. Sử dụng Git clone repo về máy:
```
git clone https://github.com/Hung312/DO_AN_CS_NGANH.git 
cd DO_AN_CS_NGANH
```
2. Tạo cơ sở dữ liệu
Mở SQL Server Management Studio, kết nối với SQL Server hiện có trong máy.
Kiểm tra chuỗi kết nối trong `ThaotacCSDL.cs`
```
Data Source=.\SQLEXPRESS; Database=CSN; Integrated Security=True; TrustServerCertificate=True;
```
(Đổi lại `Data Source` nếu bạn sử dụng SQL Server khác)

3. Chạy ứng dụng

**Cách 1**
- Mở File Explorer (Win + E)
- Vào đúng thư mục chứa dự án
```
...\DO_AN_CS_NGANH
```
- Chạy ứng dụng theo đường dẫn:
```
QuanLyCuaHangMayTinh\bin\Debug\net10.0-windows\QuanLyCuaHangMayTinh.exe
```
*Với cách này, bạn sẽ chạy ứng dụng mà không cần mở Visual Studio*

---
**Cách 2**
- Mở File Explorer (Win + E)
- Vào đúng thư mục chứa dự án
```
...\DO_AN_CS_NGANH
```
- Chạy ứng dụng `QuanLyCuaHangMayTinh.sln` bằng Visual Studio

*Với cách này, điều kiện cần là phải có Visual Studio trong máy*
