# 🌿 HỆ THỐNG QUẢN LÝ BÁN HÀNG VÀ TỒN KHO — CỬA HÀNG THỰC PHẨM SẠCH ORGANIC FARM

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: `229162`)  
> **Bài thực hành:** Buổi 3 – Tích hợp SQL Server, Entity Framework Core Code-First, Migrations & Hoàn thiện CRUD các phân hệ (`Categories`, `Products`, `Customers`)

## Cấu trúc solution

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)
Dự án được tổ chức theo mô hình Client - Server gồm 2 project độc lập trong cùng một Solution:
* **`MiniSupermarket.API` (Backend):** Dự án ASP.NET Core Web API (.NET 9.0) sử dụng **Entity Framework Core Code-First** kết nối **Microsoft SQL Server**, xử lý nghiệp vụ bất đồng bộ (`async`/`await` + LINQ) và cung cấp các RESTful API chuẩn hóa (`GET`, `POST`, `PUT`, `DELETE`, `Search`, lọc theo nhóm hàng).
* **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 9.0) đóng vai trò giao diện quản lý tại quầy, sử dụng `HttpClient` và `System.Net.Http.Json` giao tiếp với Web API và đồng bộ dữ liệu trực tiếp lên `DataGridView`.

`AuthController` cung cấp endpoint `POST /api/auth/login`. Tài khoản mẫu phục vụ bài thực hành:

## 🛠️ 2. Công nghệ & Công cụ Sử dụng
* **Ngôn ngữ & Nền tảng:** C# (`.NET 9.0`)
* **Backend:** ASP.NET Core Web API, Entity Framework Core 9 (`Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Design`, `Microsoft.EntityFrameworkCore.Tools`), LINQ, `async`/`await`, Dependency Injection
* **Cơ sở dữ liệu:** Microsoft SQL Server / LocalDB (`NguyenXuanThanhOrganicFarmDb`)
* **Frontend:** Windows Forms App (`.NET 9.0`), `System.Net.Http.Json`
* **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore`)
* **Môi trường phát triển:** Visual Studio 2022 / 2026 & SQL Server Management Studio (SSMS)

## Chạy ứng dụng

## 📂 3. Cấu trúc Solution & Các phân hệ đã hoàn thành
```text
Mini-SuperMarket-nguyenxuanthanh/
│
├── MiniSupermarket.API/                          # Dự án Backend Web API
│   ├── Data/
│   │   └── SupermarketDbContext.cs               # DbContext & Data Seeding (Categories, Products, Customers)
│   ├── Migrations/
│   │   └── ...                                   # EF Core Migrations khởi tạo CSDL & dữ liệu mồi
│   ├── Models/
│   │   ├── Category.cs                           # Thực thể Nhóm hàng Organic Farm (1 - N với Product)
│   │   ├── Product.cs                            # Thực thể Sản phẩm thực phẩm sạch
│   │   └── Customer.cs                           # Thực thể Khách hàng thân thiết
│   ├── Controllers/
│   │   ├── CategoriesController.cs               # API CRUD & Tìm kiếm Nhóm hàng (EF Core Async)
│   │   ├── ProductsController.cs                 # API CRUD, Tìm kiếm & Lọc Sản phẩm (EF Core Async + Include)
│   │   └── CustomersController.cs                # API CRUD, Tìm kiếm & Kiểm tra trùng SĐT (EF Core Async)
│   ├── appsettings.json                          # Chuỗi kết nối SQL Server / LocalDB & cấu hình JWT
│   └── Program.cs                                # Đăng ký DbContext (DI), Controllers & Swagger UI
│
├── MiniSupermarket.WinForms/                     # Dự án Frontend Windows Forms
│   ├── FormCategoryManagement.cs                 # Giao diện Quản lý Nhóm hàng (CRUD & Search)
│   ├── FormProductManagement.cs                  # Giao diện Quản lý Sản phẩm (CRUD, Search & Lọc theo Nhóm hàng)
│   ├── FormCustomerManagement.cs                 # Giao diện Quản lý Khách hàng (CRUD & Search)
│   └── Program.cs                                # Điểm khởi chạy ứng dụng WinForms
│
└── README.md                                     # Tài liệu mô tả dự án
```

---

## 🗄️ 4. Cơ sở dữ liệu & Entity Framework Core Code-First

### Các bảng đã ánh xạ & dữ liệu mồi (Data Seeding)
1. **`Categories`**: Lưu nhóm hàng thực phẩm sạch Organic Farm (nạp sẵn 5 danh mục: *Rau củ hữu cơ*, *Trái cây sạch*, *Thịt & Cá hữu cơ*, *Sữa & Trứng sạch*, *Hạt & Thực phẩm khô*).
2. **`Products`**: Lưu thông tin sản phẩm (`Barcode`, `ProductName`, `Price`, `StockQuantity`), liên kết khóa ngoại `CategoryId` tới bảng `Categories` (nạp sẵn 5 sản phẩm mẫu Organic Farm).
3. **`Customers`**: Lưu thông tin khách hàng thân thiết (`CustomerName`, `PhoneNumber`, `Address`, `RewardPoints`, `MembershipRank`), nạp sẵn 3 khách hàng mẫu.

### Cấu hình chuỗi kết nối (`appsettings.json`)
Chuỗi kết nối mặc định trong `MiniSupermarket.API/appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=NguyenXuanThanhOrganicFarmDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```
> *Lưu ý:* Nếu chạy trên máy có SQL Server Default Instance (`localhost`) hoặc máy phòng máy dùng tài khoản `sa` / SQL Express, có thể cập nhật `DefaultConnection` sang `Server=localhost;...` hoặc `Server=.;Database=NguyenXuanThanhOrganicFarmDb;User Id=sa;Password=123456;MultipleActiveResultSets=true;TrustServerCertificate=True` (hoặc `Server=.\SQLEXPRESS`).

### Lệnh EF Core Migrations (Package Manager Console)
Đảm bảo **Default project** trỏ vào `MiniSupermarket.API`:
```powershell
Add-Migration InitialCreateDatabase
Update-Database
```

---

## 🔌 5. Danh sách API Endpoints

### Nhóm hàng (`/api/categories`)
| Phương thức | Endpoint | Mô tả |
| :--- | :--- | :--- |
| `GET` | `/api/categories` | Lấy toàn bộ danh mục từ SQL Server |
| `GET` | `/api/categories/{id}` | Lấy chi tiết danh mục theo ID |
| `GET` | `/api/categories/search?keyword=...` | Tìm kiếm danh mục theo tên |
| `POST` | `/api/categories` | Thêm mới danh mục |
| `PUT` | `/api/categories/{id}` | Cập nhật thông tin danh mục |
| `DELETE` | `/api/categories/{id}` | Xóa danh mục |

### Sản phẩm (`/api/products`)
| Phương thức | Endpoint | Mô tả |
| :--- | :--- | :--- |
| `GET` | `/api/products` | Lấy toàn bộ sản phẩm kèm thông tin nhóm hàng |
| `GET` | `/api/products/{id}` | Lấy chi tiết sản phẩm theo ID |
| `GET` | `/api/products/search?keyword=...` | Tìm kiếm sản phẩm theo tên hoặc mã vạch (`Barcode`) |
| `GET` | `/api/products/by-category/{categoryId}` | Lọc sản phẩm theo nhóm hàng |
| `POST` | `/api/products` | Thêm mới sản phẩm (kiểm tra trùng mã vạch & khóa ngoại `CategoryId`) |
| `PUT` | `/api/products/{id}` | Cập nhật thông tin sản phẩm |
| `DELETE` | `/api/products/{id}` | Xóa sản phẩm |

### Khách hàng (`/api/customers`)
| Phương thức | Endpoint | Mô tả |
| :--- | :--- | :--- |
| `GET` | `/api/customers` | Lấy toàn bộ khách hàng từ SQL Server |
| `GET` | `/api/customers/{id}` | Lấy chi tiết khách hàng theo ID |
| `GET` | `/api/customers/search?keyword=...` | Tìm kiếm khách hàng theo tên hoặc số điện thoại |
| `POST` | `/api/customers` | Thêm khách hàng mới (kiểm tra trùng `PhoneNumber`) |
| `PUT` | `/api/customers/{id}` | Cập nhật thông tin, điểm tích lũy & hạng thẻ |
| `DELETE` | `/api/customers/{id}` | Xóa khách hàng |

---

## 🚀 6. Hướng dẫn Chạy và Kiểm thử Dự án
1. Mở tệp `.sln` bằng Visual Studio.
2. Nhấp chuột phải vào tên **Solution** → chọn **Properties**.
3. Chọn mục **Startup Project** → tích chọn **Multiple startup projects**.
4. Thiết lập cột **Action** cho cả 2 project thành **Start**:
   * `MiniSupermarket.API` → **Start**
   * `MiniSupermarket.WinForms` → **Start**
5. Nhấn **Apply** → **OK**, sau đó nhấn **F5** để khởi chạy đồng thời Web API (Swagger UI) và giao diện WinForms.

> **Lưu ý:** Có thể chuyển đổi Form khởi chạy mặc định (`FormProductManagement`, `FormCategoryManagement`, `FormCustomerManagement`) trong `MiniSupermarket.WinForms/Program.cs`. Đảm bảo cổng HTTPS trong `BaseAddress` (`https://localhost:7128/api/`) trùng khớp với `MiniSupermarket.API/Properties/launchSettings.json`.

---

## 👨‍💻 7. Tác giả
* **Họ tên sinh viên:** Nguyễn Xuân Thành
* **Mã sinh viên:** `2124110201`
* **Lớp học phần:** `CCQ2411F`
