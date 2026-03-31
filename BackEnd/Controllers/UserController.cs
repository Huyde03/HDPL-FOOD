using Assigment.Models;
using Assigment.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Assigment.Controllers
{
    // THÊM 2 CLASS NÀY VÀO ĐỂ FIX LỖI CS0246 TRONG USERCONTROLLER
    public class CreateUserViewModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public bool IsActive { get; set; }
        public string? Role { get; set; }
    }

    public class EditUserViewModel
    {
        public string Id { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public bool IsActive { get; set; }
        public string? Role { get; set; }
        public string? NewPassword { get; set; } // Dùng khi muốn đổi mật khẩu
    }

    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Manager,Admin")]
    public class UserController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;

        public UserController(UserManager<User> userManager, RoleManager<IdentityRole> roleManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        // ==========================================
        // 0. API HỖ TRỢ VUE.JS LẤY DANH SÁCH ROLE ĐỂ LÀM DROPDOWN
        // Gọi: GET /api/User/Roles
        // ==========================================
        [HttpGet("Roles")]
        public async Task<IActionResult> GetRoles()
        {
            var roles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();
            return Ok(roles);
        }

        // ==========================================
        // 1. DANH SÁCH USER (READ)
        // Gọi: GET /api/User
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _userManager.Users.ToListAsync();
            
            // Format lại dữ liệu trả về, không trả về HashPassword để bảo mật
            var result = new List<object>();
            foreach (var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);
                result.Add(new
                {
                    u.Id,
                    u.UserName,
                    u.Email,
                    u.FullName,
                    u.PhoneNumber,
                    u.Address,
                    u.DateOfBirth,
                    u.IsActive,
                    Role = roles.FirstOrDefault() ?? "Customer" // Lấy Role đầu tiên
                });
            }

            return Ok(result);
        }

        // ==========================================
        // 2. LẤY CHI TIẾT 1 USER ĐỂ ĐỔ DỮ LIỆU LÊN FORM SỬA
        // Gọi: GET /api/User/{id}
        // ==========================================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound(new { message = "Không tìm thấy người dùng!" });

            var roles = await _userManager.GetRolesAsync(user);

            var model = new EditUserViewModel
            {
                Id = user.Id,
                Email = user.Email,
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber,
                Address = user.Address,
                DateOfBirth = user.DateOfBirth,
                IsActive = user.IsActive,
                Role = roles.FirstOrDefault() ?? "Customer"
            };

            return Ok(model);
        }

        // ==========================================
        // 3. THÊM USER MỚI (CREATE)
        // Gọi: POST /api/User
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var user = new User
            {
                UserName = model.Email, // Dùng Email làm Username
                Email = model.Email,
                FullName = model.FullName,
                PhoneNumber = model.PhoneNumber,
                Address = model.Address,
                DateOfBirth = model.DateOfBirth,
                IsActive = model.IsActive,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                // Gán Role cho user mới
                if (!string.IsNullOrEmpty(model.Role))
                {
                    await _userManager.AddToRoleAsync(user, model.Role);
                }

                LogAction("Thêm Người Dùng", $"Đã tạo tài khoản mới: '{user.Email}' với quyền '{model.Role}'");

                return Ok(new { message = "Tạo tài khoản thành công!" });
            }

            return BadRequest(new { message = "Lỗi khi tạo tài khoản!", errors = result.Errors.Select(e => e.Description) });
        }

        // ==========================================
        // 4. CẬP NHẬT USER (UPDATE)
        // Gọi: PUT /api/User/{id}
        // ==========================================
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(string id, [FromBody] EditUserViewModel model)
        {
            if (id != model.Id) return BadRequest(new { message = "ID không hợp lệ!" });

            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null) return NotFound(new { message = "Không tìm thấy người dùng!" });

            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Cập nhật thông tin
            user.Email = model.Email;
            user.UserName = model.Email; 
            user.FullName = model.FullName;
            user.PhoneNumber = model.PhoneNumber;
            user.Address = model.Address;
            user.DateOfBirth = model.DateOfBirth;
            user.IsActive = model.IsActive;

            // Xử lý đổi mật khẩu (nếu có nhập)
            if (!string.IsNullOrEmpty(model.NewPassword))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var passResult = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);

                if (!passResult.Succeeded)
                {
                    return BadRequest(new { message = "Lỗi khi đổi mật khẩu!", errors = passResult.Errors.Select(e => e.Description) });
                }
            }

            var updateResult = await _userManager.UpdateAsync(user);

            // Cập nhật Role (Xóa cũ -> Thêm mới)
            var oldRoles = await _userManager.GetRolesAsync(user);
            var currentRole = oldRoles.FirstOrDefault();

            if (currentRole != model.Role && !string.IsNullOrEmpty(model.Role))
            {
                if (currentRole != null)
                {
                    await _userManager.RemoveFromRoleAsync(user, currentRole);
                }
                await _userManager.AddToRoleAsync(user, model.Role);
            }

            if (updateResult.Succeeded)
            {
                LogAction("Cập nhật Người Dùng", $"Đã cập nhật tài khoản: '{user.Email}' (ID: {user.Id})");
                return Ok(new { message = "Cập nhật thành công!" });
            }

            return BadRequest(new { message = "Lỗi cập nhật!", errors = updateResult.Errors.Select(e => e.Description) });
        }

        // ==========================================
        // 5. XÓA USER (DELETE)
        // Gọi: DELETE /api/User/{id}
        // ==========================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound(new { message = "Không tìm thấy người dùng!" });

            // --- LOGIC BẢO VỆ ADMIN ---
            // 1. Không cho xóa chính mình (Lấy ID từ Token)
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (currentUserId != null && currentUserId == id)
            {
                return BadRequest(new { message = "CẢNH BÁO: Bạn không thể xóa tài khoản đang đăng nhập!" });
            }

            // 2. Không cho xóa Admin gốc
            if (user.Email.ToLower() == "admin@gmail.com")
            {
                return BadRequest(new { message = "CẢNH BÁO: Không thể xóa tài khoản Super Admin!" });
            }

            var result = await _userManager.DeleteAsync(user);
            if (result.Succeeded)
            {
                LogAction("Xóa Người Dùng", $"Đã xóa tài khoản: '{user.Email}' (ID: {id})");
                return Ok(new { message = "Đã xóa người dùng vĩnh viễn!" });
            }

            return BadRequest(new { message = "Đã xảy ra lỗi khi xóa." });
        }
        private void LogAction(string action, string details)
        {
            var userName = User.Identity?.Name ?? "Admin/Manager";
            var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            _context.AuditLogs.Add(new AuditLog
            {
                UserId = userId,
                UserName = userName,
                Action = action,
                Details = details,
                Timestamp = DateTime.Now
            });
            _context.SaveChanges();
        }
    }
}