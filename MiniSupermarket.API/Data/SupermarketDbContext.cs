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

            // Nạp sẵn 15 danh mục ban đầu vào SQL Server ngay khi tạo bảng
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Rau củ hữu cơ", Description = "Rau ăn lá, củ quả trồng chuẩn hữu cơ không hóa chất" },
                new Category { CategoryId = 2, CategoryName = "Trái cây sạch", Description = "Trái cây theo mùa đạt chuẩn VietGAP, GlobalGAP, hữu cơ" },
                new Category { CategoryId = 3, CategoryName = "Thịt & Cá hữu cơ", Description = "Thịt heo, thịt gà thảo mộc, cá sạch nuôi tự nhiên" },
                new Category { CategoryId = 4, CategoryName = "Sữa & Trứng sạch", Description = "Sữa tươi hữu cơ, sữa hạt, trứng gà thả vườn" },
                new Category { CategoryId = 5, CategoryName = "Hạt & Thực phẩm khô", Description = "Ngũ cốc, hạt dinh dưỡng, gạo lứt, gia vị tự nhiên" },
                new Category { CategoryId = 6, CategoryName = "Đồ uống & Trà thảo mộc", Description = "Trà hữu cơ, nước ép nguyên chất, mật ong rừng tự nhiên" },
                new Category { CategoryId = 7, CategoryName = "Thực phẩm chay hữu cơ", Description = "Đậu hũ non, nấm tươi, chả chay làm từ thực vật sạch" },
                new Category { CategoryId = 8, CategoryName = "Gia vị & Nước chấm sạch", Description = "Nước mắm truyền thống, muối hồng, dầu ép lạnh nguyên chất" },
                new Category { CategoryId = 9, CategoryName = "Bánh & Đồ ăn vặt lành mạnh", Description = "Bánh gạo lứt, thanh ngũ cốc, trái cây sấy không đường" },
                new Category { CategoryId = 10, CategoryName = "Hải sản sạch đánh bắt tự nhiên", Description = "Tôm sú, mực ống, cá biển cấp đông chuẩn sạch" },
                new Category { CategoryId = 11, CategoryName = "Mật ong & Đặc sản vùng miền", Description = "Mật ong hoa cà phê, tinh bột nghệ, phấn hoa tự nhiên" },
                new Category { CategoryId = 12, CategoryName = "Ngũ cốc & Bột dinh dưỡng", Description = "Bột ngũ cốc nguyên cám, granola, bột đậu xanh hữu cơ" },
                new Category { CategoryId = 13, CategoryName = "Rau gia vị & Thảo mộc tươi", Description = "Hành lá, ngò rí, húng quế, sả, gừng trồng sạch" },
                new Category { CategoryId = 14, CategoryName = "Thực phẩm cho mẹ và bé", Description = "Cháo dinh dưỡng, phô mai tách muối, bột ăn dặm hữu cơ" },
                new Category { CategoryId = 15, CategoryName = "Nông sản sấy khô & Đóng gói", Description = "Nấm hương khô, mộc nhĩ, đậu đen xanh lòng, đỗ đỏ" }
            );

            // Nạp sẵn 15 khách hàng mẫu vào SQL Server (Địa chỉ chuẩn hóa 2 cấp sau sáp nhập 01/07/2025)
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "12 Nguyễn Huệ, Phường Sài Gòn, TP. Hồ Chí Minh", MembershipRank = "Vàng", RewardPoints = 150 },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "45 Võ Văn Tần, Phường Xuân Hòa, TP. Hồ Chí Minh", MembershipRank = "Bạc", RewardPoints = 50 },
                new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "88 Quang Trung, Phường Gò Vấp, TP. Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 10 },
                new Customer { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "125 Điện Biên Phủ, Phường Gia Định, TP. Hồ Chí Minh", MembershipRank = "Bạch Kim", RewardPoints = 520 },
                new Customer { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "64 Phan Xích Long, Phường Cầu Kiệu, TP. Hồ Chí Minh", MembershipRank = "Bạc", RewardPoints = 80 },
                new Customer { CustomerId = 6, CustomerName = "Đặng Minh Khôi", PhoneNumber = "0937112233", Address = "210 Võ Văn Ngân, Phường Thủ Đức, TP. Hồ Chí Minh", MembershipRank = "Vàng", RewardPoints = 210 },
                new Customer { CustomerId = 7, CustomerName = "Hoàng Thị Mai", PhoneNumber = "0912345671", Address = "35 Trần Hưng Đạo, Phường An Đông, TP. Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 25 },
                new Customer { CustomerId = 8, CustomerName = "Bùi Đức Thắng", PhoneNumber = "0912345672", Address = "102 Nguyễn Thị Thập, Phường Tân Mỹ, TP. Hồ Chí Minh", MembershipRank = "Bạc", RewardPoints = 95 },
                new Customer { CustomerId = 9, CustomerName = "Ngô Bảo Ngọc", PhoneNumber = "0912345673", Address = "78 Ba Tháng Hai, Phường Hòa Hưng, TP. Hồ Chí Minh", MembershipRank = "Vàng", RewardPoints = 310 },
                new Customer { CustomerId = 10, CustomerName = "Đỗ Quang Huy", PhoneNumber = "0912345674", Address = "156 Cộng Hòa, Phường Tân Bình, TP. Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 15 },
                new Customer { CustomerId = 11, CustomerName = "Vũ Thảo Vy", PhoneNumber = "0912345675", Address = "29 Lũy Bán Bích, Phường Tân Phú, TP. Hồ Chí Minh", MembershipRank = "Bạch Kim", RewardPoints = 640 },
                new Customer { CustomerId = 12, CustomerName = "Lý Minh Tuấn", PhoneNumber = "0912345676", Address = "91 Tên Lửa, Phường An Lạc, TP. Hồ Chí Minh", MembershipRank = "Bạc", RewardPoints = 60 },
                new Customer { CustomerId = 13, CustomerName = "Trương Ngọc Ánh", PhoneNumber = "0912345677", Address = "54 Nguyễn Ái Quốc, Phường Tam Hiệp, Tỉnh Đồng Nai", MembershipRank = "Vàng", RewardPoints = 180 },
                new Customer { CustomerId = 14, CustomerName = "Phan Quốc Bảo", PhoneNumber = "0912345678", Address = "180 Cách Mạng Tháng Tám, Phường Thủ Dầu Một, TP. Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 30 },
                new Customer { CustomerId = 15, CustomerName = "Dương Thanh Trúc", PhoneNumber = "0912345679", Address = "23 Trần Phú, Phường Xuân Hương - Đà Lạt, Tỉnh Lâm Đồng", MembershipRank = "Bạc", RewardPoints = 110 }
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

            // Nạp sẵn 15 tài khoản mẫu phân quyền RBAC Buổi 4 (Mật khẩu ban đầu: 123456, SHA-256)
            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "admin01", PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", FullName = "Nguyễn Quản Trị", Role = "Admin", IsActive = true },
                new User { UserId = 2, Username = "admin02", PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", FullName = "Trần Giám Đốc", Role = "Admin", IsActive = true },
                new User { UserId = 3, Username = "cashier01", PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", FullName = "Lê Thu Ngân", Role = "Cashier", IsActive = true },
                new User { UserId = 4, Username = "cashier02", PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", FullName = "Phạm Bán Hàng", Role = "Cashier", IsActive = true },
                new User { UserId = 5, Username = "cashier03", PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", FullName = "Hoàng Thu Ngân", Role = "Cashier", IsActive = true },
                new User { UserId = 6, Username = "cashier04", PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", FullName = "Vũ Thị Quầy", Role = "Cashier", IsActive = true },
                new User { UserId = 7, Username = "cashier05", PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", FullName = "Đỗ Bán Lẻ", Role = "Cashier", IsActive = true },
                new User { UserId = 8, Username = "ware01", PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", FullName = "Ngô Quản Kho", Role = "Warehouse", IsActive = true },
                new User { UserId = 9, Username = "ware02", PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", FullName = "Bùi Kiểm Kê", Role = "Warehouse", IsActive = true },
                new User { UserId = 10, Username = "ware03", PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", FullName = "Dương Thủ Kho", Role = "Warehouse", IsActive = true },
                new User { UserId = 11, Username = "ware04", PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", FullName = "Lý Nhập Hàng", Role = "Warehouse", IsActive = true },
                new User { UserId = 12, Username = "admin_backup", PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", FullName = "Đặng Hỗ Trợ", Role = "Admin", IsActive = true },
                new User { UserId = 13, Username = "cashier06", PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", FullName = "Hồ Ca Chiều", Role = "Cashier", IsActive = true },
                new User { UserId = 14, Username = "ware05", PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", FullName = "Trương Vận Chuyển", Role = "Warehouse", IsActive = true },
                new User { UserId = 15, Username = "supervisor", PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", FullName = "Mai Giám Sát", Role = "Admin", IsActive = true }
            );

            // Nạp sẵn 15 đơn hàng mẫu
            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, OrderDate = new DateTime(2026, 12, 12, 9, 0, 0), CustomerId = 1, UserId = 2, TotalAmount = 70000m, Status = "Hoàn thành", Note = "Đơn hàng rau củ hữu cơ" },
                new Order { OrderId = 2, OrderDate = new DateTime(2026, 12, 12, 10, 30, 0), CustomerId = 2, UserId = 1, TotalAmount = 145000m, Status = "Hoàn thành", Note = "Đơn hàng trái cây sạch" },
                new Order { OrderId = 3, OrderDate = new DateTime(2026, 12, 12, 11, 15, 0), CustomerId = 3, UserId = 3, TotalAmount = 125000m, Status = "Hoàn thành", Note = "Đơn hàng thịt thảo mộc" },
                new Order { OrderId = 4, OrderDate = new DateTime(2026, 12, 12, 13, 45, 0), CustomerId = 4, UserId = 4, TotalAmount = 110000m, Status = "Hoàn thành", Note = "Đơn hàng trứng gà hữu cơ" },
                new Order { OrderId = 5, OrderDate = new DateTime(2026, 12, 12, 14, 20, 0), CustomerId = 5, UserId = 5, TotalAmount = 190000m, Status = "Hoàn thành", Note = "Đơn hàng gạo lứt hữu cơ" },
                new Order { OrderId = 6, OrderDate = new DateTime(2026, 12, 12, 15, 10, 0), CustomerId = 6, UserId = 6, TotalAmount = 185000m, Status = "Hoàn thành", Note = "Đơn hàng cá hồi tươi sạch" },
                new Order { OrderId = 7, OrderDate = new DateTime(2026, 12, 12, 15, 25, 0), CustomerId = 7, UserId = 7, TotalAmount = 84000m, Status = "Hoàn thành", Note = "Đơn hàng cà chua bi hữu cơ" },
                new Order { OrderId = 8, OrderDate = new DateTime(2026, 12, 12, 15, 40, 0), CustomerId = 8, UserId = 8, TotalAmount = 96000m, Status = "Hoàn thành", Note = "Đơn hàng bông cải xanh" },
                new Order { OrderId = 9, OrderDate = new DateTime(2026, 12, 12, 15, 55, 0), CustomerId = 9, UserId = 9, TotalAmount = 130000m, Status = "Hoàn thành", Note = "Đơn hàng bơ sáp Đắk Lắk" },
                new Order { OrderId = 10, OrderDate = new DateTime(2026, 12, 12, 16, 10, 0), CustomerId = 10, UserId = 10, TotalAmount = 156000m, Status = "Hoàn thành", Note = "Đơn hàng cam sành Hàm Yên" },
                new Order { OrderId = 11, OrderDate = new DateTime(2026, 12, 12, 16, 20, 0), CustomerId = 11, UserId = 11, TotalAmount = 178000m, Status = "Hoàn thành", Note = "Đơn hàng ức gà thả vườn" },
                new Order { OrderId = 12, OrderDate = new DateTime(2026, 12, 12, 16, 30, 0), CustomerId = 12, UserId = 12, TotalAmount = 124000m, Status = "Hoàn thành", Note = "Đơn hàng sữa tươi hữu cơ" },
                new Order { OrderId = 13, OrderDate = new DateTime(2026, 12, 12, 16, 40, 0), CustomerId = 13, UserId = 13, TotalAmount = 156000m, Status = "Hoàn thành", Note = "Đơn hàng sữa hạt óc chó" },
                new Order { OrderId = 14, OrderDate = new DateTime(2026, 12, 12, 16, 50, 0), CustomerId = 14, UserId = 14, TotalAmount = 135000m, Status = "Hoàn thành", Note = "Đơn hàng hạt chia Úc" },
                new Order { OrderId = 15, OrderDate = new DateTime(2026, 12, 12, 17, 0, 0), CustomerId = 15, UserId = 15, TotalAmount = 220000m, Status = "Hoàn thành", Note = "Đơn hàng yến mạch hữu cơ" }
            );

            // Nạp sẵn 15 chi tiết đơn hàng mẫu
            modelBuilder.Entity<OrderDetail>().HasData(
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 2, UnitPrice = 35000m, SubTotal = 70000m },
                new OrderDetail { OrderDetailId = 2, OrderId = 2, ProductId = 2, Quantity = 1, UnitPrice = 145000m, SubTotal = 145000m },
                new OrderDetail { OrderDetailId = 3, OrderId = 3, ProductId = 3, Quantity = 1, UnitPrice = 125000m, SubTotal = 125000m },
                new OrderDetail { OrderDetailId = 4, OrderId = 4, ProductId = 4, Quantity = 2, UnitPrice = 55000m, SubTotal = 110000m },
                new OrderDetail { OrderDetailId = 5, OrderId = 5, ProductId = 5, Quantity = 2, UnitPrice = 95000m, SubTotal = 190000m },
                new OrderDetail { OrderDetailId = 6, OrderId = 6, ProductId = 11, Quantity = 1, UnitPrice = 185000m, SubTotal = 185000m },
                new OrderDetail { OrderDetailId = 7, OrderId = 7, ProductId = 6, Quantity = 2, UnitPrice = 42000m, SubTotal = 84000m },
                new OrderDetail { OrderDetailId = 8, OrderId = 8, ProductId = 7, Quantity = 2, UnitPrice = 48000m, SubTotal = 96000m },
                new OrderDetail { OrderDetailId = 9, OrderId = 9, ProductId = 8, Quantity = 2, UnitPrice = 65000m, SubTotal = 130000m },
                new OrderDetail { OrderDetailId = 10, OrderId = 10, ProductId = 9, Quantity = 3, UnitPrice = 52000m, SubTotal = 156000m },
                new OrderDetail { OrderDetailId = 11, OrderId = 11, ProductId = 10, Quantity = 2, UnitPrice = 89000m, SubTotal = 178000m },
                new OrderDetail { OrderDetailId = 12, OrderId = 12, ProductId = 12, Quantity = 2, UnitPrice = 62000m, SubTotal = 124000m },
                new OrderDetail { OrderDetailId = 13, OrderId = 13, ProductId = 13, Quantity = 2, UnitPrice = 78000m, SubTotal = 156000m },
                new OrderDetail { OrderDetailId = 14, OrderId = 14, ProductId = 14, Quantity = 1, UnitPrice = 135000m, SubTotal = 135000m },
                new OrderDetail { OrderDetailId = 15, OrderId = 15, ProductId = 15, Quantity = 2, UnitPrice = 110000m, SubTotal = 220000m }
            );
        }
    }
}
