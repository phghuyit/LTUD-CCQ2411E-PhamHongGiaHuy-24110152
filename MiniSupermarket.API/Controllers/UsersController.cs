using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Model;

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

        // 1. GET /api/users: Lấy danh sách tài khoản nhân viên (ẩn PasswordHash)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await QueryProjectedUsers().ToListAsync();
            return Ok(users);
        }

        // 2. GET /api/users/{id}: Lấy chi tiết 1 nhân viên theo ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await QueryProjectedUsers()
                .FirstOrDefaultAsync(u => u.UserId == id);

            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy tài khoản nhân viên!" });
            }

            return Ok(user);
        }

        // 3. GET /api/users/search?keyword=...: Tìm theo username, họ tên hoặc vai trò
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Vui lòng nhập từ khóa tìm kiếm!" });
            }

            var users = await QueryProjectedUsers()
                .Where(u => u.Username.Contains(keyword)
                         || u.FullName.Contains(keyword)
                         || u.Role.Contains(keyword))
                .ToListAsync();

            return Ok(users);
        }

        // 4. POST /api/users: Tạo tài khoản nhân viên mới
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var username = request.Username.Trim();
            if (await _context.Users.AnyAsync(u => u.Username == username))
            {
                return Conflict(new { message = "Tên tài khoản này đã tồn tại!" });
            }

            var user = new User
            {
                Username = username,
                PasswordHash = request.Password,
                FullName = request.FullName.Trim(),
                Role = request.Role.Trim(),
                IsActive = request.IsActive
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var created = await QueryProjectedUsers()
                .FirstAsync(u => u.UserId == user.UserId);

            return CreatedAtAction(nameof(GetById), new { id = user.UserId }, created);
        }

        // 5. PUT /api/users/{id}: Cập nhật thông tin nhân viên (chỉ đổi mật khẩu nếu có truyền Password)
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateUserRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy tài khoản nhân viên cần sửa!" });
            }

            var username = request.Username.Trim();
            if (await _context.Users.AnyAsync(u => u.UserId != id && u.Username == username))
            {
                return Conflict(new { message = "Tên tài khoản này đã tồn tại!" });
            }

            user.Username = username;
            if (!string.IsNullOrEmpty(request.Password))
            {
                user.PasswordHash = request.Password;
            }
            user.FullName = request.FullName.Trim();
            user.Role = request.Role.Trim();
            user.IsActive = request.IsActive;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 6. DELETE /api/users/{id}: Xóa tài khoản nhân viên (chặn tự xóa tài khoản đang đăng nhập)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy tài khoản nhân viên cần xóa!" });
            }

            if (string.Equals(user.Username, User.Identity?.Name, StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { message = "Không thể tự xóa tài khoản đang đăng nhập!" });
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private IQueryable<UserResponseDto> QueryProjectedUsers()
        {
            return _context.Users
                .AsNoTracking()
                .Select(u => new UserResponseDto
                {
                    UserId = u.UserId,
                    Username = u.Username,
                    FullName = u.FullName,
                    Role = u.Role,
                    IsActive = u.IsActive
                });
        }
    }

    public class CreateUserRequest
    {
        [Required(ErrorMessage = "Tên tài khoản không được để trống!")]
        [StringLength(50, ErrorMessage = "Tên tài khoản không vượt quá 50 ký tự!")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mật khẩu không được để trống!")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Họ tên không được để trống!")]
        [StringLength(100, ErrorMessage = "Họ tên không vượt quá 100 ký tự!")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vai trò không được để trống!")]
        [StringLength(50)]
        public string Role { get; set; } = "Cashier";

        public bool IsActive { get; set; } = true;
    }

    public class UpdateUserRequest
    {
        [Required(ErrorMessage = "Tên tài khoản không được để trống!")]
        [StringLength(50, ErrorMessage = "Tên tài khoản không vượt quá 50 ký tự!")]
        public string Username { get; set; } = string.Empty;

        public string? Password { get; set; }

        [Required(ErrorMessage = "Họ tên không được để trống!")]
        [StringLength(100, ErrorMessage = "Họ tên không vượt quá 100 ký tự!")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vai trò không được để trống!")]
        [StringLength(50)]
        public string Role { get; set; } = "Cashier";

        public bool IsActive { get; set; } = true;
    }

    public class UserResponseDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
