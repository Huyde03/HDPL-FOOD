using Assigment.Data;
using Assigment.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BackEndMinimalAPI.Endpoints
{
    public class AddToCartDto
    {
        public string UserId { get; set; }
        public int FoodItemId { get; set; }
        public int Quantity { get; set; }
    }

    public class UpdateCartDto
    {
        public int CartItemId { get; set; }
        public int Quantity { get; set; }
    }

    public static class CartEndpoints
    {
        public static void MapCartEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/Cart").WithTags("Cart");

            group.MapGet("/{userId}", async (string userId, ApplicationDbContext db) =>
            {
                var cartItems = await db.CartItems.Include(c => c.FoodItem).Where(c => c.UserId == userId).ToListAsync();
                return Results.Ok(new
                {
                    totalAmount = cartItems.Sum(c => c.Quantity * c.FoodItem.Price),
                    items = cartItems.Select(c => new { c.Id, c.FoodItemId, FoodName = c.FoodItem.Name, c.FoodItem.ImageUrl, c.FoodItem.Price, c.Quantity, SubTotal = c.Quantity * c.FoodItem.Price })
                });
            })
            .WithSummary("Lấy danh sách Giỏ hàng theo UserId")
            .WithDescription("Trả về các món ăn đang có trong giỏ hàng cùng số lượng, thành tiền.");

            group.MapPost("/Add", async (AddToCartDto model, ApplicationDbContext db) =>
            {
                var cartItem = await db.CartItems.FirstOrDefaultAsync(c => c.UserId == model.UserId && c.FoodItemId == model.FoodItemId);
                if (cartItem != null) cartItem.Quantity += model.Quantity;
                else db.CartItems.Add(new CartItem { UserId = model.UserId, FoodItemId = model.FoodItemId, Quantity = model.Quantity });

                await db.SaveChangesAsync();
                return Results.Ok(new { message = "Đã thêm vào giỏ hàng!" });
            })
            .WithSummary("Thêm món vào Giỏ hàng")
            .WithDescription("Nếu món đã tồn tại trong giỏ thì tăng số lượng.");

            group.MapPut("/Update", async (UpdateCartDto model, ApplicationDbContext db) =>
            {
                var cartItem = await db.CartItems.FindAsync(model.CartItemId);
                if (cartItem == null) return Results.NotFound(new { message = "Không tìm thấy món!" });
                if (model.Quantity <= 0) db.CartItems.Remove(cartItem);
                else cartItem.Quantity = model.Quantity;

                await db.SaveChangesAsync();
                return Results.Ok(new { message = "Đã cập nhật giỏ hàng!" });
            })
            .WithSummary("Cập nhật số lượng món trong Giỏ")
            .WithDescription("Giảm số lượng hoặc xóa nếu <= 0.");

            group.MapDelete("/Remove/{cartItemId:int}", async (int cartItemId, ApplicationDbContext db) =>
            {
                var cartItem = await db.CartItems.FindAsync(cartItemId);
                if (cartItem != null) { db.CartItems.Remove(cartItem); await db.SaveChangesAsync(); }
                return Results.Ok(new { message = "Đã xóa món khỏi giỏ!" });
            })
            .WithSummary("Xóa hẳn 1 Món khỏi Giỏ Hàng")
            .WithDescription("Dựa vào ID CartItem để xóa.");

            group.MapDelete("/Clear/{userId}", async (string userId, ApplicationDbContext db) =>
            {
                var cartItems = await db.CartItems.Where(c => c.UserId == userId).ToListAsync();
                if (cartItems.Any()) { db.CartItems.RemoveRange(cartItems); await db.SaveChangesAsync(); }
                return Results.Ok(new { message = "Đã làm trống giỏ hàng!" });
            })
            .WithSummary("Làm rỗng toàn bộ Giỏ hàng")
            .WithDescription("Xóa sạch toàn bộ CartItems của một User.");
        }
    }
}
