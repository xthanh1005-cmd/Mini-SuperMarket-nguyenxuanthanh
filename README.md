# 🌿 HỆ THỐNG QUẢN LÝ BÁN HÀNG VÀ TỒN KHO — CỬA HÀNG THỰC PHẨM SẠCH ORGANIC FARM

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: `229162`)  
> **Đề tài:** Phát triển Phần mềm Quản lý Bán hàng và Tồn kho theo mô hình Client - Server — Cửa hàng Thực phẩm Sạch Organic Farm  
> **Nội dung đã hoàn thành:** Tích hợp SQL Server & Entity Framework Core Code-First, Migrations, Data Seeding, Xác thực JWT Bearer & Phân quyền theo vai trò (`Admin` / `Cashier`), cùng đầy đủ 3 phân hệ CRUD (`Categories`, `Products`, `Customers`)
> BÀI GIẢNG THỰC HÀNH BUỔI 3: TÍCH HỢP SQL SERVER VÀ ENTITY FRAMEWORK CORE CODE-FIRST (BACKEND & WINFORMS CLIENT)


---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)
Dự án được tổ chức theo mô hình Client - Server gồm 2 project độc lập trong cùng một Solution:
* **`MiniSupermarket.API` (Backend):** Dự án ASP.NET Core Web API (`.NET 9.0`) sử dụng **Entity Framework Core Code-First** kết nối **Microsoft SQL Server / LocalDB**, truy vấn bất đồng bộ (`async`/`await` + LINQ), xác thực người dùng bằng **JWT Bearer Token** (`HS256`) và phân quyền `[Authorize(Roles = ...)]`.
* **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (`.NET 9.0`) khởi chạy từ màn hình đăng nhập `FormLogin`, sau khi xác thực thành công sẽ mở `FormMain` với thanh điều hướng bên trái tới 3 màn hình quản lý (**Danh mục**, **Sản phẩm**, **Khách hàng**) và áp dụng phân quyền theo vai trò.

---

## 🛠️ 2. Công nghệ & Công cụ Sử dụng
* **Ngôn ngữ & Nền tảng:** C# (`.NET 9.0`)
* **Backend:** ASP.NET Core Web API, Entity Framework Core `9.0.6` (`SqlServer`, `Design`, `Tools`), LINQ, `async`/`await`, Dependency Injection
* **Bảo mật & Phân quyền:** `Microsoft.AspNetCore.Authentication.JwtBearer`, `System.IdentityModel.Tokens.Jwt`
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
│   │   └── SupermarketDbContext.cs                       # DbContext & Data Seeding (5 Danh mục, 15 Sản phẩm, 3 Khách hàng)
│   ├── Migrations/
│   │   ├── 20261212072802_InitialCreateDatabase.cs       # Tạo bảng Categories, Products, Customers + dữ liệu mẫu
│   │   ├── 20261212073310_SeedProductsData.cs            # Nạp 5 sản phẩm mẫu Organic Farm đầu tiên
│   │   └── 20261212081520_AddMoreSeedProducts.cs         # Bổ sung 10 sản phẩm mẫu (tổng 15 sản phẩm)
│   ├── Models/
│   │   ├── Category.cs                                   # Thực thể Nhóm hàng Organic Farm (quan hệ 1 - N với Product)
│   │   ├── Product.cs                                    # Thực thể Sản phẩm thực phẩm sạch
│   │   └── Customer.cs                                   # Thực thể Khách hàng thân thiết
│   ├── Controllers/
│   │   ├── AuthController.cs                             # API Đăng nhập & sinh JWT Token (/api/auth/login)
│   │   ├── CategoriesController.cs                       # API CRUD, Tìm kiếm Nhóm hàng & kiểm tra phân quyền
│   │   ├── ProductsController.cs                         # API CRUD, Tìm kiếm & Lọc Sản phẩm theo Nhóm hàng
│   │   └── CustomersController.cs                        # API CRUD, Tìm kiếm & Kiểm tra trùng SĐT Khách hàng
│   ├── appsettings.json                                  # Chuỗi kết nối SQL Server/LocalDB & JwtSettings:Secret
│   └── Program.cs                                        # Cấu hình DbContext (DI), JWT Authentication & Swagger UI
│
├── MiniSupermarket.WinForms/                             # Dự án Frontend Windows Forms
│   ├── SessionManager.cs                                 # Lưu JWT Token, Role & gọi API đăng nhập (ApiClientService)
│   ├── FormLogin.cs                                      # Giao diện Đăng nhập hệ thống (chạy đầu tiên)
│   ├── FormMain.cs                                       # Giao diện chính chứa Sidebar điều hướng 3 phân hệ & Đăng xuất
│   ├── FormCategoryManagement.cs                         # Giao diện Quản lý Nhóm hàng (CRUD & Search)
│   ├── FormProductManagement.cs                          # Giao diện Quản lý Sản phẩm (CRUD, Search & Lọc nhóm hàng)
│   ├── FormCustomerManagement.cs                         # Giao diện Quản lý Khách hàng (CRUD & Search)
│   └── Program.cs                                        # Điểm khởi chạy ứng dụng (Application.Run(new FormLogin()))
│
└── README.md                                             # Tài liệu mô tả dự án
```

---

## 🔐 4. Tài khoản mẫu & Quy tắc Phân quyền
| Tên đăng nhập | Mật khẩu | Vai trò (`Role`) | Quyền hạn trên hệ thống |
| :--- | :--- | :--- | :--- |
| `admin` | `123456` | `Admin` | Toàn quyền Xem, Thêm, Sửa và **Xóa** ở cả 3 phân hệ (**Danh mục**, **Sản phẩm**, **Khách hàng**) |
| `cashier` | `123456` | `Cashier` | Được phép Xem, Thêm và Sửa; **không có quyền Xóa** (nút Xóa bị khóa trên WinForms và API chặn `403 Forbidden`) |

---

## 🗄️ 5. Cơ sở dữ liệu & Entity Framework Core Code-First

### Các bảng đã ánh xạ & dữ liệu mồi (Data Seeding)
1. **`Categories` (5 danh mục Organic Farm):** *Rau củ hữu cơ*, *Trái cây sạch*, *Thịt & Cá hữu cơ*, *Sữa & Trứng sạch*, *Hạt & Thực phẩm khô*.
2. **`Products` (15 sản phẩm Organic Farm):** Chia đều 3 sản phẩm cho mỗi nhóm hàng (`CategoryId` 1–5), có mã vạch (`Barcode`), giá bán (`decimal(18,2)`) và số lượng tồn kho (`StockQuantity`).
3. **`Customers` (3 khách hàng mẫu):** Lưu thông tin thành viên, số điện thoại, địa chỉ, điểm tích lũy (`RewardPoints`) và hạng thẻ (`MembershipRank`: *Chuẩn*, *Bạc*, *Vàng*, *Bạch Kim*).

### Cấu hình chuỗi kết nối (`MiniSupermarket.API/appsettings.json`)
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=NguyenXuanThanhOrganicFarmDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```
> *Lưu ý:* Nếu chạy trên máy có SQL Server Default Instance (`localhost`) hoặc máy phòng máy dùng tài khoản `sa` / SQL Express, có thể cập nhật `DefaultConnection` sang `Server=localhost;...` hoặc `Server=.;Database=NguyenXuanThanhOrganicFarmDb;User Id=sa;Password=123456;MultipleActiveResultSets=true;TrustServerCertificate=True` (hoặc `Server=.\SQLEXPRESS`).

### Lịch sử Migrations (Package Manager Console)
Đảm bảo **Default project** trỏ vào `MiniSupermarket.API`:
```powershell
Add-Migration InitialCreateDatabase
Add-Migration SeedProductsData
Add-Migration AddMoreSeedProducts
Update-Database
```

---

## 🔌 6. Danh sách API Endpoints

### Xác thực (`/api/auth`)
| Phương thức | Endpoint | Phân quyền | Mô tả |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/auth/login` | Công khai | Đăng nhập (`admin` / `cashier`) và nhận JWT Bearer Token |

### Nhóm hàng (`/api/categories`)
| Phương thức | Endpoint | Phân quyền | Mô tả |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/categories` | Công khai | Lấy toàn bộ danh mục từ SQL Server |
| `GET` | `/api/categories/{id}` | Công khai | Lấy chi tiết danh mục theo ID |
| `GET` | `/api/categories/search?keyword=...` | Công khai | Tìm kiếm danh mục theo tên |
| `POST` | `/api/categories` | Công khai | Thêm mới danh mục |
| `PUT` | `/api/categories/{id}` | Công khai | Cập nhật thông tin danh mục |
| `DELETE` | `/api/categories/{id}` | `Admin` | Xóa danh mục |
| `GET` | `/api/categories/admin-dashboard` | `Admin` | Endpoint kiểm tra quyền Admin |
| `GET` | `/api/categories/staff-pos` | `Admin,Cashier` | Endpoint kiểm tra quyền Admin / Thu ngân |

### Sản phẩm (`/api/products`)
| Phương thức | Endpoint | Phân quyền | Mô tả |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/products` | Công khai | Lấy toàn bộ sản phẩm kèm tên nhóm hàng |
| `GET` | `/api/products/{id}` | Công khai | Lấy chi tiết sản phẩm theo ID |
| `GET` | `/api/products/search?keyword=...` | Công khai | Tìm kiếm sản phẩm theo tên hoặc mã vạch (`Barcode`) |
| `GET` | `/api/products/by-category/{categoryId}` | Công khai | Lọc sản phẩm theo nhóm hàng |
| `POST` | `/api/products` | Công khai | Thêm mới sản phẩm (kiểm tra trùng `Barcode` & khóa ngoại `CategoryId`) |
| `PUT` | `/api/products/{id}` | Công khai | Cập nhật thông tin sản phẩm |
| `DELETE` | `/api/products/{id}` | `Admin` | Xóa sản phẩm |

### Khách hàng (`/api/customers`) *(Yêu cầu đăng nhập `Admin` hoặc `Cashier`)*
| Phương thức | Endpoint | Phân quyền | Mô tả |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/customers` | `Admin,Cashier` | Lấy toàn bộ khách hàng từ SQL Server |
| `GET` | `/api/customers/{id}` | `Admin,Cashier` | Lấy chi tiết khách hàng theo ID |
| `GET` | `/api/customers/search?keyword=...` | `Admin,Cashier` | Tìm kiếm khách hàng theo tên hoặc số điện thoại |
| `POST` | `/api/customers` | `Admin,Cashier` | Thêm khách hàng mới (kiểm tra trùng `PhoneNumber`) |
| `PUT` | `/api/customers/{id}` | `Admin,Cashier` | Cập nhật thông tin, điểm tích lũy & hạng thẻ |
| `DELETE` | `/api/customers/{id}` | `Admin` | Xóa khách hàng |

---

## 🚀 7. Hướng dẫn Chạy và Kiểm thử Dự án
1. Mở tệp `.sln` bằng Visual Studio.
2. Nhấp chuột phải vào tên **Solution** → chọn **Properties** → **Startup Project** → tích chọn **Multiple startup projects**.
3. Thiết lập cột **Action** cho cả 2 project thành **Start**:
   * `MiniSupermarket.API` → **Start**
   * `MiniSupermarket.WinForms` → **Start**
4. Nhấn **Apply** → **OK**, sau đó nhấn **F5** để khởi chạy đồng thời Web API (Swagger UI tại `https://localhost:7128`) và giao diện WinForms.
5. Ở màn hình **Đăng nhập (`FormLogin`)**, đăng nhập với `admin` / `123456` hoặc `cashier` / `123456` để vào `FormMain`, sử dụng thanh menu bên trái để chuyển qua lại giữa **Danh mục**, **Sản phẩm** và **Khách hàng**.

---

## 👨‍💻 8. Tác giả
* **Họ tên sinh viên:** Nguyễn Xuân Thành
* **Mã sinh viên:** `2124110201`
* **Lớp học phần:** `CCQ2411F`
