using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class AddMoreSeedProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 6, "8936000000006", 1, 42000m, "Cà chua bi hữu cơ Đà Lạt (500g)", 45 },
                    { 7, "8936000000007", 1, 48000m, "Bông cải xanh hữu cơ (500g)", 35 },
                    { 8, "8936000000008", 2, 65000m, "Bơ sáp Đắk Lắk chuẩn VietGAP (1kg)", 40 },
                    { 9, "8936000000009", 2, 52000m, "Cam sành hữu cơ Hàm Yên (1kg)", 55 },
                    { 10, "8936000000010", 3, 89000m, "Ức gà thả vườn hữu cơ (500g)", 30 },
                    { 11, "8936000000011", 3, 185000m, "Phi lê cá hồi Na Uy tươi sạch (300g)", 20 },
                    { 12, "8936000000012", 4, 62000m, "Sữa tươi thanh trùng hữu cơ không đường (900ml)", 45 },
                    { 13, "8936000000013", 4, 78000m, "Sữa hạt óc chó hạnh nhân hữu cơ (Hộp 1L)", 35 },
                    { 14, "8936000000014", 5, 135000m, "Hạt chia hữu cơ nhập khẩu Úc (500g)", 50 },
                    { 15, "8936000000015", 5, 110000m, "Yến mạch cán dẹt hữu cơ (Túi 1kg)", 40 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15);
        }
    }
}
