/*
 * Ho ten sinh vien: Nguyen Xuan Thanh
 * Ma sinh vien: 2124110201
 * Mo ta: Chuong trinh mo phong va kiem chung co che Rollback cua SqlTransaction 
 */
using System;
using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;

namespace Lab05_Tiet4_Transaction
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            
            string connString = @"Server=(localdb)\MSSQLLocalDB;Database=NguyenXuanThanhOrganicFarmDb;Trusted_Connection=True;TrustServerCertificate=True;";
            const int targetProductId = 1;

            Console.WriteLine("=== THỬ NGHIỆM ĐIỀU KHIỂN SQLTRANSACTION ===");

            try
            {
                using (SqlConnection connection = new SqlConnection(connString))
                {
                    connection.Open();

                    int stockBefore = GetProductStock(connection, targetProductId);
                    Console.WriteLine($"-> Tồn kho SP ID={targetProductId} trước giao dịch: {stockBefore}");

                    // 1. Khởi tạo Transaction từ connection đã mở
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            Console.WriteLine("-> Bắt đầu phiên giao dịch...");

                            // 2. Thao tác 1: Trừ 5 đơn vị tồn kho của Sản phẩm ID = 1 (Hợp lệ)
                            string sqlStep1 = @"UPDATE Products
                                                SET StockQuantity = StockQuantity - @Qty
                                                WHERE ProductId = @Id";

                            using (SqlCommand cmd1 = new SqlCommand(sqlStep1, connection, transaction))
                            {
                                cmd1.Parameters.Add("@Qty", SqlDbType.Int).Value = 5;
                                cmd1.Parameters.Add("@Id", SqlDbType.Int).Value = targetProductId;

                                int r1 = cmd1.ExecuteNonQuery();
                                Console.WriteLine($"-> Bước 1: Đã trừ tồn kho SP {targetProductId} (Số dòng tác động: {r1}).");
                            }

                            // 3. Thao tác 2: Giả lập lỗi logic (mặt hàng thứ 2 hết tồn kho)
                            Console.WriteLine("-> Bước 2: Chuẩn bị thực thi thao tác lỗi giả lập...");
                            bool isInventoryShortage = true;
                            if (isInventoryShortage)
                            {
                                throw new InvalidOperationException("Mặt hàng thứ hai đã hết tồn kho thực tế!");
                            }

                            // 4. Chỉ Commit khi mọi câu lệnh đều thành công
                            transaction.Commit();
                            Console.WriteLine("-> GIAO DỊCH COMMIT THÀNH CÔNG!");
                        }
                        catch (Exception ex)
                        {
                            // 5. Nếu gặp bất kỳ lỗi nào -> Rollback toàn bộ về nguyên trạng
                            Console.WriteLine($"\n[PHÁT SINH LỖI]: {ex.Message}");
                            try
                            {
                                transaction.Rollback();
                                Console.WriteLine("-> [HỆ THỐNG]: Đã kích hoạt transaction.Rollback()!");
                                Console.WriteLine($"-> Toàn bộ thay đổi của Bước 1 đã được hoàn trả, tồn kho SP {targetProductId} không bị trừ!");
                            }
                            catch (Exception rollbackEx)
                            {
                                Console.WriteLine($"[LỖI NGHIÊM TRỌNG KHI ROLLBACK]: {rollbackEx.Message}");
                            }
                        }
                    }

                    int stockAfter = GetProductStock(connection, targetProductId);
                    Console.WriteLine($"\n-> Đối chiếu tồn kho SP ID={targetProductId}: Trước = {stockBefore} | Sau = {stockAfter}");
                    Console.WriteLine(stockBefore == stockAfter
                        ? "-> KẾT LUẬN: Dữ liệu nguyên vẹn 100% (ACID Atomicity đạt chuẩn)."
                        : "-> CẢNH BÁO: Tồn kho đã thay đổi!");
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"[LỖI SQL]: Kiểm tra tên Server/DB/bảng Products. Chi tiết: {ex.Message}");
            }

            if (!Console.IsInputRedirected)
            {
                Console.WriteLine("\n-> Nhấn phím bất kỳ để kết thúc Tiết 4...");
                Console.ReadKey();
            }
        }

        private static int GetProductStock(SqlConnection connection, int productId)
        {
            string sql = "SELECT StockQuantity FROM Products WHERE ProductId = @Id";
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = productId;
                object? result = cmd.ExecuteScalar();
                return (result == null || result == DBNull.Value) ? 0 : Convert.ToInt32(result);
            }
        }
    }
}
