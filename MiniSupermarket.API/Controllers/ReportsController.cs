//-- =========================================================================
//--Ho ten sinh vien: Nguyen Xuan Thanh
//-- Ma sinh vien: 2124110201
//-- Mo ta: Thu tuc luu tru thong ke tong hop doanh thu theo thu ngan
//-- =========================================================================

using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        // Dependency Injection lay chuoi ket noi tu appsettings.json
        public ReportsController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // =========================================================================
        // GET: api/reports/revenue-by-cashier
        // Chuc nang: Goi Stored Procedure sp_GetRevenueByCashier qua SqlDataReader
        // =========================================================================
        [HttpGet("revenue-by-cashier")]
        public IActionResult GetRevenueByCashier()
        {
            var reportList = new List<CashierRevenueDto>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_GetRevenueByCashier", connection))
                {
                    // Bat buoc dat CommandType = StoredProcedure
                    command.CommandType = CommandType.StoredProcedure;

                    try
                    {
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                reportList.Add(MapCashierRevenue(reader));
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        return StatusCode(500, new
                        {
                            success = false,
                            message = "Lỗi thực thi Stored Procedure trên SQL Server: " + ex.Message
                        });
                    }
                }
            }

            return Ok(new
            {
                success = true,
                generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                totalCashiers = reportList.Count,
                grandTotalRevenue = reportList.Sum(x => x.TotalRevenue),
                data = reportList
            });
        }

        // =========================================================================
        // BÀI TẬP 3.1: DOANH THU THEO KHOẢNG NGÀY (STORED PROCEDURE CÓ THAM SỐ)
        // GET: api/reports/revenue-by-date-range?fromDate=2026-12-01&toDate=2026-12-31
        // =========================================================================
        [HttpGet("revenue-by-date-range")]
        public IActionResult GetRevenueByDateRange([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
        {
            DateTime effectiveFrom = fromDate ?? new DateTime(DateTime.Now.Year, 1, 1);
            DateTime effectiveTo = toDate ?? DateTime.Now.Date.AddHours(23).AddMinutes(59).AddSeconds(59);

            // Neu nguoi dung truyen ngay khong kem gio (00:00:00), mo rong den cuoi ngay 23:59:59
            // (khong dung AddTicks(-1) vi kieu DATETIME cua SQL Server lam tron 3.33ms sang ngay sau)
            if (toDate.HasValue && effectiveTo.TimeOfDay == TimeSpan.Zero)
            {
                effectiveTo = effectiveTo.Date.AddHours(23).AddMinutes(59).AddSeconds(59);
            }

            if (effectiveFrom > effectiveTo)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Tham số fromDate không được lớn hơn toDate!"
                });
            }

            var reportList = new List<CashierRevenueDto>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_GetRevenueByDateRange", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = effectiveFrom;
                    command.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = effectiveTo;

                    try
                    {
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                reportList.Add(MapCashierRevenue(reader));
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        return StatusCode(500, new
                        {
                            success = false,
                            message = "Lỗi thực thi Stored Procedure trên SQL Server: " + ex.Message
                        });
                    }
                }
            }

            return Ok(new
            {
                success = true,
                fromDate = effectiveFrom.ToString("yyyy-MM-dd HH:mm:ss"),
                toDate = effectiveTo.ToString("yyyy-MM-dd HH:mm:ss"),
                totalCashiers = reportList.Count,
                grandTotalRevenue = reportList.Sum(x => x.TotalRevenue),
                data = reportList
            });
        }

        // =========================================================================
        // BÀI TẬP 3.2: TOP 5 SẢN PHẨM BÁN CHẠY NHẤT
        // GET: api/reports/top5-selling-products
        // =========================================================================
        [HttpGet("top5-selling-products")]
        public IActionResult GetTop5SellingProducts()
        {
            var topProducts = new List<TopSellingProductDto>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_GetTop5SellingProducts", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    try
                    {
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                topProducts.Add(new TopSellingProductDto
                                {
                                    ProductId = reader["ProductId"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ProductId"]),
                                    Barcode = reader["Barcode"] == DBNull.Value ? string.Empty : reader["Barcode"].ToString() ?? string.Empty,
                                    ProductName = reader["ProductName"] == DBNull.Value ? string.Empty : reader["ProductName"].ToString() ?? string.Empty,
                                    TotalQuantitySold = reader["TotalQuantitySold"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TotalQuantitySold"]),
                                    TotalRevenue = reader["TotalRevenue"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["TotalRevenue"])
                                });
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        return StatusCode(500, new
                        {
                            success = false,
                            message = "Lỗi thực thi Stored Procedure trên SQL Server: " + ex.Message
                        });
                    }
                }
            }

            return Ok(new
            {
                success = true,
                generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                totalProducts = topProducts.Count,
                data = topProducts
            });
        }

        private static CashierRevenueDto MapCashierRevenue(SqlDataReader reader)
        {
            return new CashierRevenueDto
            {
                CashierUsername = reader["CashierUsername"] == DBNull.Value ? string.Empty : reader["CashierUsername"].ToString() ?? string.Empty,
                TotalOrders = reader["TotalOrders"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TotalOrders"]),
                TotalRevenue = reader["TotalRevenue"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["TotalRevenue"]),
                TotalPointsAwarded = reader["TotalPointsAwarded"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TotalPointsAwarded"])
            };
        }
    }
}
