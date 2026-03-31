using Assigment.Data;
using Assigment.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BackEndMinimalAPI.Endpoints
{
    public class ValidateVoucherDto
    {
        public string Code { get; set; } = "";
        public decimal CartTotal { get; set; }
        public string? UserId { get; set; }
    }

    public static class VoucherEndpoints
    {
        public static void MapVoucherEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/Voucher").WithTags("Voucher");

            group.MapGet("/", async (ApplicationDbContext db) => Results.Ok(await db.Vouchers.OrderByDescending(v => v.VoucherId).ToListAsync())).RequireAuthorization(new Microsoft.AspNetCore.Authorization.AuthorizeAttribute { Roles = "Manager,Admin" })
                .WithSummary("Lấy danh sách các Mã phát hành")
                .WithDescription("Hiển thị mọi Voucher trong Database.");

            group.MapGet("/{id:int}", async (int id, ApplicationDbContext db) =>
            {
                var voucher = await db.Vouchers.FindAsync(id);
                return voucher != null ? Results.Ok(voucher) : Results.NotFound(new { message = "Mã giảm giá không tồn tại." });
            }).RequireAuthorization(new Microsoft.AspNetCore.Authorization.AuthorizeAttribute { Roles = "Manager,Admin" })
            .WithSummary("Xem thông tin chi tiết một Mã giảm giá")
            .WithDescription("Gồm loại mã Phần trăm hay Cố định, thời gian hết hạn...");

            group.MapPost("/", async (Voucher voucher, ApplicationDbContext db, ClaimsPrincipal user) =>
            {
                var code = voucher.Code.Trim().ToUpper();
                if (await db.Vouchers.AnyAsync(v => v.Code.ToUpper() == code)) return Results.BadRequest(new { message = "Mã giảm giá này đã tồn tại!" });

                voucher.Code = code;
                db.Vouchers.Add(voucher);
                LogAction(db, user, "Thêm Mã Giảm Giá", $"Đã thêm voucher mới: '{voucher.Code}'");
                await db.SaveChangesAsync();
                return Results.Ok(voucher);
            }).RequireAuthorization(new Microsoft.AspNetCore.Authorization.AuthorizeAttribute { Roles = "Manager,Admin" })
            .WithSummary("Tạo Mã phát hành Voucher mới")
            .WithDescription("Có ghi log tác vụ Audit Logs sau khi sinh mã.");

            group.MapPut("/{id:int}", async (int id, Voucher voucher, ApplicationDbContext db, ClaimsPrincipal user) =>
            {
                if (id != voucher.VoucherId) return Results.BadRequest(new { message = "ID không trùng khớp." });
                var existing = await db.Vouchers.FindAsync(id);
                if (existing == null) return Results.NotFound(new { message = "Mã giảm giá không tồn tại." });

                var newCode = voucher.Code.Trim().ToUpper();
                if (existing.Code.ToUpper() != newCode && await db.Vouchers.AnyAsync(v => v.Code.ToUpper() == newCode)) return Results.BadRequest(new { message = "Mã giảm giá này đã tồn tại!" });

                existing.Code = newCode; existing.UserId = voucher.UserId; existing.DiscountType = voucher.DiscountType;
                existing.DiscountValue = voucher.DiscountValue; existing.MinOrderAmount = voucher.MinOrderAmount;
                existing.ExpiryDate = voucher.ExpiryDate; existing.IsActive = voucher.IsActive; existing.MaxUses = voucher.MaxUses;

                LogAction(db, user, "Cập nhật Mã Giảm Giá", $"Đã cập nhật voucher: '{voucher.Code}' (ID: {id})");
                await db.SaveChangesAsync();
                return Results.Ok(new { message = "Cập nhật thành công!" });
            }).RequireAuthorization(new Microsoft.AspNetCore.Authorization.AuthorizeAttribute { Roles = "Manager,Admin" })
            .WithSummary("Sửa Mã phát hành Voucher")
            .WithDescription("Cập nhật lại loại giá trị mã, hoặc thay đổi số lượng còn lại.");

            group.MapDelete("/{id:int}", async (int id, ApplicationDbContext db, ClaimsPrincipal user) =>
            {
                var voucher = await db.Vouchers.FindAsync(id);
                if (voucher == null) return Results.NotFound(new { message = "Mã giảm giá không tồn tại." });
                LogAction(db, user, "Xóa Mã Giảm Giá", $"Đã xóa voucher: '{voucher.Code}' (ID: {id})");
                db.Vouchers.Remove(voucher);
                await db.SaveChangesAsync();
                return Results.Ok(new { message = "Đã xóa mã giảm giá thành công!" });
            }).RequireAuthorization(new Microsoft.AspNetCore.Authorization.AuthorizeAttribute { Roles = "Manager,Admin" })
            .WithSummary("Xóa 1 Mã giảm giá (Voucher)")
            .WithDescription("Nếu bị sai lầm có thể Xóa hẳn (Hard-Delete).");

            group.MapPost("/Validate", async (ValidateVoucherDto dto, ApplicationDbContext db) =>
            {
                var normalizedCode = dto.Code.Trim().ToUpper();
                var voucher = await db.Vouchers.FirstOrDefaultAsync(v => v.Code.ToUpper() == normalizedCode);

                if (voucher == null) return Results.Ok(new { isValid = false, discountAmount = 0, message = "Mã giảm giá không tồn tại." });
                if (!voucher.IsActive) return Results.Ok(new { isValid = false, discountAmount = 0, message = "Mã giảm giá đã bị vô hiệu hóa." });
                if (DateTime.Now > voucher.ExpiryDate) return Results.Ok(new { isValid = false, discountAmount = 0, message = "Mã giảm giá đã hết hạn." });
                if (voucher.UsedCount >= voucher.MaxUses) return Results.Ok(new { isValid = false, discountAmount = 0, message = "Mã giảm giá đã được sử dụng hết số lượt." });
                if (!string.IsNullOrEmpty(voucher.UserId) && voucher.UserId != dto.UserId) return Results.Ok(new { isValid = false, discountAmount = 0, message = "Mã giảm giá này không dành cho tài khoản của bạn." });
                if (dto.CartTotal < voucher.MinOrderAmount) return Results.Ok(new { isValid = false, discountAmount = 0, message = $"Đơn hàng chưa đủ {voucher.MinOrderAmount:N0}₫ để áp dụng." });

                decimal discountAmount = voucher.DiscountType == "Percent" ? Math.Round(dto.CartTotal * voucher.DiscountValue / 100) : voucher.DiscountValue;
                discountAmount = Math.Min(discountAmount, dto.CartTotal);
                return Results.Ok(new { isValid = true, discountAmount, message = $"Áp dụng thành công! Được giảm {discountAmount:N0}₫" });
            })
            .WithSummary("API Xác thực Mã Giảm Giá trước khi Đặt")
            .WithDescription("Kiểm tra Voucher có bị hết lượt dùng, hết hạn, hoặc bị vô hiệu không, sau đó tính ra số Tiền giảm bớt.");
        }

        private static void LogAction(ApplicationDbContext db, ClaimsPrincipal user, string action, string details)
        {
            var userName = user.Identity?.Name ?? "Admin/Manager";
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            db.AuditLogs.Add(new AuditLog { UserId = userId, UserName = userName, Action = action, Details = details, Timestamp = DateTime.Now });
        }
    }
}
