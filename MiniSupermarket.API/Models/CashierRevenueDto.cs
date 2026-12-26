/*
 * Ho ten sinh vien: Nguyen Xuan Thanh
 * Ma sinh vien: 2124110201
 * Mo ta: DTO hung du lieu ket qua thong ke tu Stored Procedure
 */

namespace MiniSupermarket.API.Models
{
    public class CashierRevenueDto
    {
        // Ten dang nhap cua thu ngan chiu trach nhiem ca ban
        public string CashierUsername { get; set; } = string.Empty;

        // Tong so luong don hang thu ngan da xu ly thanh cong
        public int TotalOrders { get; set; }

        // Tong so tien thu ve cho sieu thi (VND)
        public decimal TotalRevenue { get; set; }

        // Tong diem thuong uoc tinh theo quy tac 10.000d = 1 diem
        public int TotalPointsAwarded { get; set; }
    }

    // DTO thong ke Top 5 san pham ban chay nhat (Bai tap 3.2)
    public class TopSellingProductDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int TotalQuantitySold { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
