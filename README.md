# 🌿 HỆ THỐNG QUẢN LÝ BÁN HÀNG VÀ TỒN KHO — CỬA HÀNG THỰC PHẨM SẠCH ORGANIC FARM

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: `229162`)  
> **Đề tài:** Phát triển Phần mềm Quản lý Bán hàng và Tồn kho theo mô hình Client - Server — Cửa hàng Thực phẩm Sạch Organic Farm  
> **Nội dung đã hoàn thành (Buổi 5 — 26/12/2026):** Hoàn thiện trọn bộ **Tiết 1 → Tiết 5** và **toàn bộ bài tập mở rộng** về **ADO.NET nâng cao, `SqlDataReader` / `DataTable`, Stored Procedure báo cáo doanh thu, chuẩn ACID & giao dịch `SqlTransaction` cho POS Checkout & Hủy đơn hàng**, tương thích hoàn toàn với CSDL thực tế `NguyenXuanThanhOrganicFarmDb` (`(localdb)\MSSQLLocalDB`).  
> **Nội dung đã hoàn thành (Buổi 4):** Thiết kế kiến trúc **Single-Form WinForms Shell (`FormMainShell`)** tông **xanh lá nhạt Organic Farm** theo bố cục **3 phần chuẩn CRUD** *(Menu Sidebar | Form CRUD | Thanh tìm kiếm & Danh sách)*, tích hợp đầy đủ **8 Form con nghiệp vụ** (gồm `FormPOS`, `FormQuickReport`, và 2 màn hình chỉ dành cho Admin: `FormOrderManagement`, `FormOrderDetailManagement`), hiển thị thông tin người đang đăng nhập ngay phía trên nút Đăng xuất, **phân quyền RBAC 3 lớp** (`Admin` / `Cashier` / `Warehouse`), **15 tài khoản mẫu RBAC** và **15 địa chỉ khách hàng chuẩn 2 cấp Việt Nam (sau 01/07/2025)**.

---

## ⚡ Báo cáo Buổi 5: ADO.NET Nâng cao, Stored Procedure & Giao dịch POS Checkout

### 1. Cấu trúc thư mục & tệp đã tạo / cập nhật
```text
Mini-SuperMarket-nguyenxuanthanh/
├── Mini-SuperMarket-nguyenxuanthanh.sln               (Cập nhật: thêm 2 project Console Buổi 5)
├── MiniSupermarket_Lab05/                             (Tạo mới: bài thực hành Console & SQL)
│   ├── Lab05_Tiet1_AdoNet/
│   │   ├── Lab05_Tiet1_AdoNet.csproj                  (Console .NET 9.0, Microsoft.Data.SqlClient 5.1.6)
│   │   ├── Program.cs                                 (Menu điều hướng UTF-8 gọi 3 bài)
│   │   └── Exercises/
│   │       ├── Bai1_DemSanPham_Scalar.cs              (ExecuteScalar đếm tổng SP)
│   │       ├── Bai2_CapNhatTonKho_NonQuery.cs         (ExecuteNonQuery + SqlParameter cập nhật tồn kho)
│   │       └── Bai3_DocDanhSach_DataReader.cs         (SqlDataReader liệt kê danh sách SP)
│   ├── Lab05_Tiet4_Transaction/
│   │   ├── Lab05_Tiet4_Transaction.csproj             (Console .NET 9.0, Microsoft.Data.SqlClient 5.1.6)
│   │   └── Program.cs                                 (Mô phỏng trừ kho lỗi & kiểm chứng Rollback)
│   └── SqlScripts/
│       └── Lab05_Tiet3_StoredProcedures.sql           (Script SSMS tạo 3 Stored Procedures Tiết 3)
└── MiniSupermarket.API/
    ├── Program.cs                                     (Cập nhật: thêm CustomSchemaIds, gỡ auto-migrate)
    ├── Models/
    │   ├── CashierRevenueDto.cs                       (Tạo mới: DTO báo cáo doanh thu & Top 5 SP)
    │   └── CheckoutDtos.cs                            (Tạo mới: DTO giỏ hàng & yêu cầu Checkout)
    └── Controllers/
        ├── AdoProductController.cs                    (Tạo mới — Tiết 2: Barcode, DataTable, BT 2.1, BT 2.2)
        ├── ReportsController.cs                       (Tạo mới — Tiết 3: gọi 3 Stored Procedures)
        └── CheckoutController.cs                      (Tạo mới — Tiết 5: Checkout & Hủy đơn ACID)
```

> **Lưu ý schema CSDL thực tế (`NguyenXuanThanhOrganicFarmDb`):** Code SQL và Stored Procedure đã được điều chỉnh tương thích hoàn toàn với bảng thật:
> * `Orders`: dùng `OrderId`, `OrderDate`, `TotalAmount`, `Status`, `Note`, `CustomerId` (nullable), `UserId` (FK tới `Users.Username`).
> * `OrderDetails`: dùng `SubTotal` (thay cho `LineTotal`).
> * `Products`: có 15 sản phẩm Organic Farm, mã vạch `8936000000001` – `8936000000015`.

---

### 2. Chức năng đã thực hiện theo từng Tiết (Tiết 1 → Tiết 5)

#### Tiết 1 — Ứng dụng Console thao tác CSDL sản phẩm (`Lab05_Tiet1_AdoNet`)
Lệnh chạy:
```powershell
dotnet run --project MiniSupermarket_Lab05\Lab05_Tiet1_AdoNet
```
| Chức năng | Tệp | Tác dụng chức năng | Dữ liệu chạy thử |
| :--- | :--- | :--- | :--- |
| Đếm tổng số mặt hàng | `Bai1_DemSanPham_Scalar.cs` | Đếm và hiển thị tổng số sản phẩm hiện có trong bảng `Products` | Chọn menu `1` → `15 sản phẩm` |
| Cập nhật tồn kho | `Bai2_CapNhatTonKho_NonQuery.cs` | Cập nhật `StockQuantity` cho 1 sản phẩm theo `ProductId` (dùng `SqlParameter` kiểu tường minh `SqlDbType.Int`), thông báo cập nhật thành công hoặc không tìm thấy | Chọn menu `2` → `ProductId = 1, newStock = 50` (hoặc `99999` để test không tồn tại) |
| Xem danh sách sản phẩm | `Bai3_DocDanhSach_DataReader.cs` | Đọc và in bảng danh sách sản phẩm (Mã SP, Mã vạch, Tên, Đơn giá, Tồn kho) theo chiều tiến `SqlDataReader` | Chọn menu `3` → in đủ `15` mặt hàng |

#### Tiết 2 — API tra cứu sản phẩm quầy POS (`AdoProductController`)
Chạy `MiniSupermarket.API`, mở Swagger nhóm **`AdoProduct`** *(không yêu cầu JWT token để test nhanh)*:
| Chức năng | API Endpoint | Tác dụng chức năng | Dữ liệu chạy thử |
| :--- | :--- | :--- | :--- |
| Tra cứu theo mã vạch | `GET /api/ado-products/barcode/{barcode}` | Lấy nhanh tên, giá bán, tồn kho sản phẩm qua `SqlDataReader` (Connected Mode) | `8936000000001` (`200 OK`) / `999999999999` (`404 Not Found`) |
| Tải danh sách lưu đệm | `GET /api/ado-products/disconnected-cache` | Tải toàn bộ sản phẩm vào `DataTable` qua `SqlDataAdapter` để thao tác trên RAM sau khi đóng kết nối (Disconnected Mode) | Không cần tham số (`totalLoaded: 15`) |
| Cảnh báo tồn kho *(BT 2.1)* | `GET /api/ado-products/filter-stock?minStock=35` | Lọc các sản phẩm có tồn kho `<= minStock` để cảnh báo nhập hàng | `minStock = 35` (hoặc `50`) |
| Đếm SP theo danh mục *(BT 2.2)* | `GET /api/ado-products/count-by-category` | Thống kê số lượng sản phẩm theo từng nhóm `CategoryId` / `CategoryName` bằng `DataTable` | Không cần tham số |

#### Tiết 3 — Stored Procedure & API báo cáo doanh thu (`ReportsController`)
Trước khi gọi API, mở **SSMS** → kết nối `(localdb)\MSSQLLocalDB` → chọn DB `NguyenXuanThanhOrganicFarmDb` → mở **New Query** chạy file `MiniSupermarket_Lab05/SqlScripts/Lab05_Tiet3_StoredProcedures.sql` (`F5`) để tạo 3 thủ tục:
* `sp_GetRevenueByCashier`
* `sp_GetRevenueByDateRange` *(BT 3.1)*
* `sp_GetTop5SellingProducts` *(BT 3.2)*

| Chức năng | API Endpoint | Lệnh SSMS | Tác dụng chức năng | Dữ liệu chạy thử |
| :--- | :--- | :--- | :--- | :--- |
| Doanh thu theo thu ngân | `GET /api/Reports/revenue-by-cashier` | `EXEC sp_GetRevenueByCashier;` | Thống kê số đơn, tổng doanh thu, điểm thưởng ước tính (`10.000đ = 1 điểm`) theo từng nhân viên, sắp xếp giảm dần | Không cần tham số (`totalCashiers: 15`, `grandTotalRevenue: 2104000`) |
| Doanh thu theo khoảng ngày *(BT 3.1)* | `GET /api/Reports/revenue-by-date-range?fromDate=2026-12-01&toDate=2026-12-31` | `EXEC sp_GetRevenueByDateRange '2026-12-01', '2026-12-31 23:59:59';` | Lọc doanh thu nhân viên theo khoảng thời gian `OrderDate` (kiểm tra `fromDate > toDate` trả `400`) | Hợp lệ: `2026-12-01` → `2026-12-31` / Sai: `2026-12-31` → `2026-12-01` |
| Top 5 sản phẩm bán chạy *(BT 3.2)* | `GET /api/Reports/top5-selling-products` | `EXEC sp_GetTop5SellingProducts;` | Lấy 5 mặt hàng có số lượng bán ra và doanh thu cao nhất từ `OrderDetails` & `Products` | Không cần tham số (`totalProducts: 5`) |

#### Tiết 4 — Ứng dụng Console kiểm chứng hoàn tác giao dịch (`Lab05_Tiet4_Transaction`)
Lệnh chạy:
```powershell
dotnet run --project MiniSupermarket_Lab05\Lab05_Tiet4_Transaction
```
* **Tác dụng chức năng:** Mô phỏng trừ `5` đơn vị tồn kho của SP `ProductId = 1`, sau đó giả lập lỗi hết hàng ở sản phẩm thứ 2 để kích hoạt `transaction.Rollback()`, in đối chiếu tồn kho **trước** và **sau** giao dịch xác nhận dữ liệu nguyên vẹn 100% (Atomicity).
* **Dữ liệu đối chiếu:** Kiểm tra SP `1` qua Swagger `GET /api/ado-products/barcode/8936000000001` hoặc SSMS `SELECT StockQuantity FROM Products WHERE ProductId = 1;`.

#### Tiết 5 — API thanh toán giỏ hàng POS & hủy hóa đơn (`CheckoutController`)
Mở Swagger nhóm **`Checkout`** *(toàn bộ thao tác đa bảng bọc trong `SqlTransaction`)*:
* **`POST /api/Checkout` — Thanh toán hóa đơn POS:** Tạo hóa đơn (`Orders`, lấy ID bằng `OUTPUT INSERTED.OrderId`), lưu chi tiết (`OrderDetails.SubTotal`), trừ tồn kho (`Products`) và cộng điểm thưởng (`Customers`, `10.000đ = 1 điểm`). Nếu có sản phẩm vượt tồn kho hoặc sai dữ liệu sẽ tự động `Rollback()`.
  * **Test Commit (`200 OK`):**
    ```json
    {
      "cashierUsername": "cashier01",
      "customerId": 1,
      "items": [
        { "productId": 1, "quantity": 2, "unitPrice": 35000 },
        { "productId": 5, "quantity": 1, "unitPrice": 95000 }
      ]
    }
    ```
  * **Test Rollback vượt tồn kho (`400 BadRequest`):**
    ```json
    {
      "cashierUsername": "cashier01",
      "customerId": 1,
      "items": [
        { "productId": 1, "quantity": 1, "unitPrice": 35000 },
        { "productId": 2, "quantity": 999, "unitPrice": 145000 }
      ]
    }
    ```
* **`DELETE /api/Checkout/cancel/{orderId}` — Hủy hóa đơn & hoàn trả tồn kho *(Bài tập mở rộng)*:** Kiểm tra hóa đơn tồn tại, cộng trả lại `Products.StockQuantity`, khấu trừ lại `Customers.RewardPoints`, xóa `OrderDetails` rồi xóa `Orders` trong cùng 1 `SqlTransaction`.
  * **Test hợp lệ:** `DELETE /api/Checkout/cancel/16` *(thay bằng `orderId` vừa tạo)* → `200 OK`.
  * **Test không tồn tại:** `DELETE /api/Checkout/cancel/99999` → `400 BadRequest`.

---

### 3. Hiệu chỉnh kỹ thuật thực hiện trong hôm nay (`MiniSupermarket.API/Program.cs`)
1. **Sửa lỗi Swagger 500 trùng `schemaId`:** Thêm `options.CustomSchemaIds(type => type.FullName?.Replace("+", "."));` vào `AddSwaggerGen` để tránh xung đột giữa `OrdersController+CheckoutRequestDto` (cũ) và `MiniSupermarket.API.Models.CheckoutRequestDto` (mới).
2. **Gỡ tự động tạo Stored Procedure khỏi `Program.cs`:** Chuyển sang tạo thủ công bằng **New Query** trên SSMS theo file `Lab05_Tiet3_StoredProcedures.sql` đúng yêu cầu Tiết 3.
3. **Gỡ tự động chạy `db.Database.Migrate()` khỏi `Program.cs`:** Giúp log khởi chạy Web API gọn gàng (chỉ hiển thị thông tin `Microsoft.Hosting.Lifetime`); khi cần cập nhật schema DB thì chủ động chạy `Update-Database` (PMC) hoặc `dotnet ef database update --project MiniSupermarket.API`.

---

### 4. Checklist nghiệm thu Buổi 5 (Rubric)
| STT | Hạng mục kiểm tra | Trạng thái |
| :-: | :--- | :---: |
| 1 | Thành phần ADO.NET (`using`, `SqlParameter`, `ExecuteScalar`/`ExecuteNonQuery`/`ExecuteReader`) — Tiết 1 | [x] |
| 2 | API tra cứu Barcode & `DataTable` (+ BT 2.1, 2.2) — Tiết 2 | [x] |
| 3 | Stored Procedure trên SSMS & API `Reports` (+ BT 3.1, 3.2) — Tiết 3 | [x] |
| 4 | Chuẩn ACID & Console mô phỏng `BeginTransaction`/`Commit`/`Rollback` — Tiết 4 | [x] |
| 5 | API Checkout `POST /api/Checkout` đa bảng — Tiết 5 | [x] |
| 6 | Kiểm chứng Rollback khi đặt vượt tồn kho — Tiết 5 | [x] |
| 7 | Bài tập mở rộng hủy đơn & hoàn kho `DELETE /api/Checkout/cancel/{orderId}` — Tiết 5 | [x] |

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server & Single-Form Shell — Buổi 4)
Dự án được tổ chức theo mô hình Client - Server gồm 2 project chính + thư mục bài thực hành Buổi 5 trong cùng một Solution:
* **`MiniSupermarket.API` (Backend):** ASP.NET Core Web API (`.NET 9.0`), **Entity Framework Core Code-First** & **ADO.NET (`Microsoft.Data.SqlClient`)** kết nối **SQL Server LocalDB**, xác thực **JWT Bearer Token** (`HS256`) và phân quyền `[Authorize(Roles = ...)]` cho 3 vai trò (`Admin`, `Cashier`, `Warehouse`).
* **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (`.NET 9.0`) khởi chạy từ `FormLogin`, sau khi đăng nhập thành công sẽ mở màn hình điều khiển trung tâm **`FormMainShell`** theo kiến trúc **Single-Form Shell**.
* **`MiniSupermarket_Lab05` (Bài thực hành Buổi 5):** Chứa 2 ứng dụng Console độc lập (`Lab05_Tiet1_AdoNet`, `Lab05_Tiet4_Transaction`) và script SQL (`SqlScripts/Lab05_Tiet3_StoredProcedures.sql`).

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
3. **Lớp máy chủ (Backend API):** Ràng buộc `[Authorize(Roles = ...)]` trên toàn bộ Controllers Buổi 4.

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
* **Nền tảng:** C# (`.NET 9.0`), ASP.NET Core Web API, Windows Forms (`net9.0-windows`), ADO.NET (`Microsoft.Data.SqlClient 5.1.6`)
* **CSDL:** Microsoft SQL Server LocalDB (`NguyenXuanThanhOrganicFarmDb`) — EF Core Code-First `9.0.6`
* **Bảo mật:** JWT Bearer (`HS256`), băm mật khẩu SHA-256, `SqlParameter` chống SQL Injection
* **Dữ liệu mẫu 6 bảng (15 dòng/bảng):**
  * `Categories` (15 danh mục thực phẩm sạch Organic Farm)
  * `Products` (15 sản phẩm thực phẩm sạch Organic Farm khớp 100% đề tài, mã vạch `8936000000001`–`8936000000015`)
  * `Customers` (15 khách hàng với địa chỉ chuẩn **2 cấp mới nhất sau sáp nhập 01/07/2025**)
  * `Users` (15 tài khoản RBAC theo bảng trên)
  * `Orders` & `OrderDetails` (15 hóa đơn và chi tiết hóa đơn mẫu)

### Lệnh EF Core Migration (chạy thủ công khi cần tạo / cập nhật bảng)
```powershell
# Package Manager Console (Default project: MiniSupermarket.API)
Update-Database

# Hoặc Terminal CLI tại thư mục gốc repo
dotnet ef database update --project MiniSupermarket.API
```

---

## 🔌 5. Danh sách API Endpoints

### API Buổi 4 (JWT Bearer & RBAC)
* **Xác thực:** `POST /api/auth/login`
* **Tài khoản (`/api/users`, chỉ `Admin`):** `GET`, `GET /{id}`, `GET /search?keyword=...`, `POST`, `PUT /{id}`, `PUT /{id}/reset-password`, `PUT /{id}/toggle-lock`, `DELETE /{id}`
* **Nhóm hàng (`/api/categories`):** `GET`, `GET /{id}`, `GET /search?keyword=...` (`Admin,Cashier,Warehouse`); `POST`, `PUT /{id}`, `DELETE /{id}` (`Admin,Warehouse`)
* **Sản phẩm (`/api/products`):** `GET`, `GET /{id}`, `GET /barcode/{barcode}`, `GET /search?keyword=...`, `GET /by-category/{categoryId}` (`Admin,Cashier,Warehouse`); `POST`, `PUT /{id}`, `DELETE /{id}` (`Admin,Warehouse`)
* **Khách hàng (`/api/customers`, `Admin,Cashier`):** `GET`, `GET /{id}`, `GET /phone/{phone}`, `GET /search?keyword=...`, `POST`, `PUT /{id}`, `DELETE /{id}` *(chỉ `Admin`)*
* **Đơn hàng (`/api/orders`):** `GET`, `GET /{id}`, `GET /search?keyword=...`, `POST /checkout` (`Admin,Cashier`); `POST`, `PUT /{id}`, `GET /quick-report?date=yyyy-MM-dd`, `DELETE /{id}` *(chỉ `Admin`)*
* **Chi tiết đơn hàng (`/api/orderdetails`):** `GET`, `GET /by-order/{orderId}`, `GET /{id}` (`Admin,Cashier`); `POST`, `PUT /{id}`, `DELETE /{id}` *(chỉ `Admin`)*

### API Buổi 5 (ADO.NET, Stored Procedure & `SqlTransaction`)
* **Sản phẩm ADO.NET (`/api/ado-products`):** `GET /barcode/{barcode}`, `GET /disconnected-cache`, `GET /filter-stock?minStock=...`, `GET /count-by-category`
* **Báo cáo Stored Procedure (`/api/Reports`):** `GET /revenue-by-cashier`, `GET /revenue-by-date-range?fromDate=...&toDate=...`, `GET /top5-selling-products`
* **Thanh toán POS ACID (`/api/Checkout`):** `POST /api/Checkout`, `DELETE /api/Checkout/cancel/{orderId}`

---

## 🚀 6. Hướng dẫn Chạy và Kiểm thử
1. *(Nếu tạo mới DB)* Chạy `Update-Database` trong PMC (hoặc `dotnet ef database update --project MiniSupermarket.API`).
2. Mở **SSMS** → chọn `NguyenXuanThanhOrganicFarmDb` → chạy `MiniSupermarket_Lab05/SqlScripts/Lab05_Tiet3_StoredProcedures.sql` (`F5`) để tạo 3 Stored Procedure.
3. Trong Visual Studio, đặt **Multiple startup projects** → **Start** cho cả `MiniSupermarket.API` và `MiniSupermarket.WinForms`, nhấn **F5**.
4. Kiểm thử **Buổi 5:**
   * Console Tiết 1: `dotnet run --project MiniSupermarket_Lab05\Lab05_Tiet1_AdoNet`
   * Console Tiết 4: `dotnet run --project MiniSupermarket_Lab05\Lab05_Tiet4_Transaction`
   * Swagger UI (`https://localhost:7128/swagger`): test 3 nhóm `AdoProduct`, `Reports`, `Checkout`.
5. Kiểm thử **Buổi 4:** Đăng nhập `FormLogin` với `admin01 / 123456`, `cashier01 / 123456`, `ware01 / 123456`.

---

## 👨‍💻 7. Tác giả
* **Họ tên sinh viên:** Nguyễn Xuân Thành
* **Mã sinh viên:** `2124110201`
* **Lớp học phần:** `CCQ2411F`
