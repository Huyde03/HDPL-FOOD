using Assigment.Data;
using Assigment.Models;
using Assigment.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BackEndMinimalAPI.Endpoints
{
    public class CartItemRequest
    {
        public int? FoodItemId { get; set; }
        public int? ComboId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }

    public class CheckoutDto
    {
        public string? UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string ShippingAddress { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Note { get; set; }
        public bool RequestInvoice { get; set; }
        public string? VoucherCode { get; set; }
        public List<CartItemRequest> CartItems { get; set; } = new List<CartItemRequest>();
    }

    public class UpdateOrderStatusDto
    {
        public string Status { get; set; } = string.Empty;
    }

    public static class OrderEndpoints
    {
        public static void MapOrderEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/Orders").WithTags("Orders");

            group.MapPost("/Checkout", async (CheckoutDto model, ApplicationDbContext db, IEmailSender emailSender) =>
            {
                if (model.CartItems == null || !model.CartItems.Any()) return Results.BadRequest(new { message = "Giỏ hàng trống!" });

                string orderCode = "HDPL-" + DateTime.Now.ToString("yyyyMMdd") + "-" + Guid.NewGuid().ToString().Substring(0, 4).ToUpper();
                decimal totalAmount = model.CartItems.Sum(item => item.Quantity * item.Price);
                decimal discountAmount = 0;

                if (!string.IsNullOrEmpty(model.VoucherCode))
                {
                    var voucher = await db.Vouchers.FirstOrDefaultAsync(v => v.Code.ToUpper() == model.VoucherCode.Trim().ToUpper());
                    if (voucher != null && voucher.IsActive && DateTime.Now <= voucher.ExpiryDate && voucher.UsedCount < voucher.MaxUses && totalAmount >= voucher.MinOrderAmount)
                    {
                        if (!string.IsNullOrEmpty(voucher.UserId) && voucher.UserId != model.UserId) return Results.BadRequest(new { message = "Mã giảm giá này không dành cho tài khoản của bạn." });
                        discountAmount = voucher.DiscountType == "Percent" ? Math.Round(totalAmount * voucher.DiscountValue / 100) : voucher.DiscountValue;
                        discountAmount = Math.Min(discountAmount, totalAmount);
                        voucher.UsedCount++;
                    }
                }

                var order = new Order
                {
                    OrderCode = orderCode, UserId = model.UserId, FullName = model.FullName, Email = model.Email,
                    OrderDate = DateTime.Now, ShippingAddress = model.ShippingAddress, PhoneNumber = model.PhoneNumber,
                    Note = model.Note, Status = "Pending", RequestInvoice = model.RequestInvoice, TotalAmount = totalAmount - discountAmount
                };

                db.Orders.Add(order);
                await db.SaveChangesAsync();

                foreach (var item in model.CartItems)
                {
                    string? snapshotName = null;
                    if (item.FoodItemId.HasValue) snapshotName = (await db.FoodItems.FindAsync(item.FoodItemId.Value))?.Name;
                    else if (item.ComboId.HasValue) snapshotName = (await db.Combos.FindAsync(item.ComboId.Value))?.Name;

                    db.OrderDetails.Add(new OrderDetail { OrderId = order.OrderId, FoodItemId = item.FoodItemId, ComboId = item.ComboId, Quantity = item.Quantity, Price = item.Price, FoodNameSnapshot = snapshotName });
                }
                await db.SaveChangesAsync();

                if (model.RequestInvoice && !string.IsNullOrEmpty(model.Email))
                {
                    try { await emailSender.SendAsync(model.Email, $"Xác nhận đơn: {orderCode}", $"<p>Mã đơn hàng: <strong>{orderCode}</strong></p><p>Tổng tiền: <strong>{order.TotalAmount:N0}đ</strong></p>"); } catch { }
                }

                return Results.Ok(new { success = true, orderCode, orderId = order.OrderId });
            })
            .WithSummary("Thanh toán Checkout Hệ thống Đơn hàng")
            .WithDescription("Khách hàng truyền lên Danh sách Giỏ hàng (Món lẻ & Combo) cùng mã Giảm giá (nếu có) để tạo Đơn hàng.");

            group.MapGet("/Track/{orderCode}", async (string orderCode, ApplicationDbContext db) =>
            {
                var cleanCode = orderCode.Trim().ToUpper();
                var order = await db.Orders.Include(o => o.OrderDetails).ThenInclude(od => od.FoodItem).Include(o => o.OrderDetails).ThenInclude(od => od.Combo)
                    .FirstOrDefaultAsync(o => o.OrderCode.ToUpper() == cleanCode);
                
                if (order == null) return Results.NotFound();

                return Results.Ok(new { order.OrderId, order.OrderCode, order.OrderDate, order.FullName, order.PhoneNumber, order.ShippingAddress, order.Status, order.TotalAmount, Items = order.OrderDetails.Select(od => new { od.FoodItemId, od.ComboId, FoodName = od.FoodNameSnapshot ?? (od.FoodItem?.Name ?? (od.Combo?.Name ?? "Đã xóa")), od.Quantity, od.Price }) });
            })
            .WithSummary("Tra cứu nhanh Đơn Hàng (OrderTracking)")
            .WithDescription("Ai cũng có thể dùng Mã Code (VD: HDPL-xxx) gửi Email/SMS để tra cứu tiến độ Đơn.");

            group.MapGet("/", async (ApplicationDbContext db) => Results.Ok(await db.Orders.OrderByDescending(o => o.OrderDate).ToListAsync()))
                .RequireAuthorization(new Microsoft.AspNetCore.Authorization.AuthorizeAttribute { Roles = "Manager,Admin,Accountant,Kitchen" })
                .WithSummary("Tra cứu Danh sách Đơn Hàng tổng quan (Cho Nhân viên)")
                .WithDescription("Hỗ trợ Ban quản lý, Thu ngân hoặc Bếp trả toàn bộ Đơn mới nhất.");

            group.MapGet("/{id:int}", async (int id, ApplicationDbContext db) =>
            {
                var order = await db.Orders.Include(o => o.OrderDetails).ThenInclude(od => od.FoodItem).Include(o => o.OrderDetails).ThenInclude(od => od.Combo).ThenInclude(c => c!.ComboItems).ThenInclude(ci => ci.FoodItem).FirstOrDefaultAsync(o => o.OrderId == id);
                if (order == null) return Results.NotFound();
                return Results.Ok(new { order.OrderId, order.Status, order.TotalAmount, order.ShippingAddress, Items = order.OrderDetails.Select(od => new { od.FoodItemId, od.ComboId, FoodName = od.FoodNameSnapshot ?? (od.FoodItem?.Name ?? (od.Combo?.Name ?? "Đã xóa")), od.Quantity, od.Price, ComboItems = od.Combo?.ComboItems.Select(ci => new { FoodName = ci.FoodItem?.Name ?? "Trống", ci.Quantity }) }) });
            }).RequireAuthorization(new Microsoft.AspNetCore.Authorization.AuthorizeAttribute { Roles = "Manager,Admin,Accountant,Kitchen" })
            .WithSummary("Lấy Chi tiết Nội dung Đơn hàng (Dành cho Quản trị)")
            .WithDescription("Hiển thị mọi thông tin về giá, cấu trúc Combo đi kèm trong của Khách.");

            group.MapPut("/{id:int}/Status", async (int id, UpdateOrderStatusDto model, ApplicationDbContext db, System.Security.Claims.ClaimsPrincipal user) =>
            {
                var order = await db.Orders.FindAsync(id);
                if (order == null) return Results.NotFound();

                var role = user.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.Role)?.Value;
                var validTransitions = new Dictionary<string, List<string>> { { "Pending", new List<string> { "Preparing" } }, { "Preparing", new List<string> { "Shipping" } }, { "Shipping", new List<string> { "Completed" } }, { "Completed", new() }, { "Cancelled", new() } };

                if (role != "Manager" && role != "Admin")
                    if (!validTransitions.ContainsKey(order.Status) || !validTransitions[order.Status].Contains(model.Status))
                        return Results.BadRequest(new { message = "Chuyển trạng thái không hợp lệ!" });

                order.Status = model.Status;
                await db.SaveChangesAsync();
                return Results.Ok(new { message = "Cập nhật thành công!" });
            }).RequireAuthorization(new Microsoft.AspNetCore.Authorization.AuthorizeAttribute { Roles = "Manager,Admin,Kitchen" })
            .WithSummary("Cập nhật Quy trình Đơn hàng")
            .WithDescription("Admin, Nhân viên Bếp Update quá trình Đơn như: Pending -> Preparing -> Shipping -> Completed.");

            group.MapGet("/History/{userId}", async (string userId, ApplicationDbContext db) =>
            {
                var orders = await db.Orders.Where(o => o.UserId == userId).Include(o => o.OrderDetails).ThenInclude(od => od.FoodItem).Include(o => o.OrderDetails).ThenInclude(od => od.Combo).OrderByDescending(o => o.OrderDate).ToListAsync();
                return Results.Ok(orders.Select(order => new { order.OrderId, order.OrderCode, order.OrderDate, order.Status, order.TotalAmount, order.ShippingAddress, Items = order.OrderDetails.Select(od => new { od.FoodItemId, od.ComboId, FoodName = od.FoodNameSnapshot ?? (od.FoodItem?.Name ?? (od.Combo?.Name ?? "Đã xóa")), od.Quantity, od.Price }) }));
            })
            .WithSummary("Lịch sử Đặt hàng của Khách hàng")
            .WithDescription("Trả về List Đơn hàng theo cá nhân UserId.");
        }
    }
}
