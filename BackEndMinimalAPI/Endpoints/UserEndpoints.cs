using Assigment.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BackEndMinimalAPI.Endpoints
{
    public class EditUserViewModel
    {
        public string Email { get; set; }
        public string FullName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public bool IsActive { get; set; }
        public string? Role { get; set; }
        public string? NewPassword { get; set; }
    }

    public static class UserEndpoints
    {
        public static void MapUserEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/User").WithTags("Users")
                .RequireAuthorization(new Microsoft.AspNetCore.Authorization.AuthorizeAttribute { Roles = "Manager,Admin" });

            group.MapGet("/Roles", async (RoleManager<IdentityRole> roleManager) =>
                Results.Ok(await roleManager.Roles.Select(r => r.Name).ToListAsync()))
                .WithSummary("Lấy danh sách chức vụ Roles")
                .WithDescription("Hiển thị Admin, Manager, Customer, Kitchen...");

            group.MapGet("/", async (UserManager<User> userManager) =>
            {
                var users = await userManager.Users.ToListAsync();
                var result = new List<object>();
                foreach (var u in users)
                {
                    var roles = await userManager.GetRolesAsync(u);
                    result.Add(new { u.Id, u.UserName, u.Email, u.FullName, u.PhoneNumber, u.Address, u.DateOfBirth, u.IsActive, Role = roles.FirstOrDefault() ?? "Customer" });
                }
                return Results.Ok(result);
            })
            .WithSummary("Lấy danh sách tất cả Người dùng")
            .WithDescription("Dành cho tính năng Quản lý User của Admin.");

            group.MapGet("/{id}", async (string id, UserManager<User> userManager) =>
            {
                var user = await userManager.FindByIdAsync(id);
                if (user == null) return Results.NotFound();
                var roles = await userManager.GetRolesAsync(user);
                return Results.Ok(new { user.Id, user.Email, user.FullName, user.PhoneNumber, user.Address, user.DateOfBirth, user.IsActive, Role = roles.FirstOrDefault() ?? "Customer" });
            })
            .WithSummary("Xem thông tin cá nhân bằng ID")
            .WithDescription("Chi tiết thông tin đăng nhập và Profile của 1 người dùng.");

            group.MapPost("/", async (EditUserViewModel model, UserManager<User> userManager) =>
            {
                var user = new User { UserName = model.Email, Email = model.Email, FullName = model.FullName, PhoneNumber = model.PhoneNumber, Address = model.Address, DateOfBirth = model.DateOfBirth, IsActive = model.IsActive, EmailConfirmed = true };
                var result = await userManager.CreateAsync(user, model.NewPassword ?? "Default@123");
                if (result.Succeeded)
                {
                    if (!string.IsNullOrEmpty(model.Role)) await userManager.AddToRoleAsync(user, model.Role);
                    return Results.Ok(new { message = "Thêm thành công!" });
                }
                return Results.BadRequest(result.Errors);
            })
            .WithSummary("Thêm mới Tài khoản (Quản lý)")
            .WithDescription("Tạo trực tiếp tài khoản và cấp phát phân quyền (Role) tương ứng.");

            group.MapPut("/{id}", async (string id, EditUserViewModel model, UserManager<User> userManager) =>
            {
                var user = await userManager.FindByIdAsync(id);
                if (user == null) return Results.NotFound();
                user.Email = model.Email; user.UserName = model.Email; user.FullName = model.FullName;
                user.PhoneNumber = model.PhoneNumber; user.Address = model.Address; user.DateOfBirth = model.DateOfBirth; user.IsActive = model.IsActive;

                if (!string.IsNullOrEmpty(model.NewPassword))
                {
                    var token = await userManager.GeneratePasswordResetTokenAsync(user);
                    await userManager.ResetPasswordAsync(user, token, model.NewPassword);
                }
                
                await userManager.UpdateAsync(user);

                var currentRole = (await userManager.GetRolesAsync(user)).FirstOrDefault();
                if (currentRole != model.Role && !string.IsNullOrEmpty(model.Role))
                {
                    if (currentRole != null) await userManager.RemoveFromRoleAsync(user, currentRole);
                    await userManager.AddToRoleAsync(user, model.Role);
                }

                return Results.Ok(new { message = "Cập nhật thành công!" });
            })
            .WithSummary("Sửa thông tin Tài khoản/Sửa Quyền")
            .WithDescription("Reset mật khẩu, thay đổi vai trò hoặc chặn (Deactivate) một tải khoản.");

            group.MapDelete("/{id}", async (string id, ClaimsPrincipal claims, UserManager<User> userManager) =>
            {
                var user = await userManager.FindByIdAsync(id);
                if (user == null) return Results.NotFound();
                if (claims.FindFirstValue(ClaimTypes.NameIdentifier) == id) return Results.BadRequest(new { message = "Không được xóa chính mình!" });
                if (user.Email == "admin@gmail.com") return Results.BadRequest(new { message = "Không được xóa Super Admin!" });
                
                await userManager.DeleteAsync(user);
                return Results.Ok(new { message = "Xóa thành công!" });
            })
            .WithSummary("Xóa rớt Tài khoản (Hard Delete)")
            .WithDescription("Chỉ cho phép tài khoản Admin xóa nhân sự. Không được tự xóa mình.");
        }
    }
}
