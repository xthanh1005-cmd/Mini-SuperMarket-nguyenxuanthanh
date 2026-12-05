
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;
using System.Text.RegularExpressions;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class CustomersController : ControllerBase
    {
        // Dữ liệu mẫu lưu tạm trên RAM
        private static readonly List<Customer> _customers = new()
        {
            new Customer
            {
                CustomerId = 1,
                CustomerName = "Nguyễn Văn A",
                PhoneNumber = "0901122334",
                Address = "Quận 1, TP. HCM",
                RewardPoints = 150,
                MembershipRank = "Vàng"
            },
            new Customer
            {
                CustomerId = 2,
                CustomerName = "Trần Thị B",
                PhoneNumber = "0918877665",
                Address = "Quận 3, TP. HCM",
                RewardPoints = 50,
                MembershipRank = "Bạc"
            },
            new Customer
            {
                CustomerId = 3,
                CustomerName = "Lê Văn C",
                PhoneNumber = "0983344556",
                Address = "Quận Gò Vấp, TP. HCM",
                RewardPoints = 10,
                MembershipRank = "Chuẩn"
            },
            new Customer
            {
                CustomerId = 4,
                CustomerName = "Phạm Hồng Nhung",
                PhoneNumber = "0988456789",
                Address = "Quận Bình Thạnh, TP. HCM",
                RewardPoints = 520,
                MembershipRank = "Bạch Kim"
            },
            new Customer
            {
                CustomerId = 5,
                CustomerName = "Võ Thành Nam",
                PhoneNumber = "0909567890",
                Address = "Quận Phú Nhuận, TP. HCM",
                RewardPoints = 80,
                MembershipRank = "Bạc"
            }
        };

        private static readonly string[] ValidRanks =
        {
            "Chuẩn", "Bạc", "Vàng", "Bạch Kim"
        };

        // Kiểm tra thông tin khách hàng
        private string? ValidateCustomer(Customer customer)
        {
            if (customer == null)
                return "Dữ liệu khách hàng không hợp lệ!";

            if (string.IsNullOrWhiteSpace(customer.CustomerName))
                return "Tên khách hàng không được để trống!";

            if (string.IsNullOrWhiteSpace(customer.PhoneNumber))
                return "Số điện thoại không được để trống!";

            string phone = customer.PhoneNumber.Trim();

            if (!Regex.IsMatch(phone, @"^0\d{9}$"))
                return "Số điện thoại phải gồm đúng 10 chữ số và bắt đầu bằng số 0!";

            if (customer.RewardPoints < 0 ||
                customer.RewardPoints > 1000000)
                return "Điểm tích lũy phải từ 0 đến 1.000.000!";

            if (!ValidRanks.Contains(customer.MembershipRank))
                return "Hạng thành viên không hợp lệ!";

            return null;
        }

        // 1. GET: Lấy toàn bộ khách hàng
        // GET /api/customers
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_customers);
        }

        // 2. GET: Lấy khách hàng theo ID
        // GET /api/customers/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var customer = _customers.FirstOrDefault(
                c => c.CustomerId == id
            );

            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng!"
                });
            }

            return Ok(customer);
        }

        // 3. SEARCH: Tìm kiếm khách hàng
        // GET /api/customers/search?keyword=...
        [HttpGet("search")]
        public IActionResult Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new
                {
                    message = "Vui lòng nhập tên hoặc số điện thoại cần tìm!"
                });
            }

            var result = _customers
                .Where(c =>
                    c.CustomerName.Contains(
                        keyword.Trim(),
                        StringComparison.OrdinalIgnoreCase
                    )
                    ||
                    c.PhoneNumber.Contains(keyword.Trim())
                )
                .ToList();

            return Ok(result);
        }

        // 4. POST: Thêm khách hàng
        // POST /api/customers
        // Admin và Cashier
        [HttpPost]
        public IActionResult Create([FromBody] Customer newCustomer)
        {
            // Kiểm tra dữ liệu
            string? error = ValidateCustomer(newCustomer);

            if (error != null)
            {
                return BadRequest(new
                {
                    message = error
                });
            }

            newCustomer.CustomerName =
                newCustomer.CustomerName.Trim();

            newCustomer.PhoneNumber =
                newCustomer.PhoneNumber.Trim();

            newCustomer.Address =
                newCustomer.Address?.Trim();

            // Kiểm tra trùng số điện thoại
            bool phoneExists = _customers.Any(
                c => c.PhoneNumber == newCustomer.PhoneNumber
            );

            if (phoneExists)
            {
                return Conflict(new
                {
                    message = "Số điện thoại này đã tồn tại trong hệ thống!"
                });
            }

            // Tự động tăng ID
            newCustomer.CustomerId = _customers.Count > 0
                ? _customers.Max(c => c.CustomerId) + 1
                : 1;

            _customers.Add(newCustomer);

            return CreatedAtAction(
                nameof(GetById),
                new { id = newCustomer.CustomerId },
                new
                {
                    message = "Thêm khách hàng thành công!",
                    data = newCustomer
                }
            );
        }

        // 5. PUT: Cập nhật khách hàng
        // PUT /api/customers/{id}
        // Admin và Cashier
        [HttpPut("{id}")]
        public IActionResult Update(
            int id,
            [FromBody] Customer updateCustomer)
        {
            var customer = _customers.FirstOrDefault(
                c => c.CustomerId == id
            );

            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng cần cập nhật!"
                });
            }

            // Kiểm tra dữ liệu
            string? error = ValidateCustomer(updateCustomer);

            if (error != null)
            {
                return BadRequest(new
                {
                    message = error
                });
            }

            string phone = updateCustomer.PhoneNumber.Trim();

            // Kiểm tra trùng số điện thoại với khách hàng khác
            bool phoneExists = _customers.Any(
                c => c.PhoneNumber == phone &&
                     c.CustomerId != id
            );

            if (phoneExists)
            {
                return Conflict(new
                {
                    message = "Số điện thoại này đã được sử dụng bởi khách hàng khác!"
                });
            }

            // Cập nhật thông tin
            customer.CustomerName =
                updateCustomer.CustomerName.Trim();

            customer.PhoneNumber = phone;

            customer.Address =
                updateCustomer.Address?.Trim();

            customer.RewardPoints =
                updateCustomer.RewardPoints;

            customer.MembershipRank =
                updateCustomer.MembershipRank;

            return Ok(new
            {
                message = "Cập nhật khách hàng thành công!",
                data = customer
            });
        }

        // 6. DELETE: Xóa khách hàng
        // DELETE /api/customers/{id}
        // Chỉ Admin
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var customer = _customers.FirstOrDefault(
                c => c.CustomerId == id
            );

            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng cần xóa!"
                });
            }

            _customers.Remove(customer);

            return Ok(new
            {
                message = "Xóa khách hàng thành công!"
            });
        }
    }
}
