
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Tất cả API yêu cầu JWT Token hợp lệ
    public class CategoriesController : ControllerBase
    {
        // Dữ liệu mẫu lưu tạm trên bộ nhớ RAM (In-Memory)
        private static readonly List<Category> _categories = new()
        {
            new Category
            {
                CategoryId = 1,
                CategoryName = "Bánh kẹo & Đồ ăn vặt",
                Description = "Snack, bánh quy, kẹo dẻo"
            },
            new Category
            {
                CategoryId = 2,
                CategoryName = "Nước giải khát & Trà",
                Description = "Nước ngọt, nước khoáng, trà"
            },
            new Category
            {
                CategoryId = 3,
                CategoryName = "Sữa & Sản phẩm từ sữa",
                Description = "Sữa tươi, sữa chua, phô mai"
            },
            new Category
            {
                CategoryId = 4,
                CategoryName = "Mì gói & Thực phẩm ăn liền",
                Description = "Mì ăn liền, phở khô, cháo gói"
            },
            new Category
            {
                CategoryId = 5,
                CategoryName = "Gia vị & Dầu ăn",
                Description = "Nước mắm, hạt nêm, dầu thực vật"
            }
        };

        // ==========================================
        // 1. READ: LẤY TOÀN BỘ DANH SÁCH NHÓM HÀNG
        // GET /api/categories
        // Admin và Cashier đều được phép
        // ==========================================
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_categories);
        }

        // ==========================================
        // 2. READ: LẤY CHI TIẾT NHÓM HÀNG THEO ID
        // GET /api/categories/{id}
        // Admin và Cashier đều được phép
        // ==========================================
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var cat = _categories.FirstOrDefault(
                c => c.CategoryId == id
            );

            if (cat == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy nhóm hàng!"
                });
            }

            return Ok(cat);
        }

        // ==========================================
        // 3. SEARCH: TÌM KIẾM NHÓM HÀNG
        // GET /api/categories/search?keyword=...
        // Admin và Cashier đều được phép
        // ==========================================
        [HttpGet("search")]
        public IActionResult Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new
                {
                    message = "Vui lòng nhập từ khóa!"
                });
            }

            var result = _categories
                .Where(c => c.CategoryName.Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase
                ))
                .ToList();

            return Ok(result);
        }

        // ==========================================
        // 4. CREATE: THÊM MỚI NHÓM HÀNG
        // POST /api/categories
        // ADMIN VÀ CASHIER ĐƯỢC PHÉP
        // ==========================================
        [HttpPost]
        [Authorize(Roles = "Admin,Cashier")]
        public IActionResult Create([FromBody] Category newCat)
        {
            if (newCat == null ||
                string.IsNullOrWhiteSpace(newCat.CategoryName))
            {
                return BadRequest(new
                {
                    message = "Tên không được trống!"
                });
            }

            newCat.CategoryName = newCat.CategoryName.Trim();
            newCat.Description = newCat.Description?.Trim();

            // Tự động tăng ID tiếp theo
            newCat.CategoryId = _categories.Count > 0
                ? _categories.Max(c => c.CategoryId) + 1
                : 1;

            _categories.Add(newCat);

            return CreatedAtAction(
                nameof(GetById),
                new { id = newCat.CategoryId },
                newCat
            );
        }

        // ==========================================
        // 5. UPDATE: CẬP NHẬT NHÓM HÀNG
        // PUT /api/categories/{id}
        // ADMIN VÀ CASHIER ĐƯỢC PHÉP
        // ==========================================
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Cashier")]
        public IActionResult Update(
            int id,
            [FromBody] Category updateCat)
        {
            var cat = _categories.FirstOrDefault(
                c => c.CategoryId == id
            );

            if (cat == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy nhóm hàng cần sửa!"
                });
            }

            if (updateCat == null ||
                string.IsNullOrWhiteSpace(updateCat.CategoryName))
            {
                return BadRequest(new
                {
                    message = "Tên không được trống!"
                });
            }

            // Cập nhật giá trị mới
            cat.CategoryName = updateCat.CategoryName.Trim();
            cat.Description = updateCat.Description?.Trim();

            return NoContent();
        }

        // ==========================================
        // 6. DELETE: XÓA NHÓM HÀNG
        // DELETE /api/categories/{id}
        // CHỈ ADMIN ĐƯỢC PHÉP
        // ==========================================
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var cat = _categories.FirstOrDefault(
                c => c.CategoryId == id
            );

            if (cat == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy nhóm hàng cần xóa!"
                });
            }

            _categories.Remove(cat);

            return NoContent();
        }

        // ==========================================
        // 7. ADMIN DASHBOARD
        // GET /api/categories/admin-dashboard
        // CHỈ ADMIN ĐƯỢC PHÉP
        // ==========================================
        [HttpGet("admin-dashboard")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAdminDashboard()
        {
            return Ok(new
            {
                message = "Chào mừng Admin! Bạn có toàn quyền quản trị hệ thống siêu thị mini."
            });
        }

        // ==========================================
        // 8. STAFF POS
        // GET /api/categories/staff-pos
        // ADMIN VÀ CASHIER ĐƯỢC PHÉP
        // ==========================================
        [HttpGet("staff-pos")]
        [Authorize(Roles = "Admin,Cashier")]
        public IActionResult GetStaffPos()
        {
            return Ok(new
            {
                message = "Màn hình POS Thu ngân sẵn sàng phục vụ bán hàng."
            });
        }
    }
}
