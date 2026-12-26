/*
 * Ho ten sinh vien: Nguyen Xuan Thanh
 * Ma sinh vien: 2124110201
 * Ngay tao: 26/12/2026
 * Mo ta: API Thanh toan POS da bang duoc bao ve boi SqlTransaction (ACID)
 */

using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CheckoutController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public CheckoutController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // =========================================================================
        // POST: api/checkout
        // Chuc nang: Thanh toan hoa don, tru ton kho va tich diem trong 1 Transaction
        // =========================================================================
        [HttpPost]
        public IActionResult ProcessCheckout([FromBody] CheckoutRequestDto request)
        {
            if (request == null || request.Items == null || request.Items.Count == 0)
            {
                return BadRequest(new { message = "Giỏ hàng rỗng, không thể tiến hành thanh toán!" });
            }

            if (string.IsNullOrWhiteSpace(request.CashierUsername))
            {
                return BadRequest(new { message = "Thiếu thông tin tài khoản thu ngân lập hóa đơn!" });
            }

            foreach (var item in request.Items)
            {
                if (item.Quantity <= 0)
                {
                    return BadRequest(new { message = $"Số lượng của sản phẩm ID={item.ProductId} phải lớn hơn 0!" });
                }

                if (item.UnitPrice < 0)
                {
                    return BadRequest(new { message = $"Đơn giá của sản phẩm ID={item.ProductId} không hợp lệ!" });
                }
            }

            bool hasCustomer = request.CustomerId.HasValue && request.CustomerId.Value > 0;
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // 0. Tra cuu UserId tu bang Users theo CashierUsername
                            string getUserSql = "SELECT UserId FROM Users WHERE Username = @Username";
                            int userId;
                            using (SqlCommand cmdUser = new SqlCommand(getUserSql, connection, transaction))
                            {
                                cmdUser.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = request.CashierUsername.Trim();
                                object? userObj = cmdUser.ExecuteScalar();
                                if (userObj == null || userObj == DBNull.Value)
                                {
                                    throw new InvalidOperationException($"Không tìm thấy tài khoản thu ngân '{request.CashierUsername}'!");
                                }
                                userId = Convert.ToInt32(userObj);
                            }

                            // 0b. Kiem tra CustomerId ton tai (neu khong phai khach vang lai)
                            if (hasCustomer)
                            {
                                string checkCustomerSql = "SELECT COUNT(1) FROM Customers WHERE CustomerId = @CustomerId";
                                using (SqlCommand cmdCheckCustomer = new SqlCommand(checkCustomerSql, connection, transaction))
                                {
                                    cmdCheckCustomer.Parameters.Add("@CustomerId", SqlDbType.Int).Value = request.CustomerId!.Value;
                                    int exists = Convert.ToInt32(cmdCheckCustomer.ExecuteScalar());
                                    if (exists == 0)
                                    {
                                        throw new InvalidOperationException($"Không tìm thấy khách hàng có ID: {request.CustomerId.Value}");
                                    }
                                }
                            }

                            // Tinh toan tong tien, tong so luong va diem thuong (10.000d = 1 diem)
                            decimal finalAmount = request.Items.Sum(i => i.Quantity * i.UnitPrice);
                            int totalItems = request.Items.Sum(i => i.Quantity);
                            int rewardPoints = (int)(finalAmount / 10000m);

                            string orderCode = $"HD-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..4].ToUpper()}";
                            string orderNote = $"{orderCode} | POS Checkout ({totalItems} SP, +{rewardPoints} điểm)";

                            // =====================================================================
                            // BƯỚC 1: TẠO HÓA ĐƠN TỔNG THỂ TRONG BẢNG Orders
                            // =====================================================================
                            string insertOrderSql = @"
                                INSERT INTO Orders (OrderDate, TotalAmount, Status, Note, CustomerId, UserId)
                                OUTPUT INSERTED.OrderId
                                VALUES (GETDATE(), @TotalAmount, @Status, @Note, @CustomerId, @UserId)";

                            int orderId;
                            using (SqlCommand cmdOrder = new SqlCommand(insertOrderSql, connection, transaction))
                            {
                                var totalAmountParam = cmdOrder.Parameters.Add("@TotalAmount", SqlDbType.Decimal);
                                totalAmountParam.Precision = 18;
                                totalAmountParam.Scale = 2;
                                totalAmountParam.Value = finalAmount;

                                cmdOrder.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = "Hoàn thành";
                                cmdOrder.Parameters.Add("@Note", SqlDbType.NVarChar, 255).Value = orderNote;
                                cmdOrder.Parameters.Add("@CustomerId", SqlDbType.Int).Value = hasCustomer
                                    ? request.CustomerId!.Value
                                    : DBNull.Value;
                                cmdOrder.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

                                orderId = Convert.ToInt32(cmdOrder.ExecuteScalar());
                            }

                            // =====================================================================
                            // BƯỚC 2 & 3: KIỂM TRA TỒN KHO, LƯU OrderDetails VÀ TRỪ TỒN KHO
                            // =====================================================================
                            foreach (var item in request.Items)
                            {
                                // 3.1. Kiem tra ton kho thuc te
                                string checkStockSql = "SELECT StockQuantity, ProductName FROM Products WHERE ProductId = @ProductId";
                                int currentStock;
                                string productName;

                                using (SqlCommand cmdCheck = new SqlCommand(checkStockSql, connection, transaction))
                                {
                                    cmdCheck.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
                                    using (SqlDataReader reader = cmdCheck.ExecuteReader())
                                    {
                                        if (!reader.Read())
                                        {
                                            throw new InvalidOperationException($"Không tìm thấy sản phẩm có ID: {item.ProductId}");
                                        }
                                        currentStock = reader["StockQuantity"] == DBNull.Value ? 0 : Convert.ToInt32(reader["StockQuantity"]);
                                        productName = reader["ProductName"] == DBNull.Value ? string.Empty : reader["ProductName"].ToString() ?? string.Empty;
                                    }
                                }

                                // 3.2. Neu mua vuot qua ton kho -> nem Exception kich hoat Rollback
                                if (currentStock < item.Quantity)
                                {
                                    throw new InvalidOperationException(
                                        $"Sản phẩm '{productName}' (ID: {item.ProductId}) không đủ tồn kho! " +
                                        $"(Tồn kho thực tế: {currentStock}, Số lượng yêu cầu mua: {item.Quantity})");
                                }

                                // 3.3. Them dong chi tiet vao OrderDetails (cot thuc te: SubTotal)
                                string insertDetailSql = @"
                                    INSERT INTO OrderDetails (OrderId, ProductId, Quantity, UnitPrice, SubTotal)
                                    VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice, @SubTotal)";

                                using (SqlCommand cmdDetail = new SqlCommand(insertDetailSql, connection, transaction))
                                {
                                    cmdDetail.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                                    cmdDetail.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
                                    cmdDetail.Parameters.Add("@Quantity", SqlDbType.Int).Value = item.Quantity;

                                    var unitPriceParam = cmdDetail.Parameters.Add("@UnitPrice", SqlDbType.Decimal);
                                    unitPriceParam.Precision = 18;
                                    unitPriceParam.Scale = 2;
                                    unitPriceParam.Value = item.UnitPrice;

                                    var subTotalParam = cmdDetail.Parameters.Add("@SubTotal", SqlDbType.Decimal);
                                    subTotalParam.Precision = 18;
                                    subTotalParam.Scale = 2;
                                    subTotalParam.Value = item.Quantity * item.UnitPrice;

                                    cmdDetail.ExecuteNonQuery();
                                }

                                // 3.4. Khau tru so luong ton kho trong Products
                                string updateStockSql = @"
                                    UPDATE Products
                                    SET StockQuantity = StockQuantity - @Qty
                                    WHERE ProductId = @ProductId";

                                using (SqlCommand cmdStock = new SqlCommand(updateStockSql, connection, transaction))
                                {
                                    cmdStock.Parameters.Add("@Qty", SqlDbType.Int).Value = item.Quantity;
                                    cmdStock.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
                                    cmdStock.ExecuteNonQuery();
                                }
                            }

                            // =====================================================================
                            // BƯỚC 4: CỘNG ĐIỂM TÍCH LŨY CHO KHÁCH HÀNG TRONG Customers
                            // =====================================================================
                            if (hasCustomer && rewardPoints > 0)
                            {
                                string updatePointsSql = @"
                                    UPDATE Customers
                                    SET RewardPoints = RewardPoints + @Points
                                    WHERE CustomerId = @CustomerId";

                                using (SqlCommand cmdCustomer = new SqlCommand(updatePointsSql, connection, transaction))
                                {
                                    cmdCustomer.Parameters.Add("@Points", SqlDbType.Int).Value = rewardPoints;
                                    cmdCustomer.Parameters.Add("@CustomerId", SqlDbType.Int).Value = request.CustomerId!.Value;
                                    cmdCustomer.ExecuteNonQuery();
                                }
                            }

                            // =====================================================================
                            // BƯỚC 5: XÁC NHẬN LƯU VĨNH VIỄN (COMMIT)
                            // =====================================================================
                            transaction.Commit();

                            return Ok(new
                            {
                                success = true,
                                message = "Thanh toán hóa đơn POS thành công!",
                                orderId,
                                orderCode,
                                totalItems,
                                finalAmount,
                                rewardPointsAdded = hasCustomer ? rewardPoints : 0
                            });
                        }
                        catch (Exception ex)
                        {
                            // =====================================================================
                            // BƯỚC 6: HOÀN TÁC TOÀN BỘ DỮ LIỆU KHI CÓ LỖI (ROLLBACK)
                            // =====================================================================
                            try
                            {
                                transaction.Rollback();
                            }
                            catch (Exception rollbackEx)
                            {
                                return StatusCode(500, new
                                {
                                    success = false,
                                    message = "Lỗi nghiêm trọng khi thực thi Rollback: " + rollbackEx.Message
                                });
                            }

                            return BadRequest(new
                            {
                                success = false,
                                message = "Giao dịch thanh toán bị hủy và đã được Rollback an toàn!",
                                errorDetail = ex.Message
                            });
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Lỗi kết nối SQL Server: " + ex.Message
                });
            }
        }

        // =========================================================================
        // BÀI TẬP MỞ RỘNG (RUBRIC #7): HỦY ĐƠN HÀNG VÀ HOÀN TRẢ TỒN KHO
        // DELETE: api/checkout/cancel/{orderId}
        // =========================================================================
        [HttpDelete("cancel/{orderId}")]
        public IActionResult CancelOrder(int orderId)
        {
            if (orderId <= 0)
            {
                return BadRequest(new { success = false, message = "OrderId phải là số nguyên > 0!" });
            }

            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // 1. Kiem tra hoa don ton tai va lay CustomerId, TotalAmount
                            string getOrderSql = "SELECT CustomerId, TotalAmount FROM Orders WHERE OrderId = @OrderId";
                            int? customerId = null;
                            decimal totalAmount = 0m;

                            using (SqlCommand cmdGet = new SqlCommand(getOrderSql, connection, transaction))
                            {
                                cmdGet.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                                using (SqlDataReader reader = cmdGet.ExecuteReader())
                                {
                                    if (!reader.Read())
                                    {
                                        throw new InvalidOperationException($"Không tìm thấy hóa đơn ID = {orderId} để hủy!");
                                    }
                                    customerId = reader["CustomerId"] == DBNull.Value
                                        ? null
                                        : Convert.ToInt32(reader["CustomerId"]);
                                    totalAmount = reader["TotalAmount"] == DBNull.Value
                                        ? 0m
                                        : Convert.ToDecimal(reader["TotalAmount"]);
                                }
                            }

                            int pointsToDeduct = (int)(totalAmount / 10000m);

                            // 2. Lay danh sach san pham da mua de hoan tra kho
                            var itemsToRestore = new List<(int ProductId, int Quantity)>();
                            string getDetailsSql = "SELECT ProductId, Quantity FROM OrderDetails WHERE OrderId = @OrderId";

                            using (SqlCommand cmdDetails = new SqlCommand(getDetailsSql, connection, transaction))
                            {
                                cmdDetails.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                                using (SqlDataReader reader = cmdDetails.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        itemsToRestore.Add((
                                            Convert.ToInt32(reader["ProductId"]),
                                            Convert.ToInt32(reader["Quantity"])
                                        ));
                                    }
                                }
                            }

                            // 3. Hoan tra ton kho trong bang Products
                            foreach (var item in itemsToRestore)
                            {
                                string restoreStockSql = @"
                                    UPDATE Products
                                    SET StockQuantity = StockQuantity + @Qty
                                    WHERE ProductId = @ProductId";

                                using (SqlCommand cmdRestore = new SqlCommand(restoreStockSql, connection, transaction))
                                {
                                    cmdRestore.Parameters.Add("@Qty", SqlDbType.Int).Value = item.Quantity;
                                    cmdRestore.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
                                    cmdRestore.ExecuteNonQuery();
                                }
                            }

                            // 4. Khau tru diem thuong da tich cua khach hang (khong de am)
                            if (customerId.HasValue && pointsToDeduct > 0)
                            {
                                string deductPointsSql = @"
                                    UPDATE Customers
                                    SET RewardPoints = CASE
                                        WHEN RewardPoints >= @Pts THEN RewardPoints - @Pts
                                        ELSE 0
                                    END
                                    WHERE CustomerId = @CustomerId";

                                using (SqlCommand cmdDeduct = new SqlCommand(deductPointsSql, connection, transaction))
                                {
                                    cmdDeduct.Parameters.Add("@Pts", SqlDbType.Int).Value = pointsToDeduct;
                                    cmdDeduct.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId.Value;
                                    cmdDeduct.ExecuteNonQuery();
                                }
                            }

                            // 5. Xoa chi tiet hoa don truoc (tranh vi pham khoa ngoai)
                            string deleteDetailsSql = "DELETE FROM OrderDetails WHERE OrderId = @OrderId";
                            using (SqlCommand cmdDelDetails = new SqlCommand(deleteDetailsSql, connection, transaction))
                            {
                                cmdDelDetails.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                                cmdDelDetails.ExecuteNonQuery();
                            }

                            // 6. Xoa hoa don tong trong Orders
                            string deleteOrderSql = "DELETE FROM Orders WHERE OrderId = @OrderId";
                            using (SqlCommand cmdDelOrder = new SqlCommand(deleteOrderSql, connection, transaction))
                            {
                                cmdDelOrder.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                                cmdDelOrder.ExecuteNonQuery();
                            }

                            // 7. Xac nhan luu vinh vien (Commit)
                            transaction.Commit();

                            return Ok(new
                            {
                                success = true,
                                message = $"Đã hủy thành công hóa đơn #{orderId} và hoàn trả toàn bộ tồn kho vào CSDL!",
                                orderId,
                                restoredItemsCount = itemsToRestore.Count,
                                pointsDeducted = customerId.HasValue ? pointsToDeduct : 0
                            });
                        }
                        catch (Exception ex)
                        {
                            try
                            {
                                transaction.Rollback();
                            }
                            catch (Exception rollbackEx)
                            {
                                return StatusCode(500, new
                                {
                                    success = false,
                                    message = "Lỗi nghiêm trọng khi thực thi Rollback: " + rollbackEx.Message
                                });
                            }

                            return BadRequest(new
                            {
                                success = false,
                                message = "Hủy hóa đơn thất bại, giao dịch đã được Rollback!",
                                errorDetail = ex.Message
                            });
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Lỗi kết nối SQL Server: " + ex.Message
                });
            }
        }
    }
}
