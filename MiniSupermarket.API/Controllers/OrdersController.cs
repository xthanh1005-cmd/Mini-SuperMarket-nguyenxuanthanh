using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using System.Security.Claims;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class OrdersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public OrdersController(SupermarketDbContext context)
        {
            _context = context;
        }

        public sealed class CreateOrderItemDto
        {
            public int ProductId { get; set; }
            public int Quantity { get; set; }
        }

        public sealed class CreateOrderDto
        {
            public int? CustomerId { get; set; }
            public string? Note { get; set; }
            public List<CreateOrderItemDto> Items { get; set; } = new();
        }

        public sealed class UpdateOrderDto
        {
            public string Status { get; set; } = "Hoàn thành";
            public string? Note { get; set; }
        }

        public sealed class CheckoutItemDto
        {
            public int ProductId { get; set; }
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
        }

        public sealed class CheckoutRequestDto
        {
            public string? CashierUsername { get; set; }
            public string? CustomerPhone { get; set; }
            public List<CheckoutItemDto> Items { get; set; } = new();
        }

        // 1. READ: Lấy toàn bộ đơn hàng (mới nhất trước)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _context.Orders
                .AsNoTracking()
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderDate,
                    o.TotalAmount,
                    o.Status,
                    o.Note,
                    o.CustomerId,
                    CustomerName = o.Customer != null ? o.Customer.CustomerName : "Khách lẻ",
                    o.UserId,
                    StaffName = o.User != null ? o.User.FullName : "",
                    ItemCount = o.OrderDetails != null ? o.OrderDetails.Sum(d => d.Quantity) : 0
                })
                .ToListAsync();

            return Ok(orders);
        }

        // 2. READ: Lấy chi tiết 1 đơn hàng kèm danh sách OrderDetails
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await _context.Orders
                .AsNoTracking()
                .Where(o => o.OrderId == id)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderDate,
                    o.TotalAmount,
                    o.Status,
                    o.Note,
                    o.CustomerId,
                    CustomerName = o.Customer != null ? o.Customer.CustomerName : "Khách lẻ",
                    o.UserId,
                    StaffName = o.User != null ? o.User.FullName : "",
                    OrderDetails = o.OrderDetails!.Select(d => new
                    {
                        d.OrderDetailId,
                        d.OrderId,
                        d.ProductId,
                        ProductName = d.Product != null ? d.Product.ProductName : "",
                        d.Quantity,
                        d.UnitPrice,
                        d.SubTotal
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (order == null)
            {
                return NotFound(new { message = "Không tìm thấy đơn hàng trong CSDL!" });
            }

            return Ok(order);
        }

        // 3. SEARCH: Tìm kiếm đơn hàng theo mã đơn, tên/SĐT khách hàng hoặc ghi chú
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Vui lòng nhập từ khóa tìm kiếm đơn hàng!" });
            }

            string trimmed = keyword.Trim();
            bool isOrderId = int.TryParse(trimmed, out int orderId);

            var orders = await _context.Orders
                .AsNoTracking()
                .Where(o =>
                    (isOrderId && o.OrderId == orderId) ||
                    (o.Customer != null && (o.Customer.CustomerName.Contains(trimmed) || o.Customer.PhoneNumber.Contains(trimmed))) ||
                    (o.Note != null && o.Note.Contains(trimmed)))
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderDate,
                    o.TotalAmount,
                    o.Status,
                    o.Note,
                    o.CustomerId,
                    CustomerName = o.Customer != null ? o.Customer.CustomerName : "Khách lẻ",
                    o.UserId,
                    StaffName = o.User != null ? o.User.FullName : "",
                    ItemCount = o.OrderDetails != null ? o.OrderDetails.Sum(d => d.Quantity) : 0
                })
                .ToListAsync();

            return Ok(orders);
        }

        // 4. CREATE: Tạo đơn hàng + trừ tồn kho + cộng điểm khách hàng (Transaction) - Chỉ Admin (POS dùng /checkout)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateOrderDto dto)
        {
            if (dto.Items == null || dto.Items.Count == 0)
            {
                return BadRequest(new { message = "Đơn hàng phải có ít nhất 1 sản phẩm!" });
            }

            int userId = await ResolveCurrentUserIdAsync();
            if (userId <= 0)
            {
                return Unauthorized(new { message = "Không xác định được nhân viên lập đơn!" });
            }

            Customer? customer = null;
            if (dto.CustomerId.HasValue && dto.CustomerId.Value > 0)
            {
                customer = await _context.Customers.FindAsync(dto.CustomerId.Value);
                if (customer == null)
                {
                    return BadRequest(new { message = "Khách hàng được chọn không tồn tại!" });
                }
            }

            var groupedItems = dto.Items
                .GroupBy(i => i.ProductId)
                .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
                .ToList();

            if (groupedItems.Any(i => i.Quantity <= 0))
            {
                return BadRequest(new { message = "Số lượng sản phẩm phải lớn hơn 0!" });
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var orderDetails = new List<OrderDetail>();
                decimal totalAmount = 0m;

                foreach (var item in groupedItems)
                {
                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product == null)
                    {
                        return BadRequest(new { message = $"Không tìm thấy sản phẩm ID = {item.ProductId}!" });
                    }

                    if (product.StockQuantity < item.Quantity)
                    {
                        return BadRequest(new
                        {
                            message = $"Sản phẩm '{product.ProductName}' chỉ còn {product.StockQuantity} trong kho!"
                        });
                    }

                    product.StockQuantity -= item.Quantity;

                    decimal subTotal = product.Price * item.Quantity;
                    totalAmount += subTotal;

                    orderDetails.Add(new OrderDetail
                    {
                        ProductId = product.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = product.Price,
                        SubTotal = subTotal
                    });
                }

                var order = new Order
                {
                    OrderDate = DateTime.Now,
                    TotalAmount = totalAmount,
                    Status = "Hoàn thành",
                    Note = string.IsNullOrWhiteSpace(dto.Note) ? null : dto.Note.Trim(),
                    CustomerId = customer?.CustomerId,
                    UserId = userId,
                    OrderDetails = orderDetails
                };

                _context.Orders.Add(order);

                // Tích điểm cho khách hàng thành viên (10.000đ = 1 điểm)
                if (customer != null)
                {
                    customer.RewardPoints += (int)(totalAmount / 10000m);
                    customer.MembershipRank = customer.RewardPoints switch
                    {
                        >= 500 => "Bạch Kim",
                        >= 150 => "Vàng",
                        >= 50 => "Bạc",
                        _ => "Chuẩn"
                    };
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = order.OrderId },
                    new
                    {
                        order.OrderId,
                        order.OrderDate,
                        order.TotalAmount,
                        order.Status,
                        order.Note,
                        order.CustomerId,
                        order.UserId
                    });
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // 4b. CHECKOUT POS: Thanh toán giỏ hàng tại quầy POS (POST /api/orders/checkout)
        [HttpPost("checkout")]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequestDto request)
        {
            if (request.Items == null || request.Items.Count == 0)
            {
                return BadRequest(new { message = "Giỏ hàng đang trống!" });
            }

            int userId = await ResolveCurrentUserIdAsync();
            if (userId <= 0 && !string.IsNullOrWhiteSpace(request.CashierUsername))
            {
                string trimmedUsername = request.CashierUsername.Trim();
                var cashier = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Username == trimmedUsername);
                if (cashier != null)
                {
                    userId = cashier.UserId;
                }
            }

            if (userId <= 0)
            {
                return Unauthorized(new { message = "Không xác định được nhân viên thu ngân!" });
            }

            Customer? customer = null;
            if (!string.IsNullOrWhiteSpace(request.CustomerPhone))
            {
                string phone = request.CustomerPhone.Trim();
                customer = await _context.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == phone);
            }

            var groupedItems = request.Items
                .GroupBy(i => i.ProductId)
                .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
                .ToList();

            if (groupedItems.Any(i => i.Quantity <= 0))
            {
                return BadRequest(new { message = "Số lượng sản phẩm phải lớn hơn 0!" });
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var orderDetails = new List<OrderDetail>();
                decimal totalAmount = 0m;

                foreach (var item in groupedItems)
                {
                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product == null)
                    {
                        return BadRequest(new { message = $"Không tìm thấy sản phẩm ID = {item.ProductId}!" });
                    }

                    if (product.StockQuantity < item.Quantity)
                    {
                        return BadRequest(new
                        {
                            message = $"Sản phẩm '{product.ProductName}' chỉ còn {product.StockQuantity} trong kho!"
                        });
                    }

                    product.StockQuantity -= item.Quantity;

                    decimal subTotal = product.Price * item.Quantity;
                    totalAmount += subTotal;

                    orderDetails.Add(new OrderDetail
                    {
                        ProductId = product.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = product.Price,
                        SubTotal = subTotal
                    });
                }

                var order = new Order
                {
                    OrderDate = DateTime.Now,
                    TotalAmount = totalAmount,
                    Status = "Hoàn thành",
                    Note = "Thanh toán tại quầy POS",
                    CustomerId = customer?.CustomerId,
                    UserId = userId,
                    OrderDetails = orderDetails
                };

                _context.Orders.Add(order);

                if (customer != null)
                {
                    customer.RewardPoints += (int)(totalAmount / 10000m);
                    customer.MembershipRank = customer.RewardPoints switch
                    {
                        >= 500 => "Bạch Kim",
                        >= 150 => "Vàng",
                        >= 50 => "Bạc",
                        _ => "Chuẩn"
                    };
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new
                {
                    orderId = order.OrderId,
                    orderDate = order.OrderDate,
                    totalAmount = order.TotalAmount,
                    customerName = customer?.CustomerName ?? "Khách vãng lai"
                });
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // 4c. QUICK REPORT: Báo cáo doanh thu nhanh theo ngày (Chỉ Admin)
        [HttpGet("quick-report")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetQuickReport([FromQuery] DateTime? date)
        {
            DateTime start = (date ?? DateTime.Today).Date;
            DateTime end = start.AddDays(1);

            var orders = await _context.Orders
                .AsNoTracking()
                .Where(o => o.OrderDate >= start && o.OrderDate < end)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderDate,
                    o.TotalAmount,
                    o.Status,
                    o.Note,
                    CustomerName = o.Customer != null ? o.Customer.CustomerName : "Khách lẻ",
                    StaffName = o.User != null ? o.User.FullName : "",
                    ItemCount = o.OrderDetails != null ? o.OrderDetails.Sum(d => d.Quantity) : 0
                })
                .ToListAsync();

            var bestSeller = await _context.OrderDetails
                .AsNoTracking()
                .Where(d => d.Order != null && d.Order.OrderDate >= start && d.Order.OrderDate < end)
                .GroupBy(d => new { d.ProductId, ProductName = d.Product != null ? d.Product.ProductName : "" })
                .Select(g => new
                {
                    g.Key.ProductName,
                    TotalQuantity = g.Sum(x => x.Quantity)
                })
                .OrderByDescending(x => x.TotalQuantity)
                .FirstOrDefaultAsync();

            return Ok(new
            {
                date = start.ToString("yyyy-MM-dd"),
                totalOrders = orders.Count,
                totalRevenue = orders.Sum(o => o.TotalAmount),
                bestSellerProductName = bestSeller != null && !string.IsNullOrWhiteSpace(bestSeller.ProductName)
                    ? bestSeller.ProductName
                    : "Chưa có dữ liệu",
                bestSellerQuantity = bestSeller?.TotalQuantity ?? 0,
                orders
            });
        }

        // 5. UPDATE: Cập nhật trạng thái và ghi chú đơn hàng (Chỉ Admin)
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateOrderDto dto)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound(new { message = "Không tìm thấy đơn hàng cần sửa!" });
            }

            if (!string.IsNullOrWhiteSpace(dto.Status))
            {
                order.Status = dto.Status.Trim();
            }

            order.Note = string.IsNullOrWhiteSpace(dto.Note) ? null : dto.Note.Trim();
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 6. DELETE: Xóa đơn hàng và hoàn lại tồn kho (Chỉ Admin)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
            {
                return NotFound(new { message = "Không tìm thấy đơn hàng cần xóa!" });
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                if (order.OrderDetails != null)
                {
                    foreach (var detail in order.OrderDetails)
                    {
                        var product = await _context.Products.FindAsync(detail.ProductId);
                        if (product != null)
                        {
                            product.StockQuantity += detail.Quantity;
                        }
                    }
                }

                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return NoContent();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async Task<int> ResolveCurrentUserIdAsync()
        {
            string? idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(idClaim, out int userId) &&
                await _context.Users.AnyAsync(u => u.UserId == userId))
            {
                return userId;
            }

            string? username = User.FindFirstValue(ClaimTypes.Name);
            if (!string.IsNullOrWhiteSpace(username))
            {
                var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Username == username);
                if (user != null)
                {
                    return user.UserId;
                }
            }

            return 0;
        }
    }
}
