/*
 * Ho ten sinh vien: Nguyen Xuan Thanh
 * Ma sinh vien: 2124110201
 * Ngay tao: 26/12/2026
 * Mo ta: Controller ADO.NET thuan - Tra cuu ma vach sieu toc va demo DataTable
 */

using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace MiniSupermarket.API.Controllers
{
    // DTO tra cuu san pham cho quay POS
    public class ProductLookupDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
    }

    // DTO thong ke so luong san pham theo danh muc (Bai tap 2.2)
    public class CategoryProductCountDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int Total { get; set; }
    }

    [Route("api/ado-products")]
    [ApiController]
    public class AdoProductController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        // Constructor tiem IConfiguration de doc chuoi ket noi tu appsettings.json
        public AdoProductController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // =========================================================================
        // THAO TÁC 1: TRA CỨU THEO MÃ VẠCH (CONNECTED MODE - SQLDATAREADER)
        // GET: api/ado-products/barcode/8936000000001
        // =========================================================================
        [HttpGet("barcode/{barcode}")]
        public IActionResult GetProductByBarcode(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
            {
                return BadRequest(new { message = "Mã vạch không được để trống!" });
            }

            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                                 FROM Products
                                 WHERE Barcode = @Barcode";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Gan gia tri an toan qua SqlParameter (khai bao kieu tuong minh)
                    command.Parameters.Add("@Barcode", SqlDbType.NVarChar, 50).Value = barcode.Trim();

                    try
                    {
                        connection.Open();

                        // Luong doc nhanh mot chieu Forward-Only, Read-Only
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                var productDto = MapProduct(reader);
                                return Ok(productDto);
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        return StatusCode(500, new { message = "Lỗi truy vấn SQL: " + ex.Message });
                    }
                }
            } // Ket thuc using, connection.Close() tu dong duoc thuc thi tai day

            return NotFound(new { message = $"Không tìm thấy sản phẩm có mã vạch: {barcode}" });
        }

        // =========================================================================
        // THAO TÁC 2: TẢI DANH SÁCH LƯU ĐỆM (DISCONNECTED MODE - DATATABLE & ADAPTER)
        // GET: api/ado-products/disconnected-cache
        // =========================================================================
        [HttpGet("disconnected-cache")]
        public IActionResult GetProductsDisconnected()
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            // 1. Khoi tao bang ao DataTable tren RAM
            DataTable productTable = new DataTable("CachedProducts");

            try
            {
                // 2. Mo ket noi va su dung SqlDataAdapter de nap du lieu
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                                     FROM Products
                                     ORDER BY ProductId ASC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        // Fill() tu dong Open -> doc du lieu vao DataTable -> Close connection
                        adapter.Fill(productTable);
                    }
                } // Tai day ket noi CSDL DA DUOC DONG HOAN TOAN!
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new { message = "Lỗi truy vấn SQL: " + ex.Message });
            }

            // 3. Thao tac doc lap tren bo nho RAM (khong can ket noi SQL Server nua)
            var resultList = new List<ProductLookupDto>(productTable.Rows.Count);
            foreach (DataRow row in productTable.Rows)
            {
                resultList.Add(new ProductLookupDto
                {
                    ProductId = row["ProductId"] == DBNull.Value ? 0 : Convert.ToInt32(row["ProductId"]),
                    Barcode = row["Barcode"] == DBNull.Value ? string.Empty : row["Barcode"].ToString() ?? string.Empty,
                    ProductName = row["ProductName"] == DBNull.Value ? string.Empty : row["ProductName"].ToString() ?? string.Empty,
                    Price = row["Price"] == DBNull.Value ? 0m : Convert.ToDecimal(row["Price"]),
                    StockQuantity = row["StockQuantity"] == DBNull.Value ? 0 : Convert.ToInt32(row["StockQuantity"])
                });
            }

            return Ok(new
            {
                totalLoaded = productTable.Rows.Count,
                cachedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                data = resultList
            });
        }

        // =========================================================================
        // BÀI TẬP 2.1: LỌC SẢN PHẨM CÓ TỒN KHO <= NGƯỠNG (SQLDATAREADER)
        // GET: api/ado-products/filter-stock?minStock=50
        // =========================================================================
        [HttpGet("filter-stock")]
        public IActionResult FilterByStock([FromQuery] int minStock = 50)
        {
            if (minStock < 0)
            {
                return BadRequest(new { message = "Ngưỡng tồn kho phải là số nguyên >= 0!" });
            }

            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;
            var resultList = new List<ProductLookupDto>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                                 FROM Products
                                 WHERE StockQuantity <= @MinStock
                                 ORDER BY StockQuantity ASC, ProductId ASC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@MinStock", SqlDbType.Int).Value = minStock;

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                resultList.Add(MapProduct(reader));
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        return StatusCode(500, new { message = "Lỗi truy vấn SQL: " + ex.Message });
                    }
                }
            }

            return Ok(new
            {
                maxStockThreshold = minStock,
                totalMatched = resultList.Count,
                data = resultList
            });
        }

        // =========================================================================
        // BÀI TẬP 2.2: ĐẾM SỐ LƯỢNG SẢN PHẨM THEO DANH MỤC (DATATABLE & ADAPTER)
        // GET: api/ado-products/count-by-category
        // =========================================================================
        [HttpGet("count-by-category")]
        public IActionResult CountProductsByCategory()
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;
            DataTable categoryTable = new DataTable("CategoryCounts");

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT p.CategoryId, c.CategoryName, COUNT(*) AS Total
                                     FROM Products p
                                     LEFT JOIN Categories c ON p.CategoryId = c.CategoryId
                                     GROUP BY p.CategoryId, c.CategoryName
                                     ORDER BY p.CategoryId ASC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(categoryTable);
                    }
                }
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new { message = "Lỗi truy vấn SQL: " + ex.Message });
            }

            var resultList = new List<CategoryProductCountDto>(categoryTable.Rows.Count);
            foreach (DataRow row in categoryTable.Rows)
            {
                resultList.Add(new CategoryProductCountDto
                {
                    CategoryId = row["CategoryId"] == DBNull.Value ? 0 : Convert.ToInt32(row["CategoryId"]),
                    CategoryName = row["CategoryName"] == DBNull.Value ? string.Empty : row["CategoryName"].ToString() ?? string.Empty,
                    Total = row["Total"] == DBNull.Value ? 0 : Convert.ToInt32(row["Total"])
                });
            }

            return Ok(new
            {
                totalCategories = categoryTable.Rows.Count,
                data = resultList
            });
        }

        private static ProductLookupDto MapProduct(SqlDataReader reader)
        {
            return new ProductLookupDto
            {
                ProductId = reader["ProductId"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ProductId"]),
                Barcode = reader["Barcode"] == DBNull.Value ? string.Empty : reader["Barcode"].ToString() ?? string.Empty,
                ProductName = reader["ProductName"] == DBNull.Value ? string.Empty : reader["ProductName"].ToString() ?? string.Empty,
                Price = reader["Price"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Price"]),
                StockQuantity = reader["StockQuantity"] == DBNull.Value ? 0 : Convert.ToInt32(reader["StockQuantity"])
            };
        }
    }
}
