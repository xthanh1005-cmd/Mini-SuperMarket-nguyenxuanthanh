using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class UpdateUsersRBACAndCustomerAddresses2025 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            const string defaultPasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92";

            // Cập nhật địa chỉ 15 khách hàng theo đơn vị hành chính 2 cấp mới nhất (từ 01/07/2025)
            migrationBuilder.UpdateData(table: "Customers", keyColumn: "CustomerId", keyValue: 1, column: "Address", value: "12 Nguyễn Huệ, Phường Sài Gòn, TP. Hồ Chí Minh");
            migrationBuilder.UpdateData(table: "Customers", keyColumn: "CustomerId", keyValue: 2, column: "Address", value: "45 Võ Văn Tần, Phường Xuân Hòa, TP. Hồ Chí Minh");
            migrationBuilder.UpdateData(table: "Customers", keyColumn: "CustomerId", keyValue: 3, column: "Address", value: "88 Quang Trung, Phường Gò Vấp, TP. Hồ Chí Minh");
            migrationBuilder.UpdateData(table: "Customers", keyColumn: "CustomerId", keyValue: 4, column: "Address", value: "125 Điện Biên Phủ, Phường Gia Định, TP. Hồ Chí Minh");
            migrationBuilder.UpdateData(table: "Customers", keyColumn: "CustomerId", keyValue: 5, column: "Address", value: "64 Phan Xích Long, Phường Cầu Kiệu, TP. Hồ Chí Minh");
            migrationBuilder.UpdateData(table: "Customers", keyColumn: "CustomerId", keyValue: 6, column: "Address", value: "210 Võ Văn Ngân, Phường Thủ Đức, TP. Hồ Chí Minh");
            migrationBuilder.UpdateData(table: "Customers", keyColumn: "CustomerId", keyValue: 7, column: "Address", value: "35 Trần Hưng Đạo, Phường An Đông, TP. Hồ Chí Minh");
            migrationBuilder.UpdateData(table: "Customers", keyColumn: "CustomerId", keyValue: 8, column: "Address", value: "102 Nguyễn Thị Thập, Phường Tân Mỹ, TP. Hồ Chí Minh");
            migrationBuilder.UpdateData(table: "Customers", keyColumn: "CustomerId", keyValue: 9, column: "Address", value: "78 Ba Tháng Hai, Phường Hòa Hưng, TP. Hồ Chí Minh");
            migrationBuilder.UpdateData(table: "Customers", keyColumn: "CustomerId", keyValue: 10, column: "Address", value: "156 Cộng Hòa, Phường Tân Bình, TP. Hồ Chí Minh");
            migrationBuilder.UpdateData(table: "Customers", keyColumn: "CustomerId", keyValue: 11, column: "Address", value: "29 Lũy Bán Bích, Phường Tân Phú, TP. Hồ Chí Minh");
            migrationBuilder.UpdateData(table: "Customers", keyColumn: "CustomerId", keyValue: 12, column: "Address", value: "91 Tên Lửa, Phường An Lạc, TP. Hồ Chí Minh");
            migrationBuilder.UpdateData(table: "Customers", keyColumn: "CustomerId", keyValue: 13, column: "Address", value: "54 Nguyễn Ái Quốc, Phường Tam Hiệp, Tỉnh Đồng Nai");
            migrationBuilder.UpdateData(table: "Customers", keyColumn: "CustomerId", keyValue: 14, column: "Address", value: "180 Cách Mạng Tháng Tám, Phường Thủ Dầu Một, TP. Hồ Chí Minh");
            migrationBuilder.UpdateData(table: "Customers", keyColumn: "CustomerId", keyValue: 15, column: "Address", value: "23 Trần Phú, Phường Xuân Hương - Đà Lạt, Tỉnh Lâm Đồng");

            // Cập nhật 15 tài khoản mẫu phân quyền RBAC Buổi 4 (giữ nguyên UserId 1..15 để bảo toàn khóa ngoại Orders)
            migrationBuilder.UpdateData(table: "Users", keyColumn: "UserId", keyValue: 1, columns: new[] { "Username", "PasswordHash", "FullName", "Role", "IsActive" }, values: new object[] { "admin01", defaultPasswordHash, "Nguyễn Quản Trị", "Admin", true });
            migrationBuilder.UpdateData(table: "Users", keyColumn: "UserId", keyValue: 2, columns: new[] { "Username", "PasswordHash", "FullName", "Role", "IsActive" }, values: new object[] { "admin02", defaultPasswordHash, "Trần Giám Đốc", "Admin", true });
            migrationBuilder.UpdateData(table: "Users", keyColumn: "UserId", keyValue: 3, columns: new[] { "Username", "PasswordHash", "FullName", "Role", "IsActive" }, values: new object[] { "cashier01", defaultPasswordHash, "Lê Thu Ngân", "Cashier", true });
            migrationBuilder.UpdateData(table: "Users", keyColumn: "UserId", keyValue: 4, columns: new[] { "Username", "PasswordHash", "FullName", "Role", "IsActive" }, values: new object[] { "cashier02", defaultPasswordHash, "Phạm Bán Hàng", "Cashier", true });
            migrationBuilder.UpdateData(table: "Users", keyColumn: "UserId", keyValue: 5, columns: new[] { "Username", "PasswordHash", "FullName", "Role", "IsActive" }, values: new object[] { "cashier03", defaultPasswordHash, "Hoàng Thu Ngân", "Cashier", true });
            migrationBuilder.UpdateData(table: "Users", keyColumn: "UserId", keyValue: 6, columns: new[] { "Username", "PasswordHash", "FullName", "Role", "IsActive" }, values: new object[] { "cashier04", defaultPasswordHash, "Vũ Thị Quầy", "Cashier", true });
            migrationBuilder.UpdateData(table: "Users", keyColumn: "UserId", keyValue: 7, columns: new[] { "Username", "PasswordHash", "FullName", "Role", "IsActive" }, values: new object[] { "cashier05", defaultPasswordHash, "Đỗ Bán Lẻ", "Cashier", true });
            migrationBuilder.UpdateData(table: "Users", keyColumn: "UserId", keyValue: 8, columns: new[] { "Username", "PasswordHash", "FullName", "Role", "IsActive" }, values: new object[] { "ware01", defaultPasswordHash, "Ngô Quản Kho", "Warehouse", true });
            migrationBuilder.UpdateData(table: "Users", keyColumn: "UserId", keyValue: 9, columns: new[] { "Username", "PasswordHash", "FullName", "Role", "IsActive" }, values: new object[] { "ware02", defaultPasswordHash, "Bùi Kiểm Kê", "Warehouse", true });
            migrationBuilder.UpdateData(table: "Users", keyColumn: "UserId", keyValue: 10, columns: new[] { "Username", "PasswordHash", "FullName", "Role", "IsActive" }, values: new object[] { "ware03", defaultPasswordHash, "Dương Thủ Kho", "Warehouse", true });
            migrationBuilder.UpdateData(table: "Users", keyColumn: "UserId", keyValue: 11, columns: new[] { "Username", "PasswordHash", "FullName", "Role", "IsActive" }, values: new object[] { "ware04", defaultPasswordHash, "Lý Nhập Hàng", "Warehouse", true });
            migrationBuilder.UpdateData(table: "Users", keyColumn: "UserId", keyValue: 12, columns: new[] { "Username", "PasswordHash", "FullName", "Role", "IsActive" }, values: new object[] { "admin_backup", defaultPasswordHash, "Đặng Hỗ Trợ", "Admin", true });
            migrationBuilder.UpdateData(table: "Users", keyColumn: "UserId", keyValue: 13, columns: new[] { "Username", "PasswordHash", "FullName", "Role", "IsActive" }, values: new object[] { "cashier06", defaultPasswordHash, "Hồ Ca Chiều", "Cashier", true });
            migrationBuilder.UpdateData(table: "Users", keyColumn: "UserId", keyValue: 14, columns: new[] { "Username", "PasswordHash", "FullName", "Role", "IsActive" }, values: new object[] { "ware05", defaultPasswordHash, "Trương Vận Chuyển", "Warehouse", true });
            migrationBuilder.UpdateData(table: "Users", keyColumn: "UserId", keyValue: 15, columns: new[] { "Username", "PasswordHash", "FullName", "Role", "IsActive" }, values: new object[] { "supervisor", defaultPasswordHash, "Mai Giám Sát", "Admin", true });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            const string defaultPasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92";

            migrationBuilder.UpdateData(table: "Customers", keyColumn: "CustomerId", keyValue: 1, column: "Address", value: "12 Nguyễn Huệ, Phường Bến Nghé, TP. Hồ Chí Minh");
            migrationBuilder.UpdateData(table: "Customers", keyColumn: "CustomerId", keyValue: 2, column: "Address", value: "45 Võ Văn Tần, Phường Võ Thị Sáu, TP. Hồ Chí Minh");
            migrationBuilder.UpdateData(table: "Customers", keyColumn: "CustomerId", keyValue: 3, column: "Address", value: "88 Quang Trung, Phường 10, TP. Hồ Chí Minh");
            migrationBuilder.UpdateData(table: "Customers", keyColumn: "CustomerId", keyValue: 4, column: "Address", value: "125 Điện Biên Phủ, Phường 15, TP. Hồ Chí Minh");
            migrationBuilder.UpdateData(table: "Customers", keyColumn: "CustomerId", keyValue: 5, column: "Address", value: "64 Phan Xích Long, Phường 2, TP. Hồ Chí Minh");
            migrationBuilder.UpdateData(table: "Customers", keyColumn: "CustomerId", keyValue: 6, column: "Address", value: "210 Võ Văn Ngân, Phường Bình Thọ, TP. Hồ Chí Minh");
            migrationBuilder.UpdateData(table: "Customers", keyColumn: "CustomerId", keyValue: 7, column: "Address", value: "35 Trần Hưng Đạo, Phường 6, TP. Hồ Chí Minh");
            migrationBuilder.UpdateData(table: "Customers", keyColumn: "CustomerId", keyValue: 8, column: "Address", value: "102 Nguyễn Thị Thập, Phường Tân Phú, TP. Hồ Chí Minh");
            migrationBuilder.UpdateData(table: "Customers", keyColumn: "CustomerId", keyValue: 9, column: "Address", value: "78 Ba Tháng Hai, Phường 12, TP. Hồ Chí Minh");
            migrationBuilder.UpdateData(table: "Customers", keyColumn: "CustomerId", keyValue: 10, column: "Address", value: "156 Cộng Hòa, Phường 13, TP. Hồ Chí Minh");
            migrationBuilder.UpdateData(table: "Customers", keyColumn: "CustomerId", keyValue: 11, column: "Address", value: "29 Lũy Bán Bích, Phường Tân Thới Hòa, TP. Hồ Chí Minh");
            migrationBuilder.UpdateData(table: "Customers", keyColumn: "CustomerId", keyValue: 12, column: "Address", value: "91 Tên Lửa, Phường Bình Trị Đông B, TP. Hồ Chí Minh");
            migrationBuilder.UpdateData(table: "Customers", keyColumn: "CustomerId", keyValue: 13, column: "Address", value: "54 Nguyễn Ái Quốc, Phường Tân Tiến, Tỉnh Đồng Nai");
            migrationBuilder.UpdateData(table: "Customers", keyColumn: "CustomerId", keyValue: 14, column: "Address", value: "180 Cách Mạng Tháng Tám, Phường Phú Cường, Tỉnh Bình Dương");
            migrationBuilder.UpdateData(table: "Customers", keyColumn: "CustomerId", keyValue: 15, column: "Address", value: "23 Trần Phú, Phường 3, Tỉnh Lâm Đồng");

            migrationBuilder.UpdateData(table: "Users", keyColumn: "UserId", keyValue: 1, columns: new[] { "Username", "PasswordHash", "FullName", "Role", "IsActive" }, values: new object[] { "admin", defaultPasswordHash, "Quản trị viên Organic Farm", "Admin", true });
            migrationBuilder.UpdateData(table: "Users", keyColumn: "UserId", keyValue: 2, columns: new[] { "Username", "PasswordHash", "FullName", "Role", "IsActive" }, values: new object[] { "cashier", defaultPasswordHash, "Nhân viên Thu ngân", "Cashier", true });
            migrationBuilder.UpdateData(table: "Users", keyColumn: "UserId", keyValue: 3, columns: new[] { "Username", "PasswordHash", "FullName", "Role", "IsActive" }, values: new object[] { "cashier2", defaultPasswordHash, "Nguyễn Thị Lan", "Cashier", true });
            migrationBuilder.UpdateData(table: "Users", keyColumn: "UserId", keyValue: 4, columns: new[] { "Username", "PasswordHash", "FullName", "Role", "IsActive" }, values: new object[] { "cashier3", defaultPasswordHash, "Trần Minh Quân", "Cashier", true });
            migrationBuilder.UpdateData(table: "Users", keyColumn: "UserId", keyValue: 5, columns: new[] { "Username", "PasswordHash", "FullName", "Role", "IsActive" }, values: new object[] { "manager", defaultPasswordHash, "Lê Hoàng Phúc", "Admin", true });
            migrationBuilder.UpdateData(table: "Users", keyColumn: "UserId", keyValue: 6, columns: new[] { "Username", "PasswordHash", "FullName", "Role", "IsActive" }, values: new object[] { "cashier4", defaultPasswordHash, "Phạm Thu Hà", "Cashier", true });
            migrationBuilder.UpdateData(table: "Users", keyColumn: "UserId", keyValue: 7, columns: new[] { "Username", "PasswordHash", "FullName", "Role", "IsActive" }, values: new object[] { "cashier5", defaultPasswordHash, "Võ Minh Tâm", "Cashier", true });
            migrationBuilder.UpdateData(table: "Users", keyColumn: "UserId", keyValue: 8, columns: new[] { "Username", "PasswordHash", "FullName", "Role", "IsActive" }, values: new object[] { "cashier6", defaultPasswordHash, "Đoàn Thanh Hương", "Cashier", true });
            migrationBuilder.UpdateData(table: "Users", keyColumn: "UserId", keyValue: 9, columns: new[] { "Username", "PasswordHash", "FullName", "Role", "IsActive" }, values: new object[] { "cashier7", defaultPasswordHash, "Bùi Gia Kiệt", "Cashier", true });
            migrationBuilder.UpdateData(table: "Users", keyColumn: "UserId", keyValue: 10, columns: new[] { "Username", "PasswordHash", "FullName", "Role", "IsActive" }, values: new object[] { "cashier8", defaultPasswordHash, "Hồ Phương Thảo", "Cashier", true });
            migrationBuilder.UpdateData(table: "Users", keyColumn: "UserId", keyValue: 11, columns: new[] { "Username", "PasswordHash", "FullName", "Role", "IsActive" }, values: new object[] { "cashier9", defaultPasswordHash, "Mai Văn Dũng", "Cashier", true });
            migrationBuilder.UpdateData(table: "Users", keyColumn: "UserId", keyValue: 12, columns: new[] { "Username", "PasswordHash", "FullName", "Role", "IsActive" }, values: new object[] { "cashier10", defaultPasswordHash, "Tạ Kim Oanh", "Cashier", true });
            migrationBuilder.UpdateData(table: "Users", keyColumn: "UserId", keyValue: 13, columns: new[] { "Username", "PasswordHash", "FullName", "Role", "IsActive" }, values: new object[] { "cashier11", defaultPasswordHash, "Lâm Hữu Tài", "Cashier", true });
            migrationBuilder.UpdateData(table: "Users", keyColumn: "UserId", keyValue: 14, columns: new[] { "Username", "PasswordHash", "FullName", "Role", "IsActive" }, values: new object[] { "cashier12", defaultPasswordHash, "Chu Bảo Châu", "Cashier", true });
            migrationBuilder.UpdateData(table: "Users", keyColumn: "UserId", keyValue: 15, columns: new[] { "Username", "PasswordHash", "FullName", "Role", "IsActive" }, values: new object[] { "admin2", defaultPasswordHash, "Nguyễn Xuân Thành", "Admin", true });
        }
    }
}
