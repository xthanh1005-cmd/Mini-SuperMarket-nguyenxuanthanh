using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/products
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        // Tiêm DbContext thông qua Constructor Injection
        public ProductsController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. READ: Lấy toàn bộ danh sách sản phẩm kèm thông tin nhóm hàng (GET /api/products)
        [HttpGet]
        [Authorize(Roles = "Admin,Cashier,Warehouse")]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .ToListAsync();
            return Ok(list);
        }

        // 2. READ: Lấy chi tiết một sản phẩm theo ID (GET /api/products/{id})
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Cashier,Warehouse")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm trong CSDL!" });
            }
            return Ok(product);
        }

        // 2b. READ: Tra cứu nhanh sản phẩm theo mã vạch (GET /api/products/barcode/{barcode})
        [HttpGet("barcode/{barcode}")]
        [Authorize(Roles = "Admin,Cashier,Warehouse")]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
            {
                return BadRequest(new { message = "Vui lòng cung cấp mã vạch sản phẩm!" });
            }

            string trimmed = barcode.Trim();
            var product = await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Barcode == trimmed);

            if (product == null)
            {
                return NotFound(new { message = $"Không tìm thấy sản phẩm có mã vạch '{trimmed}'!" });
            }

            return Ok(product);
        }

        // 3. SEARCH: Tìm kiếm sản phẩm theo Tên hoặc Mã vạch (GET /api/products/search?keyword=...)
        [HttpGet("search")]
        [Authorize(Roles = "Admin,Cashier,Warehouse")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Vui lòng nhập tên sản phẩm hoặc mã vạch cần tìm!" });
            }

            var result = await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .Where(p => p.ProductName.Contains(keyword) || p.Barcode.Contains(keyword))
                .ToListAsync();

            return Ok(result);
        }

        // 4. FILTER: Lọc sản phẩm theo mã nhóm hàng (GET /api/products/by-category/{categoryId})
        [HttpGet("by-category/{categoryId}")]
        [Authorize(Roles = "Admin,Cashier,Warehouse")]
        public async Task<IActionResult> GetByCategory(int categoryId)
        {
            var result = await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .Where(p => p.CategoryId == categoryId)
                .ToListAsync();

            return Ok(result);
        }

        // 5. CREATE: Thêm mới sản phẩm vào SQL Server (POST /api/products) - Admin, Warehouse
        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Create([FromBody] Product newProduct)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (newProduct.Price < 0 || newProduct.StockQuantity < 0)
            {
                return BadRequest(new { message = "Giá bán và số lượng tồn kho phải lớn hơn hoặc bằng 0!" });
            }

            if (!await _context.Categories.AnyAsync(c => c.CategoryId == newProduct.CategoryId))
            {
                return BadRequest(new { message = "Nhóm hàng được chọn không tồn tại!" });
            }

            if (await _context.Products.AnyAsync(p => p.Barcode == newProduct.Barcode))
            {
                return Conflict(new { message = "Mã vạch sản phẩm này đã tồn tại trong hệ thống!" });
            }

            newProduct.Category = null;
            _context.Products.Add(newProduct);
            await _context.SaveChangesAsync();

            await _context.Entry(newProduct).Reference(p => p.Category).LoadAsync();

            return CreatedAtAction(nameof(GetById), new { id = newProduct.ProductId }, newProduct);
        }

        // 6. UPDATE: Cập nhật thông tin sản phẩm (PUT /api/products/{id}) - Admin, Warehouse
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Update(int id, [FromBody] Product updateProduct)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (updateProduct.Price < 0 || updateProduct.StockQuantity < 0)
            {
                return BadRequest(new { message = "Giá bán và số lượng tồn kho phải lớn hơn hoặc bằng 0!" });
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm cần sửa!" });
            }

            if (!await _context.Categories.AnyAsync(c => c.CategoryId == updateProduct.CategoryId))
            {
                return BadRequest(new { message = "Nhóm hàng được chọn không tồn tại!" });
            }

            if (await _context.Products.AnyAsync(p => p.Barcode == updateProduct.Barcode && p.ProductId != id))
            {
                return Conflict(new { message = "Mã vạch này đã thuộc về sản phẩm khác!" });
            }

            product.Barcode = updateProduct.Barcode;
            product.ProductName = updateProduct.ProductName;
            product.Price = updateProduct.Price;
            product.StockQuantity = updateProduct.StockQuantity;
            product.CategoryId = updateProduct.CategoryId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 7. DELETE: Xóa sản phẩm khỏi SQL Server (DELETE /api/products/{id}) - Admin, Warehouse
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm cần xóa!" });
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
