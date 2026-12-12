# 🌿 HỆ THỐNG QUẢN LÝ BÁN HÀNG VÀ TỒN KHO — CỬA HÀNG THỰC PHẨM SẠCH ORGANIC FARM

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: `229162`)  
> **Đề tài:** Phát triển Phần mềm Quản lý Bán hàng và Tồn kho theo mô hình Client - Server — Cửa hàng Thực phẩm Sạch Organic Farm  
> **Nội dung đã hoàn thành:** Hoàn thiện mô hình 6 bảng chuẩn (`Users`, `Categories`, `Products`, `Customers`, `Orders`, `OrderDetails`) với SQL Server, EF Core Code-First, Migrations, Data Seeding, JWT Bearer Authentication & Phân quyền (`Admin` / `Cashier`)

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)
Dự án được tổ chức theo mô hình Client - Server gồm 2 project độc lập trong cùng một Solution:
* **`MiniSupermarket.API` (Backend):** Dự án ASP.NET Core Web API (`.NET 9.0`) sử dụng **Entity Framework Core Code-First** kết nối **Microsoft SQL Server / LocalDB**, truy vấn bất đồng bộ (`async`/`await` + LINQ), xác thực người dùng bằng **JWT Bearer Token** (`HS256`) kết hợp SQL Server (`Users`) và phân quyền `[Authorize(Roles = ...)]`.
* **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (`.NET 9.0`) khởi chạy từ `FormLogin`, sau khi đăng nhập sẽ mở `FormMain` điều hướng đầy đủ 5 phân hệ quản lý: **Danh mục**, **Sản phẩm**, **Khách hàng**, **Đơn hàng (POS)** và **Tài khoản** (chỉ Admin).

---

## 🛠️ 2. Công nghệ & Công cụ Sử dụng
* **Ngôn ngữ & Nền tảng:** C# (`.NET 9.0`)
* **Backend:** ASP.NET Core Web API, Entity Framework Core `9.0.6` (`SqlServer`, `Design`, `Tools`), LINQ, `async`/`await`, Dependency Injection
* **Bảo mật & Phân quyền:** `Microsoft.AspNetCore.Authentication.JwtBearer`, `System.IdentityModel.Tokens.Jwt`, băm mật khẩu SHA-256
* **Cơ sở dữ liệu:** Microsoft SQL Server LocalDB (`(localdb)\MSSQLLocalDB`, Database: `NguyenXuanThanhOrganicFarmDb`)
* **Frontend:** Windows Forms App (`.NET 9.0`), `HttpClient`, `System.Net.Http.Json`
* **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore`) có hỗ trợ nút **Authorize (Bearer JWT)**
* **Môi trường phát triển:** Visual Studio 2022 / 2026 & SQL Server Management Studio (SSMS)

---

## 📂 3. Cấu trúc Solution & Các thành phần chính
```text
Mini-SuperMarket-nguyenxuanthanh/
│
├── MiniSupermarket.API/                                  # Dự án Backend Web API
│   ├── Data/
│   │   └── SupermarketDbContext.cs                       # DbContext 6 bảng & Data Seeding đầy đủ
│   ├── Migrations/
│   │   └── ...                                           # EF Core Migrations khởi tạo 6 bảng & dữ liệu mẫu
│   ├── Models/
│   │   ├── Category.cs                                   # Thực thể Nhóm hàng (1 - N với Product)
│   │   ├── Product.cs                                    # Thực thể Sản phẩm thực phẩm sạch
│   │   ├── Customer.cs                                   # Thực thể Khách hàng thân thiết
│   │   ├── User.cs                                       # Thực thể Tài khoản người dùng (Admin / Cashier)
│   │   ├── Order.cs                                      # Thực thể Hóa đơn bán hàng (liên kết Customer & User)
│   │   └── OrderDetail.cs                                # Thực thể Chi tiết hóa đơn (liên kết Order & Product)
│   ├── Controllers/
│   │   ├── AuthController.cs                             # API Đăng nhập đối chiếu bảng Users & sinh JWT
│   │   ├── UsersController.cs                            # API CRUD & Tìm kiếm Tài khoản (Chỉ Admin)
│   │   ├── CategoriesController.cs                       # API CRUD & Tìm kiếm Nhóm hàng
│   │   ├── ProductsController.cs                         # API CRUD, Tìm kiếm & Lọc Sản phẩm theo Nhóm hàng
│   │   ├── CustomersController.cs                        # API CRUD, Tìm kiếm & Kiểm tra trùng SĐT Khách hàng
│   │   ├── OrdersController.cs                           # API Tạo đơn hàng (trừ kho, tích điểm), Tra cứu & Xóa đơn
│   │   └── OrderDetailsController.cs                     # API CRUD Chi tiết đơn hàng & đồng bộ tổng tiền/tồn kho
│   ├── appsettings.json                                  # Chuỗi kết nối SQL Server/LocalDB & JwtSettings:Secret
│   └── Program.cs                                        # Cấu hình DbContext (DI), JWT Authentication & Swagger UI
│
├── MiniSupermarket.WinForms/                             # Dự án Frontend Windows Forms
│   ├── SessionManager.cs                                 # Lưu JWT Token, UserId, Họ tên, Role & ApiClientService
│   ├── FormLogin.cs                                      # Giao diện Đăng nhập hệ thống (chạy đầu tiên)
│   ├── FormMain.cs                                       # Giao diện chính điều hướng 5 phân hệ & Đăng xuất
│   ├── FormCategoryManagement.cs                         # Giao diện Quản lý Nhóm hàng
│   ├── FormProductManagement.cs                          # Giao diện Quản lý Sản phẩm
│   ├── FormCustomerManagement.cs                         # Giao diện Quản lý Khách hàng
│   ├── FormOrderManagement.cs                            # Giao diện Bán hàng (POS) & Xem chi tiết Hóa đơn
│   ├── FormUserManagement.cs                             # Giao diện Quản lý Tài khoản (Chỉ Admin)
│   └── Program.cs                                        # Điểm khởi chạy ứng dụng (Application.Run(new FormLogin()))
│
└── README.md                                             # Tài liệu mô tả dự án
```

---

## 🔐 4. Tài khoản mẫu & Quy tắc Phân quyền
| Tên đăng nhập | Mật khẩu | Vai trò (`Role`) | Quyền hạn trên hệ thống |
| :--- | :--- | :--- | :--- |
| `admin` | `123456` | `Admin` | Toàn quyền Xem, Thêm, Sửa, **Xóa** (Danh mục, Sản phẩm, Khách hàng, Đơn hàng, Chi tiết đơn) và **Quản lý Tài khoản (`Users`)** |
| `cashier` | `123456` | `Cashier` | Được phép Xem, Thêm, Sửa và Lập đơn hàng bán lẻ; **không có quyền Xóa** và không truy cập được mục Quản lý Tài khoản |

---

## 🗄️ 5. Cơ sở dữ liệu 6 bảng chuẩn & EF Core Code-First

### Sơ đồ 6 bảng & dữ liệu mồi (Data Seeding — mỗi bảng 15 dòng)
1. **`Categories` (15 danh mục Organic Farm):** Đầy đủ các nhóm hàng thực phẩm sạch từ rau củ, trái cây, thịt cá, sữa trứng, hạt khô đến đồ uống, đồ chay, gia vị, hải sản, mẹ & bé.
2. **`Products` (15 sản phẩm Organic Farm):** Đầy đủ các mặt hàng thực phẩm sạch gắn khóa ngoại `CategoryId`.
3. **`Customers` (15 khách hàng mẫu):** Lưu thông tin thành viên, số điện thoại, điểm tích lũy (`RewardPoints`) và hạng thẻ (`MembershipRank`).
4. **`Users` (15 tài khoản mẫu):** `admin`, `manager`, `admin2` (`Admin`) và `cashier`–`cashier12` (`Cashier`, mật khẩu mặc định `123456`, băm SHA-256).
5. **`Orders` (15 hóa đơn mẫu):** Lưu ngày lập, tổng tiền, trạng thái, ghi chú, khóa ngoại `CustomerId` và `UserId`.
6. **`OrderDetails` (15 chi tiết hóa đơn mẫu):** Lưu sản phẩm, số lượng, đơn giá và thành tiền gắn với `OrderId` và `ProductId`.

### Lệnh EF Core Migrations (Package Manager Console)
Đảm bảo **Default project** trỏ vào `MiniSupermarket.API`:
```powershell
Add-Migration SeedFifteenRowsPerTable
Update-Database
```

---

## 🔌 6. Danh sách API Endpoints

* **Xác thực:** `POST /api/auth/login`
* **Tài khoản (`/api/users`, chỉ `Admin`):** `GET`, `GET /{id}`, `GET /search?keyword=...`, `POST`, `PUT /{id}`, `DELETE /{id}`
* **Nhóm hàng (`/api/categories`):** `GET`, `GET /{id}`, `GET /search?keyword=...`, `POST`, `PUT /{id}`, `DELETE /{id}` *(chỉ `Admin`)*
* **Sản phẩm (`/api/products`):** `GET`, `GET /{id}`, `GET /search?keyword=...`, `GET /by-category/{categoryId}`, `POST`, `PUT /{id}`, `DELETE /{id}` *(chỉ `Admin`)*
* **Khách hàng (`/api/customers`, `Admin,Cashier`):** `GET`, `GET /{id}`, `GET /search?keyword=...`, `POST`, `PUT /{id}`, `DELETE /{id}` *(chỉ `Admin`)*
* **Đơn hàng (`/api/orders`, `Admin,Cashier`):** `GET`, `GET /{id}`, `GET /search?keyword=...`, `POST`, `PUT /{id}`, `DELETE /{id}` *(chỉ `Admin`)*
* **Chi tiết đơn hàng (`/api/orderdetails`, `Admin,Cashier`):** `GET`, `GET /by-order/{orderId}`, `GET /{id}`, `POST`, `PUT /{id}`, `DELETE /{id}` *(chỉ `Admin`)*

---

## 🚀 7. Hướng dẫn Chạy và Kiểm thử Dự án
1. Chạy `Add-Migration AddUsersOrdersOrderDetails` và `Update-Database` trong **Package Manager Console** (`Default project: MiniSupermarket.API`) để tạo thêm 3 bảng `Users`, `Orders`, `OrderDetails` cùng dữ liệu mẫu.
2. Nhấp chuột phải vào **Solution** → **Properties** → **Multiple startup projects** → đặt **Start** cho cả `MiniSupermarket.API` và `MiniSupermarket.WinForms`.
3. Nhấn **F5** để chạy, đăng nhập tại `FormLogin` (`admin / 123456` hoặc `cashier / 123456`) và trải nghiệm đầy đủ 5 phân hệ trong `FormMain`.

---

## 👨‍💻 8. Tác giả
* **Họ tên sinh viên:** Nguyễn Xuân Thành
* **Mã sinh viên:** `2124110201`
* **Lớp học phần:** `CCQ2411F`
