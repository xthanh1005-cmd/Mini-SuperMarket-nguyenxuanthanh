using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data {
    // DbContext đại diện cho phiên làm việc với cơ sở dữ liệu SQL Server
    public class SupermarketDbContext : DbContext {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options) { }

        // Khai báo các bảng dữ liệu ánh xạ từ Model (6 bảng chuẩn)
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        // Cấu hình dữ liệu mồi ban đầu (Data Seeding) & ràng buộc khóa ngoại
        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Customer)
                .WithMany()
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(od => od.Order)
                .WithMany(o => o.OrderDetails)
                .HasForeignKey(od => od.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(od => od.Product)
                .WithMany()
                .HasForeignKey(od => od.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Nạp sẵn 6 danh mục ban đầu vào SQL Server ngay khi tạo bảng
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Rau củ hữu cơ", Description = "Rau ăn lá, củ quả trồng chuẩn hữu cơ không hóa chất" },
                new Category { CategoryId = 2, CategoryName = "Trái cây sạch", Description = "Trái cây theo mùa đạt chuẩn VietGAP, GlobalGAP, hữu cơ" },
                new Category { CategoryId = 3, CategoryName = "Thịt & Cá hữu cơ", Description = "Thịt heo, thịt gà thảo mộc, cá sạch nuôi tự nhiên" },
                new Category { CategoryId = 4, CategoryName = "Sữa & Trứng sạch", Description = "Sữa tươi hữu cơ, sữa hạt, trứng gà thả vườn" },
                new Category { CategoryId = 5, CategoryName = "Hạt & Thực phẩm khô", Description = "Ngũ cốc, hạt dinh dưỡng, gạo lứt, gia vị tự nhiên" },
                new Category { CategoryId = 6, CategoryName = "Đồ uống & Trà thảo mộc", Description = "Trà hữu cơ, nước ép nguyên chất, mật ong rừng tự nhiên" }
            );

            // Nạp sẵn 6 khách hàng mẫu vào SQL Server
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "Quận 1, TP. HCM", MembershipRank = "Vàng", RewardPoints = 150 },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "Quận 3, TP. HCM", MembershipRank = "Bạc", RewardPoints = 50 },
                new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "Quận Gò Vấp, TP. HCM", MembershipRank = "Chuẩn", RewardPoints = 10 },
                new Customer { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "Quận Bình Thạnh, TP. HCM", MembershipRank = "Bạch Kim", RewardPoints = 520 },
                new Customer { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "Quận Phú Nhuận, TP. HCM", MembershipRank = "Bạc", RewardPoints = 80 },
                new Customer { CustomerId = 6, CustomerName = "Đặng Minh Khôi", PhoneNumber = "0937112233", Address = "TP. Thủ Đức, TP. HCM", MembershipRank = "Vàng", RewardPoints = 210 }
            );

            // Nạp sẵn 15 sản phẩm mẫu Organic Farm vào SQL Server
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "8936000000001", ProductName = "Cải bó xôi hữu cơ Đà Lạt (500g)", Price = 35000m, StockQuantity = 50, CategoryId = 1 },
                new Product { ProductId = 2, Barcode = "8936000000002", ProductName = "Táo Envy hữu cơ New Zealand (1kg)", Price = 145000m, StockQuantity = 30, CategoryId = 2 },
                new Product { ProductId = 3, Barcode = "8936000000003", ProductName = "Thịt ba rọi heo thảo mộc (500g)", Price = 125000m, StockQuantity = 25, CategoryId = 3 },
                new Product { ProductId = 4, Barcode = "8936000000004", ProductName = "Trứng gà ta thả vườn hữu cơ (Hộp 10 quả)", Price = 55000m, StockQuantity = 40, CategoryId = 4 },
                new Product { ProductId = 5, Barcode = "8936000000005", ProductName = "Gạo lứt huyết rồng hữu cơ (Túi 2kg)", Price = 95000m, StockQuantity = 60, CategoryId = 5 },
                new Product { ProductId = 6, Barcode = "8936000000006", ProductName = "Cà chua bi hữu cơ Đà Lạt (500g)", Price = 42000m, StockQuantity = 45, CategoryId = 1 },
                new Product { ProductId = 7, Barcode = "8936000000007", ProductName = "Bông cải xanh hữu cơ (500g)", Price = 48000m, StockQuantity = 35, CategoryId = 1 },
                new Product { ProductId = 8, Barcode = "8936000000008", ProductName = "Bơ sáp Đắk Lắk chuẩn VietGAP (1kg)", Price = 65000m, StockQuantity = 40, CategoryId = 2 },
                new Product { ProductId = 9, Barcode = "8936000000009", ProductName = "Cam sành hữu cơ Hàm Yên (1kg)", Price = 52000m, StockQuantity = 55, CategoryId = 2 },
                new Product { ProductId = 10, Barcode = "8936000000010", ProductName = "Ức gà thả vườn hữu cơ (500g)", Price = 89000m, StockQuantity = 30, CategoryId = 3 },
                new Product { ProductId = 11, Barcode = "8936000000011", ProductName = "Phi lê cá hồi Na Uy tươi sạch (300g)", Price = 185000m, StockQuantity = 20, CategoryId = 3 },
                new Product { ProductId = 12, Barcode = "8936000000012", ProductName = "Sữa tươi thanh trùng hữu cơ không đường (900ml)", Price = 62000m, StockQuantity = 45, CategoryId = 4 },
                new Product { ProductId = 13, Barcode = "8936000000013", ProductName = "Sữa hạt óc chó hạnh nhân hữu cơ (Hộp 1L)", Price = 78000m, StockQuantity = 35, CategoryId = 4 },
                new Product { ProductId = 14, Barcode = "8936000000014", ProductName = "Hạt chia hữu cơ nhập khẩu Úc (500g)", Price = 135000m, StockQuantity = 50, CategoryId = 5 },
                new Product { ProductId = 15, Barcode = "8936000000015", ProductName = "Yến mạch cán dẹt hữu cơ (Túi 1kg)", Price = 110000m, StockQuantity = 40, CategoryId = 5 }
            );

            // Nạp sẵn 6 tài khoản mẫu (Mật khẩu mặc định: 123456)
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    Username = "admin",
                    PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92",
                    FullName = "Quản trị viên Organic Farm",
                    Role = "Admin",
                    IsActive = true
                },
                new User
                {
                    UserId = 2,
                    Username = "cashier",
                    PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92",
                    FullName = "Nhân viên Thu ngân",
                    Role = "Cashier",
                    IsActive = true
                },
                new User
                {
                    UserId = 3,
                    Username = "cashier2",
                    PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92",
                    FullName = "Nguyễn Thị Lan",
                    Role = "Cashier",
                    IsActive = true
                },
                new User
                {
                    UserId = 4,
                    Username = "cashier3",
                    PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92",
                    FullName = "Trần Minh Quân",
                    Role = "Cashier",
                    IsActive = true
                },
                new User
                {
                    UserId = 5,
                    Username = "manager",
                    PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92",
                    FullName = "Lê Hoàng Phúc",
                    Role = "Admin",
                    IsActive = true
                },
                new User
                {
                    UserId = 6,
                    Username = "cashier4",
                    PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92",
                    FullName = "Phạm Thu Hà",
                    Role = "Cashier",
                    IsActive = true
                }
            );

            // Nạp sẵn 6 đơn hàng mẫu
            modelBuilder.Entity<Order>().HasData(
                new Order
                {
                    OrderId = 1,
                    OrderDate = new DateTime(2026, 12, 12, 9, 0, 0),
                    CustomerId = 1,
                    UserId = 2,
                    TotalAmount = 70000m,
                    Status = "Hoàn thành",
                    Note = "Đơn hàng rau củ hữu cơ"
                },
                new Order
                {
                    OrderId = 2,
                    OrderDate = new DateTime(2026, 12, 12, 10, 30, 0),
                    CustomerId = 2,
                    UserId = 1,
                    TotalAmount = 145000m,
                    Status = "Hoàn thành",
                    Note = "Đơn hàng trái cây sạch"
                },
                new Order
                {
                    OrderId = 3,
                    OrderDate = new DateTime(2026, 12, 12, 11, 15, 0),
                    CustomerId = 3,
                    UserId = 3,
                    TotalAmount = 125000m,
                    Status = "Hoàn thành",
                    Note = "Đơn hàng thịt thảo mộc"
                },
                new Order
                {
                    OrderId = 4,
                    OrderDate = new DateTime(2026, 12, 12, 13, 45, 0),
                    CustomerId = 4,
                    UserId = 4,
                    TotalAmount = 110000m,
                    Status = "Hoàn thành",
                    Note = "Đơn hàng trứng gà hữu cơ"
                },
                new Order
                {
                    OrderId = 5,
                    OrderDate = new DateTime(2026, 12, 12, 14, 20, 0),
                    CustomerId = 5,
                    UserId = 5,
                    TotalAmount = 190000m,
                    Status = "Hoàn thành",
                    Note = "Đơn hàng gạo lứt hữu cơ"
                },
                new Order
                {
                    OrderId = 6,
                    OrderDate = new DateTime(2026, 12, 12, 15, 10, 0),
                    CustomerId = 6,
                    UserId = 6,
                    TotalAmount = 185000m,
                    Status = "Hoàn thành",
                    Note = "Đơn hàng cá hồi tươi sạch"
                }
            );

            // Nạp sẵn 6 chi tiết đơn hàng mẫu
            modelBuilder.Entity<OrderDetail>().HasData(
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 2, UnitPrice = 35000m, SubTotal = 70000m },
                new OrderDetail { OrderDetailId = 2, OrderId = 2, ProductId = 2, Quantity = 1, UnitPrice = 145000m, SubTotal = 145000m },
                new OrderDetail { OrderDetailId = 3, OrderId = 3, ProductId = 3, Quantity = 1, UnitPrice = 125000m, SubTotal = 125000m },
                new OrderDetail { OrderDetailId = 4, OrderId = 4, ProductId = 4, Quantity = 2, UnitPrice = 55000m, SubTotal = 110000m },
                new OrderDetail { OrderDetailId = 5, OrderId = 5, ProductId = 5, Quantity = 2, UnitPrice = 95000m, SubTotal = 190000m },
                new OrderDetail { OrderDetailId = 6, OrderId = 6, ProductId = 11, Quantity = 1, UnitPrice = 185000m, SubTotal = 185000m }
            );
        }
    }
}
