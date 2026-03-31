using Assigment.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Assigment.Controllers
{
    // DTO Hứng dữ liệu từ form Đăng ký của Vue.js
    public class RegisterDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string? Address { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? PhoneNumber { get; set; }
    }

    // DTO Hứng dữ liệu từ form Đăng nhập của Vue.js
    public class LoginDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class UpdateProfileDto
    {
        public string FullName { get; set; }
        public string? Address { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? PhoneNumber { get; set; }
    }

    public class GoogleLoginDto
    {
        public string IdToken { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly IConfiguration _configuration; // Dùng để đọc key bí mật trong appsettings.json

        public AuthController(UserManager<User> userManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _configuration = configuration;
        }

        // ==========================================
        // 1. ĐĂNG KÝ TÀI KHOẢN
        // Gọi: POST /api/Auth/Register
        // ==========================================
        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Kiểm tra email trùng
            var userExists = await _userManager.FindByEmailAsync(model.Email);
            if (userExists != null)
                return BadRequest(new { message = "Email này đã được sử dụng!" });

            // Tạo User mới
            var user = new User
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName,
                Address = model.Address,
                DateOfBirth = model.DateOfBirth,
                PhoneNumber = model.PhoneNumber,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            
            if (!result.Succeeded)
                return BadRequest(new { message = "Lỗi khi tạo tài khoản!", errors = result.Errors });

            // (Tùy chọn) Gán quyền mặc định là Customer
            // await _userManager.AddToRoleAsync(user, "Customer");

            return Ok(new { message = "Đăng ký tài khoản thành công!" });
        }

        // ==========================================
        // 2. ĐĂNG NHẬP (TRẢ VỀ TOKEN)
        // Gọi: POST /api/Auth/Login
        // ==========================================
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            // 1. Tìm User theo Email
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null || !user.IsActive)
                return Unauthorized(new { message = "Tài khoản không tồn tại hoặc đã bị khóa!" });

            // 2. Kiểm tra Mật khẩu
            var isPasswordValid = await _userManager.CheckPasswordAsync(user, model.Password);
            if (!isPasswordValid)
                return Unauthorized(new { message = "Sai mật khẩu!" });

            // 3. Lấy quyền (Roles) của User (Manager, Customer...)
            var userRoles = await _userManager.GetRolesAsync(user);
            var role = userRoles.FirstOrDefault() ?? "Customer";

            // (Đã xoá logic hardcode role ở đây)

            // 4. Gom thông tin User để nhét vào Token (Claims)
            var authClaims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim("FullName", user.FullName ?? ""),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) // ID duy nhất của Token
            };
            // Nhét quyền vào Token
            foreach (var userRole in userRoles)
            {
                authClaims.Add(new Claim(ClaimTypes.Role, userRole));
            }

            // 5. Sinh ra chữ ký bí mật để khóa Token lại
            // Đọc Key từ appsettings.json
            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                expires: DateTime.Now.AddHours(3), // Token sống trong 3 tiếng
                claims: authClaims,
                signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
            );

            // 6. Trả Token về cho Vue.js
            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token), // Đây chính là chuỗi Token
                expiration = token.ValidTo,
                user = new { 
                    id = user.Id, 
                    fullName = user.FullName, 
                    email = user.Email, 
                    userName = user.UserName,
                    role = role // Sử dụng role đã xác định ở trên
                }
            });
        }

        // ==========================================
        // 3. CẬP NHẬT THÔNG TIN CÁ NHÂN (CUSTOMER)
        // Gọi: PUT /api/Auth/UpdateProfile
        // ==========================================
        [HttpPut("UpdateProfile")]
        [Microsoft.AspNetCore.Authorization.Authorize] // Bất kỳ ai đăng nhập đều dùng được
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound(new { message = "Không tìm thấy tài khoản!" });

            user.FullName = model.FullName;
            user.Address = model.Address;
            user.DateOfBirth = model.DateOfBirth;
            user.PhoneNumber = model.PhoneNumber;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return BadRequest(new { message = "Lỗi khi cập nhật!", errors = result.Errors });

            return Ok(new { message = "Cập nhật thông tin thành công!", user = new {
                user.Id, user.FullName, user.Email, user.Address, user.DateOfBirth, user.PhoneNumber
            }});
        }

        // ==========================================
        // 4. ĐĂNG NHẬP BẰNG GOOGLE
        // Gọi: POST /api/Auth/GoogleLogin
        // ==========================================
        [HttpPost("GoogleLogin")]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginDto model)
        {
            try
            {
                using var httpClient = new HttpClient();
                var response = await httpClient.GetAsync($"https://oauth2.googleapis.com/tokeninfo?id_token={model.IdToken}");
                
                if (!response.IsSuccessStatusCode)
                    return BadRequest(new { message = "Token Google không hợp lệ!" });

                var json = await response.Content.ReadAsStringAsync();
                using var document = System.Text.Json.JsonDocument.Parse(json);
                var root = document.RootElement;
                
                if (!root.TryGetProperty("email", out var emailElement))
                    return BadRequest(new { message = "Không lấy được email từ Google!" });

                string email = emailElement.GetString() ?? "";
                string name = root.TryGetProperty("name", out var nameElement) ? (nameElement.GetString() ?? "Google User") : "Google User";
                
                var user = await _userManager.FindByEmailAsync(email);
                
                if (user == null)
                {
                    // Tự động tạo tài khoản nếu chưa có
                    user = new User
                    {
                        UserName = email,
                        Email = email,
                        FullName = name,
                        IsActive = true,
                        EmailConfirmed = true
                    };
                    var result = await _userManager.CreateAsync(user);
                    if (!result.Succeeded) return BadRequest(new { message = "Lỗi khi tạo tài khoản Google!" });
                    await _userManager.AddToRoleAsync(user, "Customer"); // Mặc định role Customer
                }
                else if (!user.IsActive)
                {
                    return Unauthorized(new { message = "Tài khoản của bạn đã bị khóa!" });
                }

                // Sinh JWT Token (tái sử dụng logic của Login thường)
                var userRoles = await _userManager.GetRolesAsync(user);
                var role = userRoles.FirstOrDefault() ?? "Customer";

                var authClaims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim("FullName", user.FullName ?? ""),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                };
                foreach (var userRole in userRoles)
                {
                    authClaims.Add(new Claim(ClaimTypes.Role, userRole));
                }

                var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
                var token = new JwtSecurityToken(
                    issuer: _configuration["Jwt:Issuer"],
                    audience: _configuration["Jwt:Audience"],
                    expires: DateTime.Now.AddHours(3),
                    claims: authClaims,
                    signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
                );

                return Ok(new
                {
                    token = new JwtSecurityTokenHandler().WriteToken(token),
                    expiration = token.ValidTo,
                    user = new { id = user.Id, fullName = user.FullName, email = user.Email, userName = user.UserName, role = role }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi Server khi đăng nhập Google", error = ex.Message });
            }
        }
    }
}