using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedProductsData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 1, "8936000000001", 1, 35000m, "Cải bó xôi hữu cơ Đà Lạt (500g)", 50 },
                    { 2, "8936000000002", 2, 145000m, "Táo Envy hữu cơ New Zealand (1kg)", 30 },
                    { 3, "8936000000003", 3, 125000m, "Thịt ba rọi heo thảo mộc (500g)", 25 },
                    { 4, "8936000000004", 4, 55000m, "Trứng gà ta thả vườn hữu cơ (Hộp 10 quả)", 40 },
                    { 5, "8936000000005", 5, 95000m, "Gạo lứt huyết rồng hữu cơ (Túi 2kg)", 60 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5);
        }
    }
}
