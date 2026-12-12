using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedSixRowsPerTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[] { 6, "Đồ uống & Trà thảo mộc", "Trà hữu cơ, nước ép nguyên chất, mật ong rừng tự nhiên" });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 4, "Quận Bình Thạnh, TP. HCM", "Phạm Hồng Nhung", "Bạch Kim", "0988456789", 520 },
                    { 5, "Quận Phú Nhuận, TP. HCM", "Võ Thành Nam", "Bạc", "0909567890", 80 },
                    { 6, "TP. Thủ Đức, TP. HCM", "Đặng Minh Khôi", "Vàng", "0937112233", 210 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 3, "Nguyễn Thị Lan", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "cashier2" },
                    { 4, "Trần Minh Quân", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "cashier3" },
                    { 5, "Lê Hoàng Phúc", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Admin", "manager" },
                    { 6, "Phạm Thu Hà", true, "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", "Cashier", "cashier4" }
                });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1,
                columns: new[] { "Note", "TotalAmount" },
                values: new object[] { "Đơn hàng rau củ hữu cơ", 70000m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2,
                columns: new[] { "Note", "TotalAmount" },
                values: new object[] { "Đơn hàng trái cây sạch", 145000m });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CustomerId", "Note", "OrderDate", "Status", "TotalAmount", "UserId" },
                values: new object[,]
                {
                    { 3, 3, "Đơn hàng thịt thảo mộc", new DateTime(2026, 12, 12, 11, 15, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 125000m, 3 },
                    { 4, 4, "Đơn hàng trứng gà hữu cơ", new DateTime(2026, 12, 12, 13, 45, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 110000m, 4 },
                    { 5, 5, "Đơn hàng gạo lứt hữu cơ", new DateTime(2026, 12, 12, 14, 20, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 190000m, 5 },
                    { 6, 6, "Đơn hàng cá hồi tươi sạch", new DateTime(2026, 12, 12, 15, 10, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 185000m, 6 }
                });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 2,
                column: "OrderId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 3,
                column: "OrderId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 4,
                column: "OrderId",
                value: 4);

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "OrderId", "ProductId", "Quantity", "SubTotal", "UnitPrice" },
                values: new object[,]
                {
                    { 5, 5, 5, 2, 190000m, 95000m },
                    { 6, 6, 11, 1, 185000m, 185000m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 2,
                column: "OrderId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 3,
                column: "OrderId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 4,
                column: "OrderId",
                value: 2);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 6);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1,
                columns: new[] { "Note", "TotalAmount" },
                values: new object[] { "Đơn hàng rau củ & trái cây hữu cơ", 215000m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2,
                columns: new[] { "Note", "TotalAmount" },
                values: new object[] { "Đơn hàng thực phẩm sáng", 235000m });

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6);
        }
    }
}
