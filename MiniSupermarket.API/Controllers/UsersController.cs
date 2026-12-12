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
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public UsersController(SupermarketDbContext context)
        {
            _context = context;
        }

        public sealed class CreateUserDto
        {
            public string Username { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
            public string FullName { get; set; } = string.Empty;
            public string Role { get; set; } = "Cashier";
            public bool IsActive { get; set; } = true;
        }

        public sealed class UpdateUserDto
        {
            public string FullName { get; set; } = string.Empty;
            public string? Password { get; set; }
            public string Role { get; set; } = "Cashier";
            public bool IsActive { get; set; } = true;
        }

        // 1. READ: Lấy toàn bộ tài khoản (ẩn PasswordHash)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _context.Users
                .AsNoTracking()
                .Select(u => new
                {
                    u.UserId,
                    u.Username,
                    u.FullName,
                    u.Role,
                    u.IsActive
                })
                .ToListAsync();

            return Ok(users);
        }

        // 2. READ: Lấy chi tiết 1 tài khoản
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _context.Users
                .AsNoTracking()
                .Where(u => u.UserId == id)
                .Select(u => new
                {
                    u.UserId,
                    u.Username,
                    u.FullName,
                    u.Role,
                    u.IsActive
                })
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy tài khoản trong CSDL!" });
            }

            return Ok(user);
        }

        // 3. SEARCH: Tìm kiếm tài khoản theo Username hoặc FullName
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Vui lòng nhập từ khóa tìm kiếm!" });
            }

            var result = await _context.Users
                .AsNoTracking()
                .Where(u => u.Username.Contains(keyword) || u.FullName.Contains(keyword))
                .Select(u => new
                {
                    u.UserId,
                    u.Username,
                    u.FullName,
                    u.Role,
                    u.IsActive
                })
                .ToListAsync();

            return Ok(result);
        }

        // 4. CREATE: Tạo mới tài khoản
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Username) ||
                string.IsNullOrWhiteSpace(dto.Password) ||
                string.IsNullOrWhiteSpace(dto.FullName))
            {
                return BadRequest(new { message = "Tên đăng nhập, mật khẩu và họ tên không được để trống!" });
            }

            string normalizedRole = NormalizeRole(dto.Role);
            if (string.IsNullOrEmpty(normalizedRole))
            {
                return BadRequest(new { message = "Vai trò chỉ chấp nhận Admin hoặc Cashier!" });
            }

            string username = dto.Username.Trim();
            if (await _context.Users.AnyAsync(u => u.Username == username))
            {
                return Conflict(new { message = "Tên đăng nhập đã tồn tại trong hệ thống!" });
            }

            var user = new User
            {
                Username = username,
                PasswordHash = AuthController.HashPassword(dto.Password),
                FullName = dto.FullName.Trim(),
                Role = normalizedRole,
                IsActive = dto.IsActive
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = user.UserId },
                new
                {
                    user.UserId,
                    user.Username,
                    user.FullName,
                    user.Role,
                    user.IsActive
                });
        }

        // 5. UPDATE: Cập nhật thông tin / quyền / mật khẩu (nếu có nhập)
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateUserDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FullName))
            {
                return BadRequest(new { message = "Họ tên không được để trống!" });
            }

            string normalizedRole = NormalizeRole(dto.Role);
            if (string.IsNullOrEmpty(normalizedRole))
            {
                return BadRequest(new { message = "Vai trò chỉ chấp nhận Admin hoặc Cashier!" });
            }

            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy tài khoản cần cập nhật!" });
            }

            user.FullName = dto.FullName.Trim();
            user.Role = normalizedRole;
            user.IsActive = dto.IsActive;

            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                user.PasswordHash = AuthController.HashPassword(dto.Password);
            }

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 6. DELETE: Xóa tài khoản (Chỉ Admin)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            string? currentUserIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(currentUserIdClaim, out int currentUserId) && currentUserId == id)
            {
                return BadRequest(new { message = "Không thể tự xóa tài khoản đang đăng nhập!" });
            }

            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy tài khoản cần xóa!" });
            }

            bool hasOrders = await _context.Orders.AnyAsync(o => o.UserId == id);
            if (hasOrders)
            {
                return BadRequest(new { message = "Tài khoản này đã lập hóa đơn nên không thể xóa (hãy khóa tài khoản thay thế)!" });
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static string NormalizeRole(string role)
        {
            if (string.Equals(role?.Trim(), "Admin", StringComparison.OrdinalIgnoreCase))
                return "Admin";
            if (string.Equals(role?.Trim(), "Cashier", StringComparison.OrdinalIgnoreCase))
                return "Cashier";
            return string.Empty;
        }
    }
}
