using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class OrderDetailsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public OrderDetailsController(SupermarketDbContext context)
        {
            _context = context;
        }

        public sealed class CreateOrderDetailDto
        {
            public int OrderId { get; set; }
            public int ProductId { get; set; }
            public int Quantity { get; set; }
        }

        public sealed class UpdateOrderDetailDto
        {
            public int Quantity { get; set; }
        }

        // 1. READ: Lấy toàn bộ chi tiết đơn hàng
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.OrderDetails
                .AsNoTracking()
                .Select(d => new
                {
                    d.OrderDetailId,
                    d.OrderId,
                    d.ProductId,
                    ProductName = d.Product != null ? d.Product.ProductName : "",
                    d.Quantity,
                    d.UnitPrice,
                    d.SubTotal
                })
                .ToListAsync();

            return Ok(list);
        }

        // 2. READ: Lấy danh sách chi tiết theo OrderId
        [HttpGet("by-order/{orderId}")]
        public async Task<IActionResult> GetByOrder(int orderId)
        {
            var list = await _context.OrderDetails
                .AsNoTracking()
                .Where(d => d.OrderId == orderId)
                .Select(d => new
                {
                    d.OrderDetailId,
                    d.OrderId,
                    d.ProductId,
                    ProductName = d.Product != null ? d.Product.ProductName : "",
                    d.Quantity,
                    d.UnitPrice,
                    d.SubTotal
                })
                .ToListAsync();

            return Ok(list);
        }

        // 3. READ: Lấy 1 dòng chi tiết theo ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var detail = await _context.OrderDetails
                .AsNoTracking()
                .Where(d => d.OrderDetailId == id)
                .Select(d => new
                {
                    d.OrderDetailId,
                    d.OrderId,
                    d.ProductId,
                    ProductName = d.Product != null ? d.Product.ProductName : "",
                    d.Quantity,
                    d.UnitPrice,
                    d.SubTotal
                })
                .FirstOrDefaultAsync();

            if (detail == null)
            {
                return NotFound(new { message = "Không tìm thấy chi tiết đơn hàng!" });
            }

            return Ok(detail);
        }

        // 4. CREATE: Thêm 1 dòng sản phẩm vào đơn hàng hiện có (Chỉ Admin)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateOrderDetailDto dto)
        {
            if (dto.Quantity <= 0)
            {
                return BadRequest(new { message = "Số lượng phải lớn hơn 0!" });
            }

            var order = await _context.Orders.FindAsync(dto.OrderId);
            if (order == null)
            {
                return NotFound(new { message = "Không tìm thấy đơn hàng!" });
            }

            var product = await _context.Products.FindAsync(dto.ProductId);
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm!" });
            }

            if (product.StockQuantity < dto.Quantity)
            {
                return BadRequest(new { message = $"Sản phẩm '{product.ProductName}' chỉ còn {product.StockQuantity} trong kho!" });
            }

            product.StockQuantity -= dto.Quantity;

            var detail = new OrderDetail
            {
                OrderId = dto.OrderId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                UnitPrice = product.Price,
                SubTotal = product.Price * dto.Quantity
            };

            _context.OrderDetails.Add(detail);
            await _context.SaveChangesAsync();

            order.TotalAmount = await _context.OrderDetails
                .Where(d => d.OrderId == dto.OrderId)
                .SumAsync(d => d.SubTotal);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = detail.OrderDetailId },
                new
                {
                    detail.OrderDetailId,
                    detail.OrderId,
                    detail.ProductId,
                    product.ProductName,
                    detail.Quantity,
                    detail.UnitPrice,
                    detail.SubTotal
                });
        }

        // 5. UPDATE: Cập nhật số lượng dòng chi tiết và đồng bộ tồn kho + tổng tiền (Chỉ Admin)
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateOrderDetailDto dto)
        {
            if (dto.Quantity <= 0)
            {
                return BadRequest(new { message = "Số lượng phải lớn hơn 0!" });
            }

            var detail = await _context.OrderDetails.FindAsync(id);
            if (detail == null)
            {
                return NotFound(new { message = "Không tìm thấy chi tiết đơn hàng!" });
            }

            var product = await _context.Products.FindAsync(detail.ProductId);
            var order = await _context.Orders.FindAsync(detail.OrderId);
            if (product == null || order == null)
            {
                return NotFound(new { message = "Không tìm thấy dữ liệu đơn hàng hoặc sản phẩm liên quan!" });
            }

            int delta = dto.Quantity - detail.Quantity;
            if (delta > 0 && product.StockQuantity < delta)
            {
                return BadRequest(new { message = $"Kho không đủ! Chỉ còn {product.StockQuantity} sản phẩm." });
            }

            product.StockQuantity -= delta;
            detail.Quantity = dto.Quantity;
            detail.SubTotal = detail.UnitPrice * dto.Quantity;

            await _context.SaveChangesAsync();

            order.TotalAmount = await _context.OrderDetails
                .Where(d => d.OrderId == detail.OrderId)
                .SumAsync(d => d.SubTotal);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // 6. DELETE: Xóa 1 dòng chi tiết đơn hàng (Chỉ Admin)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var detail = await _context.OrderDetails.FindAsync(id);
            if (detail == null)
            {
                return NotFound(new { message = "Không tìm thấy chi tiết đơn hàng cần xóa!" });
            }

            var product = await _context.Products.FindAsync(detail.ProductId);
            if (product != null)
            {
                product.StockQuantity += detail.Quantity;
            }

            int orderId = detail.OrderId;
            _context.OrderDetails.Remove(detail);
            await _context.SaveChangesAsync();

            var order = await _context.Orders.FindAsync(orderId);
            if (order != null)
            {
                order.TotalAmount = await _context.OrderDetails
                    .Where(d => d.OrderId == orderId)
                    .SumAsync(d => d.SubTotal);
                await _context.SaveChangesAsync();
            }

            return NoContent();
        }
    }
}
