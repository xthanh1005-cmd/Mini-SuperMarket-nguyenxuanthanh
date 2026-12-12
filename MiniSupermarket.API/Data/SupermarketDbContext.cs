using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data {
    // DbContext đại diện cho phiên làm việc với cơ sở dữ liệu SQL Server
    public class SupermarketDbContext : DbContext {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options) { }

        // Khai báo các bảng dữ liệu ánh xạ từ Model
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }

        // Cấu hình dữ liệu mồi ban đầu (Data Seeding)
        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            base.OnModelCreating(modelBuilder);

            // Nạp sẵn 5 danh mục ban đầu vào SQL Server ngay khi tạo bảng
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Rau củ hữu cơ", Description = "Rau ăn lá, củ quả trồng chuẩn hữu cơ không hóa chất" },
                new Category { CategoryId = 2, CategoryName = "Trái cây sạch", Description = "Trái cây theo mùa đạt chuẩn VietGAP, GlobalGAP, hữu cơ" },
                new Category { CategoryId = 3, CategoryName = "Thịt & Cá hữu cơ", Description = "Thịt heo, thịt gà thảo mộc, cá sạch nuôi tự nhiên" },
                new Category { CategoryId = 4, CategoryName = "Sữa & Trứng sạch", Description = "Sữa tươi hữu cơ, sữa hạt, trứng gà thả vườn" },
                new Category { CategoryId = 5, CategoryName = "Hạt & Thực phẩm khô", Description = "Ngũ cốc, hạt dinh dưỡng, gạo lứt, gia vị tự nhiên" }
            );

            // Nạp sẵn 3 khách hàng mẫu vào SQL Server
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "Quận 1, TP. HCM", MembershipRank = "Vàng", RewardPoints = 150 },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "Quận 3, TP. HCM", MembershipRank = "Bạc", RewardPoints = 50 },
                new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "Quận Gò Vấp, TP. HCM", MembershipRank = "Chuẩn", RewardPoints = 10 }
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
        }
    }
}
