using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedFifteenRowsPerTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 7, "Thực phẩm chay hữu cơ", "Đậu hũ non, nấm tươi, chả chay làm từ thực vật sạch" },
                    { 8, "Gia vị & Nước chấm sạch", "Nước mắm truyền thống, muối hồng, dầu ép lạnh nguyên chất" },
                    { 9, "Bánh & Đồ ăn vặt lành mạnh", "Bánh gạo lứt, thanh ngũ cốc, trái cây sấy không đường" },
                    { 10, "Hải sản sạch đánh bắt tự nhiên", "Tôm sú, mực ống, cá biển cấp đông chuẩn sạch" },
                    { 11, "Mật ong & Đặc sản vùng miền", "Mật ong hoa cà phê, tinh bột nghệ, phấn hoa tự nhiên" },
                    { 12, "Ngũ cốc & Bột dinh dưỡng", "Bột ngũ cốc nguyên cám, granola, bột đậu xanh hữu cơ" },
                    { 13, "Rau gia vị & Thảo mộc tươi", "Hành lá, ngò rí, húng quế, sả, gừng trồng sạch" },
                    { 14, "Thực phẩm cho mẹ và bé", "Cháo dinh dưỡng, phô mai tách muối, bột ăn dặm hữu cơ" },
                    { 15, "Nông sản sấy khô & Đóng gói", "Nấm hương khô, mộc nhĩ, đậu đen xanh lòng, đỗ đỏ" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 7, "Quận 5, TP. HCM", "Hoàng Thị Mai", "Chuẩn", "0912345671", 25 },
                    { 8, "Quận 7, TP. HCM", "Bùi Đức Thắng", "Bạc", "0912345672", 95 },
                    { 9, "Quận 10, TP. HCM", "Ngô Bảo Ngọc", "Vàng", "0912345673", 310 },
                    { 10, "Quận Tân Bình, TP. HCM", "Đỗ Quang Huy", "Chuẩn", "0912345674", 15 },
                    { 11, "Quận Tân Phú, TP. HCM", "Vũ Thảo Vy", "Bạch Kim", "0912345675", 640 },
                    { 12, "Quận Bình Tân, TP. HCM", "Lý Minh Tuấn", "Bạc", "0912345676", 60 },
                    { 13, "Quận 4, TP. HCM", "Trương Ngọc Ánh", "Vàng", "0912345677", 180 },
                    { 14, "Quận 8, TP. HCM", "Phan Quốc Bảo", "Chuẩn", "0912345678", 30 },
                    { 15, "Huyện Nhà Bè, TP. HCM", "Dương Thanh Trúc", "Bạc", "0912345679", 110 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 7, "Võ Minh Tâm", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "cashier5" },
                    { 8, "Đoàn Thanh Hương", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "cashier6" },
                    { 9, "Bùi Gia Kiệt", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "cashier7" },
                    { 10, "Hồ Phương Thảo", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "cashier8" },
                    { 11, "Mai Văn Dũng", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "cashier9" },
                    { 12, "Tạ Kim Oanh", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "cashier10" },
                    { 13, "Lâm Hữu Tài", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "cashier11" },
                    { 14, "Chu Bảo Châu", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "cashier12" },
                    { 15, "Nguyễn Xuân Thành", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Admin", "admin2" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CustomerId", "Note", "OrderDate", "Status", "TotalAmount", "UserId" },
                values: new object[,]
                {
                    { 7, 7, "Đơn hàng cà chua bi hữu cơ", new DateTime(2026, 12, 12, 15, 25, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 84000m, 7 },
                    { 8, 8, "Đơn hàng bông cải xanh", new DateTime(2026, 12, 12, 15, 40, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 96000m, 8 },
                    { 9, 9, "Đơn hàng bơ sáp Đắk Lắk", new DateTime(2026, 12, 12, 15, 55, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 130000m, 9 },
                    { 10, 10, "Đơn hàng cam sành Hàm Yên", new DateTime(2026, 12, 12, 16, 10, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 156000m, 10 },
                    { 11, 11, "Đơn hàng ức gà thả vườn", new DateTime(2026, 12, 12, 16, 20, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 178000m, 11 },
                    { 12, 12, "Đơn hàng sữa tươi hữu cơ", new DateTime(2026, 12, 12, 16, 30, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 124000m, 12 },
                    { 13, 13, "Đơn hàng sữa hạt óc chó", new DateTime(2026, 12, 12, 16, 40, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 156000m, 13 },
                    { 14, 14, "Đơn hàng hạt chia Úc", new DateTime(2026, 12, 12, 16, 50, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 135000m, 14 },
                    { 15, 15, "Đơn hàng yến mạch hữu cơ", new DateTime(2026, 12, 12, 17, 0, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 220000m, 15 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "OrderId", "ProductId", "Quantity", "SubTotal", "UnitPrice" },
                values: new object[,]
                {
                    { 7, 7, 6, 2, 84000m, 42000m },
                    { 8, 8, 7, 2, 96000m, 48000m },
                    { 9, 9, 8, 2, 130000m, 65000m },
                    { 10, 10, 9, 3, 156000m, 52000m },
                    { 11, 11, 10, 2, 178000m, 89000m },
                    { 12, 12, 12, 2, 124000m, 62000m },
                    { 13, 13, 13, 2, 156000m, 78000m },
                    { 14, 14, 14, 1, 135000m, 135000m },
                    { 15, 15, 15, 2, 220000m, 110000m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 15);
        }
    }
}
