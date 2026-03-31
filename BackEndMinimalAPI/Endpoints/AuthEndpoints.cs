using Assigment.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BackEndMinimalAPI.Endpoints
{
    public class RegisterDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string? Address { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? PhoneNumber { get; set; }
    }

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

    public static class AuthEndpoints
    {
        public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/Auth").WithTags("Auth");

            group.MapPost("/Register", async (RegisterDto model, UserManager<User> userManager) =>
            {
                var userExists = await userManager.FindByEmailAsync(model.Email);
                if (userExists != null) return Results.BadRequest(new { message = "Email này đã được sử dụng!" });

                var user = new User
                {
                    UserName = model.Email, Email = model.Email, FullName = model.FullName,
                    Address = model.Address, DateOfBirth = model.DateOfBirth, PhoneNumber = model.PhoneNumber,
                    IsActive = true
                };

                var result = await userManager.CreateAsync(user, model.Password);
                if (!result.Succeeded) return Results.BadRequest(new { message = "Lỗi khi tạo tài khoản!", errors = result.Errors });

                return Results.Ok(new { message = "Đăng ký tài khoản thành công!" });
            })
            .WithSummary("Đăng ký tài khoản mới")
            .WithDescription("Khách hàng tạo tài khoản mới. Trả về thông báo thành công nếu hợp lệ.");

            group.MapPost("/Login", async (LoginDto model, UserManager<User> userManager, IConfiguration config) =>
            {
                var user = await userManager.FindByEmailAsync(model.Email);
                if (user == null || !user.IsActive) return Results.Unauthorized();

                var isPasswordValid = await userManager.CheckPasswordAsync(user, model.Password);
                if (!isPasswordValid) return Results.Unauthorized();

                var role = (await userManager.GetRolesAsync(user)).FirstOrDefault() ?? "Customer";
                var tokenResult = GenerateJwtToken(user, role, config);

                return Results.Ok(tokenResult);
            })
            .WithSummary("Đăng nhập")
            .WithDescription("Hỗ trợ tài khoản đăng nhập để lấy JWT Token và thông tin User.");

            group.MapPut("/UpdateProfile", async (UpdateProfileDto model, ClaimsPrincipal userClaim, UserManager<User> userManager) =>
            {
                var userId = userClaim.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId)) return Results.Unauthorized();

                var user = await userManager.FindByIdAsync(userId);
                if (user == null) return Results.NotFound(new { message = "Tài khoản không tồn tại" });

                user.FullName = model.FullName;
                user.Address = model.Address;
                user.DateOfBirth = model.DateOfBirth;
                user.PhoneNumber = model.PhoneNumber;

                await userManager.UpdateAsync(user);
                return Results.Ok(new { message = "Cập nhật thành công!" });
            }).RequireAuthorization()
            .WithSummary("Cập nhật thông tin cá nhân (Cần Đăng nhập)")
            .WithDescription("Cập nhật thông tin cá nhân dựa vào Token truyền trên Header.");

            group.MapPost("/GoogleLogin", async (GoogleLoginDto model, UserManager<User> userManager, IConfiguration config) =>
            {
                using var httpClient = new HttpClient();
                var response = await httpClient.GetAsync($"https://oauth2.googleapis.com/tokeninfo?id_token={model.IdToken}");
                if (!response.IsSuccessStatusCode) return Results.BadRequest(new { message = "Token Google không hợp lệ!" });

                var json = await response.Content.ReadAsStringAsync();
                using var document = System.Text.Json.JsonDocument.Parse(json);
                var root = document.RootElement;
                
                string email = root.GetProperty("email").GetString() ?? "";
                string name = root.TryGetProperty("name", out var nameElement) ? (nameElement.GetString() ?? "Google User") : "Google User";

                var user = await userManager.FindByEmailAsync(email);
                if (user == null)
                {
                    user = new User { UserName = email, Email = email, FullName = name, IsActive = true, EmailConfirmed = true };
                    await userManager.CreateAsync(user);
                    await userManager.AddToRoleAsync(user, "Customer");
                }
                else if (!user.IsActive) return Results.Unauthorized();

                var role = (await userManager.GetRolesAsync(user)).FirstOrDefault() ?? "Customer";
                return Results.Ok(GenerateJwtToken(user, role, config));
            })
            .WithSummary("Đăng nhập bằng Google")
            .WithDescription("Truyền vào IdToken lấy từ Google Core để tạo hoặc xác thực tài khoản và trả về JWT Token.");
        }

        private static object GenerateJwtToken(User user, string role, IConfiguration config)
        {
            var authClaims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim("FullName", user.FullName ?? ""),
                new Claim(ClaimTypes.Role, role),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]));
            var token = new JwtSecurityToken(
                issuer: config["Jwt:Issuer"], audience: config["Jwt:Audience"],
                expires: DateTime.Now.AddHours(3), claims: authClaims,
                signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
            );

            return new { token = new JwtSecurityTokenHandler().WriteToken(token), expiration = token.ValidTo, user = new { id = user.Id, fullName = user.FullName, email = user.Email, role } };
        }
    }
}
