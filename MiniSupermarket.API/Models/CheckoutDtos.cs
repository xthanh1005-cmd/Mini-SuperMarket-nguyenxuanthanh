/*
 * Ho ten sinh vien: Nguyen Xuan Thanh
 * Ma sinh vien: 2124110201
 * Ngay tao: 26/12/2026
 * Mo ta: Cac lop DTO phuc vu nghiep vu thanh toan gio hang POS
 */

namespace MiniSupermarket.API.Models
{
    // DTO bieu dien tung dong san pham trong gio hang
    public class CartItemCheckoutDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    // DTO nhan yeu cau thanh toan tong the tu may POS
    public class CheckoutRequestDto
    {
        // Tai khoan thu ngan dang dung ca truc (VD: cashier01)
        public string CashierUsername { get; set; } = string.Empty;

        // Ma dinh danh khach hang (null hoac <= 0 neu la khach vang lai)
        public int? CustomerId { get; set; }

        // Danh sach cac mon hang can thanh toan
        public List<CartItemCheckoutDto> Items { get; set; } = new();
    }
}
