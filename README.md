# 🌿 HỆ THỐNG QUẢN LÝ BÁN HÀNG VÀ TỒN KHO — CỬA HÀNG THỰC PHẨM SẠCH ORGANIC FARM

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: `229162`)  
> **Đề tài:** Phát triển Phần mềm Quản lý Bán hàng và Tồn kho theo mô hình Client - Server — Cửa hàng Thực phẩm Sạch Organic Farm  
> **Nội dung đã hoàn thành (Buổi 4):** Thiết kế kiến trúc **Single-Form WinForms Shell (`FormMainShell`)** tông **xanh lá nhạt Organic Farm** theo bố cục **3 phần chuẩn CRUD** *(Menu Sidebar | Form CRUD | Thanh tìm kiếm & Danh sách)*, tích hợp đầy đủ **8 Form con nghiệp vụ** (gồm `FormPOS`, `FormQuickReport`, và 2 màn hình chỉ dành cho Admin: `FormOrderManagement`, `FormOrderDetailManagement`), hiển thị thông tin người đang đăng nhập ngay phía trên nút Đăng xuất, **phân quyền RBAC 3 lớp** (`Admin` / `Cashier` / `Warehouse`), **15 tài khoản mẫu RBAC** và **15 địa chỉ khách hàng chuẩn 2 cấp Việt Nam (sau 01/07/2025)**

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server & Single-Form Shell)
Dự án được tổ chức theo mô hình Client - Server gồm 2 project độc lập trong cùng một Solution:
* **`MiniSupermarket.API` (Backend):** ASP.NET Core Web API (`.NET 9.0`), **Entity Framework Core Code-First** kết nối **SQL Server LocalDB**, tự động chạy Migrations khi khởi động, xác thực **JWT Bearer Token** (`HS256`) và phân quyền `[Authorize(Roles = ...)]` cho 3 vai trò (`Admin`, `Cashier`, `Warehouse`).
* **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (`.NET 9.0`) khởi chạy từ `FormLogin`, sau khi đăng nhập thành công sẽ mở màn hình điều khiển trung tâm **`FormMainShell`** theo kiến trúc **Single-Form Shell**.

### Sơ đồ bố cục `FormMainShell` (Tông xanh lá nhạt Organic Farm — 3 phần chuẩn CRUD)
```text
┌──────────────────────────────────────────────────────────────────────────────┐
│                                FormMainShell                                 │
├──────────────────────────┬───────────────────────────────────────────────────┤
│  panelSidebar            │  panelTopHeader (lblTitle & lblUserInfo)          │
│  (Dock = Left, W = 230)  ├───────────────────────┬───────────────────────────┤
│  Nền #DDF0E4             │  Phần 2: Form CRUD    │  Phần 3: Tìm kiếm & Bảng  │
│  - 🌿 Hệ thống Cửa hàng  │  (Dock = Left, W=290) │  (Dock = Fill)            │
│    Thực phẩm Sạch        │  - Ô nhập liệu dọc    │  - Thanh tìm kiếm + Lọc   │
│    Organic Farm          │    (FlowLayoutPanel)  │  - DataGridView nền xanh  │
│  - btnPOS                │  - Thêm / Cập nhật    │    lá nhạt                │
│  - btnCategory           │  - Xóa                │                           │
│  - btnProduct            │                       │                           │
│  - btnCustomer           │                       │                           │
│  - btnReports            │                       │                           │
│  - btnUserManage         │                       │                           │
│  - btnOrderManage        │  *(Chỉ Admin)*        │                           │
│  - btnOrderDetailManage  │  *(Chỉ Admin)*        │                           │
│  ──────────────────────  │                       │                           │
│  ĐANG ĐĂNG NHẬP          │                       │                           │
│  <Họ tên / user - Role>  │                       │                           │
│  [     Đăng xuất      ]  │                       │                           │
└──────────────────────────┴───────────────────────┴───────────────────────────┘
```

### Cơ chế điều hướng động & Bảo vệ tài nguyên
* **`OpenChildForm(Form childForm, string screenTitle, Button senderButton)`:** Tự động đóng & giải phóng (`Close()` + `Dispose()`) Form con cũ trước khi nhúng Form mới vào `panelMainContent`, đồng bộ tiêu đề màn hình lên `lblTitle`.
* **`HighlightActiveButton(Button activeButton)`:** Tô màu nền nổi bật (`#52B788`, chữ trắng) cho nút đang chọn và khôi phục màu nền xanh lá nhạt (`#DDF0E4`, chữ `#1B4332`) cho các nút menu còn lại.
* **Khu vực chân Sidebar (`panelUserFooter`):** Hiển thị rõ **`ĐANG ĐĂNG NHẬP` + Họ tên, Username & Vai trò** ngay phía trên nút **Đăng xuất**.
* **Đăng xuất an toàn (`btnLogout_Click`):** Xác nhận người dùng, xóa sạch `SessionManager` (`JwtToken`, `CurrentUserId`, `CurrentUsername`, `CurrentFullName`, `CurrentRole`) và Header Authorization trên `HttpClient`, sau đó quay lại `FormLogin`.

---

## 🧩 2. Danh sách các Form con động (Dynamic Child Forms)

| Form | Chức năng chính | API sử dụng | Vai trò được phép |
| :--- | :--- | :--- | :--- |
| **`FormPOS.cs`** | Quầy bán hàng POS: quét mã vạch (`Enter`), giỏ hàng (tăng/giảm/xóa dòng), tra cứu khách hàng thành viên theo SĐT, tính tiền thừa thời gian thực, thanh toán nhanh (`F9`) | `GET products/barcode/{barcode}`, `GET customers/phone/{phone}`, `POST orders/checkout` | `Admin`, `Cashier` |
| **`FormCategoryManagement.cs`** | Quản lý danh mục nhóm hàng thực phẩm sạch (CRUD & tìm kiếm) | `/api/categories` | `Admin`, `Warehouse` |
| **`FormProductManagement.cs`** | Quản lý sản phẩm & tồn kho (CRUD, lọc nhóm hàng, tìm kiếm) | `/api/products`, `GET categories` | `Admin`, `Warehouse` *(toàn quyền)*, `Cashier` *(chỉ xem/lọc/tìm kiếm)* |
| **`FormCustomerManagement.cs`** | Quản lý khách hàng thành viên, điểm thưởng & hạng thẻ | `/api/customers` | `Admin`, `Cashier` |
| **`FormQuickReport.cs`** | *(Bài tập mở rộng)* Báo cáo doanh thu nhanh theo ngày: 3 thẻ KPI (`lblTotalOrders`, `lblTotalRevenue`, `lblBestSeller`) & danh sách hóa đơn | `GET orders/quick-report?date=...` | Chỉ `Admin` |
| **`FormUserManagement.cs`** | Quản trị tài khoản nhân viên: thêm, sửa, xóa, đổi vai trò (`Admin`/`Cashier`/`Warehouse`), **khóa/mở khóa tài khoản** | `/api/users`, `PUT users/{id}/toggle-lock` | Chỉ `Admin` |
| **`FormOrderManagement.cs`** | Quản lý hóa đơn (bố cục 3 phần CRUD): xem, tìm kiếm, tạo nhanh, cập nhật trạng thái/ghi chú, xóa (hoàn kho) | `/api/orders` | `Admin` *(toàn quyền)*, `Cashier` *(chỉ xem/tìm kiếm)* |
| **`FormOrderDetailManagement.cs`** | Quản lý chi tiết hóa đơn (bố cục 3 phần CRUD): lọc theo hóa đơn, tìm kiếm, thêm/sửa số lượng/xóa (tự đồng bộ tồn kho & tổng tiền) | `/api/orderdetails` | `Admin` *(toàn quyền)*, `Cashier` *(chỉ xem/lọc/tìm kiếm)* |

---

## 🔐 3. Ma trận Phân quyền RBAC & Phòng thủ nhiều lớp (Defense-in-Depth)

Hệ thống áp dụng **bảo vệ phân quyền 3 lớp**:
1. **Lớp giao diện (Sidebar UI):** `ApplyRolePermissions(role)` ẩn hoàn toàn các nút ngoài phạm vi quyền hạn.
2. **Lớp hành động (Client Action):** Từng sự kiện Click (đặc biệt `btnReports_Click`, `btnUserManage_Click`) và từng Form con kiểm tra lại `SessionManager.CurrentRole` trước khi thực thi.
3. **Lớp máy chủ (Backend API):** Ràng buộc `[Authorize(Roles = ...)]` trên toàn bộ Controllers.

| Vai trò (`Role`) | Form mở mặc định | Các Form được cấp phép | Quyền hạn bị chặn |
| :--- | :--- | :--- | :--- |
| **`Admin`** | `FormCategoryManagement` | Tất cả **8 Form** (`POS`, `Category`, `Product`, `Customer`, `QuickReport`, `UserManagement`, `OrderManagement`, `OrderDetailManagement`) | Không bị chặn (Toàn quyền hệ thống) |
| **`Cashier`** | `FormPOS` | `FormPOS`, `FormProductManagement` *(chỉ xem)*, `FormCustomerManagement`, `FormOrderManagement` *(chỉ xem)*, `FormOrderDetailManagement` *(chỉ xem)* | Quản lý danh mục, **thêm/sửa/xóa sản phẩm/tồn kho**, xem báo cáo doanh thu, quản lý tài khoản, **thêm/sửa/xóa hóa đơn & chi tiết hóa đơn** |
| **`Warehouse`** | `FormProductManagement` | `FormProductManagement`, `FormCategoryManagement` | Bán hàng POS, quản lý khách hàng, xem báo cáo doanh thu, quản lý tài khoản, **quản lý hóa đơn & chi tiết hóa đơn** |

### Bộ 15 Tài khoản Mẫu Kiểm thử RBAC (Mật khẩu ban đầu: `123456`, mã hóa SHA-256)

| STT | Username | Mật khẩu | Họ và tên nhân viên | Vai trò (`Role`) | Phạm vi chức năng |
| :-: | :--- | :---: | :--- | :---: | :--- |
| 1 | `admin01` | `123456` | Nguyễn Quản Trị | `Admin` | Toàn quyền toàn bộ hệ thống |
| 2 | `admin02` | `123456` | Trần Giám Đốc | `Admin` | Toàn quyền toàn bộ hệ thống |
| 3 | `cashier01` | `123456` | Lê Thu Ngân | `Cashier` | Màn hình POS, Khách hàng thành viên |
| 4 | `cashier02` | `123456` | Phạm Bán Hàng | `Cashier` | Màn hình POS, Khách hàng thành viên |
| 5 | `cashier03` | `123456` | Hoàng Thu Ngân | `Cashier` | Màn hình POS, Khách hàng thành viên |
| 6 | `cashier04` | `123456` | Vũ Thị Quầy | `Cashier` | Màn hình POS, Khách hàng thành viên |
| 7 | `cashier05` | `123456` | Đỗ Bán Lẻ | `Cashier` | Màn hình POS, Khách hàng thành viên |
| 8 | `ware01` | `123456` | Ngô Quản Kho | `Warehouse` | Sản phẩm, Nhóm hàng, Tồn kho |
| 9 | `ware02` | `123456` | Bùi Kiểm Kê | `Warehouse` | Sản phẩm, Nhóm hàng, Tồn kho |
| 10 | `ware03` | `123456` | Dương Thủ Kho | `Warehouse` | Sản phẩm, Nhóm hàng, Tồn kho |
| 11 | `ware04` | `123456` | Lý Nhập Hàng | `Warehouse` | Sản phẩm, Nhóm hàng, Tồn kho |
| 12 | `admin_backup` | `123456` | Đặng Hỗ Trợ | `Admin` | Toàn quyền toàn bộ hệ thống |
| 13 | `cashier06` | `123456` | Hồ Ca Chiều | `Cashier` | Màn hình POS, Khách hàng thành viên |
| 14 | `ware05` | `123456` | Trương Vận Chuyển | `Warehouse` | Sản phẩm, Nhóm hàng, Tồn kho |
| 15 | `supervisor` | `123456` | Mai Giám Sát | `Admin` | Toàn quyền toàn bộ hệ thống |

---

## 🛠️ 4. Công nghệ & Cơ sở dữ liệu
* **Nền tảng:** C# (`.NET 9.0`), ASP.NET Core Web API, Windows Forms (`net9.0-windows`)
* **CSDL:** Microsoft SQL Server LocalDB (`NguyenXuanThanhOrganicFarmDb`) — EF Core Code-First `9.0.6`
* **Bảo mật:** JWT Bearer (`HS256`), băm mật khẩu SHA-256
* **Dữ liệu mẫu 6 bảng (15 dòng/bảng):**
  * `Categories` (15 danh mục thực phẩm sạch Organic Farm)
  * `Products` (15 sản phẩm thực phẩm sạch Organic Farm khớp 100% đề tài, mã vạch `8936000000001`–`8936000000015`)
  * `Customers` (15 khách hàng với địa chỉ chuẩn **2 cấp mới nhất sau sáp nhập 01/07/2025** theo định dạng *Số nhà + Tên đường, Phường mới, Tỉnh/TP* — vd: Phường Sài Gòn, Phường Xuân Hòa, Phường Gia Định, Phường Cầu Kiệu, Phường Thủ Đức, Phường An Đông, Phường Tân Mỹ, Phường Hòa Hưng, Phường Tân Bình, Phường Tân Phú, Phường An Lạc, Phường Tam Hiệp - Đồng Nai, Phường Thủ Dầu Một - TP.HCM, Phường Xuân Hương - Đà Lạt - Lâm Đồng)
  * `Users` (15 tài khoản RBAC theo bảng trên)
  * `Orders` & `OrderDetails` (15 hóa đơn và chi tiết hóa đơn mẫu)

### Lệnh EF Core Migration mới nhất
Migration `20261219060000_UpdateUsersRBACAndCustomerAddresses2025` sẽ **tự động được áp dụng khi khởi động `MiniSupermarket.API`**, hoặc chạy thủ công trong Package Manager Console:
```powershell
Update-Database
```

---

## 🔌 5. Danh sách API Endpoints

* **Xác thực:** `POST /api/auth/login`
* **Tài khoản (`/api/users`, chỉ `Admin`):** `GET`, `GET /{id}`, `GET /search?keyword=...`, `POST`, `PUT /{id}`, `PUT /{id}/reset-password`, `PUT /{id}/toggle-lock`, `DELETE /{id}`
* **Nhóm hàng (`/api/categories`):** `GET`, `GET /{id}`, `GET /search?keyword=...` (`Admin,Cashier,Warehouse`); `POST`, `PUT /{id}`, `DELETE /{id}` (`Admin,Warehouse`)
* **Sản phẩm (`/api/products`):** `GET`, `GET /{id}`, `GET /barcode/{barcode}`, `GET /search?keyword=...`, `GET /by-category/{categoryId}` (`Admin,Cashier,Warehouse`); `POST`, `PUT /{id}`, `DELETE /{id}` (`Admin,Warehouse`)
* **Khách hàng (`/api/customers`, `Admin,Cashier`):** `GET`, `GET /{id}`, `GET /phone/{phone}`, `GET /search?keyword=...`, `POST`, `PUT /{id}`, `DELETE /{id}` *(chỉ `Admin`)*
* **Đơn hàng (`/api/orders`):** `GET`, `GET /{id}`, `GET /search?keyword=...`, `POST /checkout` (`Admin,Cashier`); `POST`, `PUT /{id}`, `GET /quick-report?date=yyyy-MM-dd`, `DELETE /{id}` *(chỉ `Admin`)*
* **Chi tiết đơn hàng (`/api/orderdetails`):** `GET`, `GET /by-order/{orderId}`, `GET /{id}` (`Admin,Cashier`); `POST`, `PUT /{id}`, `DELETE /{id}` *(chỉ `Admin`)*

---

## 🚀 6. Hướng dẫn Chạy và Kiểm thử
1. Trong Visual Studio, đặt **Multiple startup projects** → **Start** cho cả `MiniSupermarket.API` và `MiniSupermarket.WinForms`.
2. Nhấn **F5** để khởi chạy (`MiniSupermarket.API` sẽ tự động áp dụng Migration cập nhật 15 tài khoản RBAC và 15 địa chỉ khách hàng mới).
3. Kiểm thử đăng nhập tại `FormLogin` với 3 vai trò:
   * `admin01 / 123456` → mở mặc định `FormCategoryManagement`, Sidebar hiển thị đủ **6 nút** (bao gồm Báo cáo doanh thu & Quản trị tài khoản).
   * `cashier01 / 123456` → mở mặc định `FormPOS`, Sidebar hiển thị **5 nút** (`Bán hàng (POS)`, `Quản lý Sản phẩm` *(chỉ xem)*, `Quản lý Khách hàng`, `Quản lý Hóa đơn` *(chỉ xem)*, `Chi tiết Hóa đơn` *(chỉ xem)*).
   * `ware01 / 123456` → mở mặc định `FormProductManagement`, Sidebar chỉ hiển thị **2 nút** (`Quản lý Danh mục`, `Quản lý Sản phẩm`).
4. Thử quét mã vạch `8936000000001` trên `FormPOS`, nhập SĐT `0901122334` để tích điểm, và nhấn `F9` thanh toán.
5. Đăng nhập `admin01`, vào **Báo cáo Doanh thu** chọn ngày `12/12/2026` (hoặc ngày vừa thanh toán POS) để xem 3 thẻ KPI cập nhật.

---

## 👨‍💻 7. Tác giả
* **Họ tên sinh viên:** Nguyễn Xuân Thành
* **Mã sinh viên:** `2124110201`
* **Lớp học phần:** `CCQ2411F`
