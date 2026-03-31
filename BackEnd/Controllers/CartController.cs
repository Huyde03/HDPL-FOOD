using Assigment.Data;
using Assigment.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assigment.Controllers
{
    public class AddToCartDto
    {
        public string UserId { get; set; }
        public int FoodItemId { get; set; }
        public int Quantity { get; set; }
    }

    public class UpdateCartDto
    {
        public int CartItemId { get; set; } // Sửa lại tên ID cho khớp
        public int Quantity { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. LẤY GIỎ HÀNG CỦA USER
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetCart(string userId)
        {
            var cartItems = await _context.CartItems
                .Include(c => c.FoodItem)
                .Where(c => c.UserId == userId) // Lưu ý: Nếu trong model CartItem của bạn ghi là CustomerId thì sửa lại nhé
                .ToListAsync();

            var result = new
            {
                totalAmount = cartItems.Sum(c => c.Quantity * c.FoodItem.Price),
                items = cartItems.Select(c => new
                {
                    c.Id, // Thay "Id" bằng tên khóa chính trong file CartItem.cs của bạn (VD: CartItemId)
                    c.FoodItemId,
                    FoodName = c.FoodItem.Name,
                    c.FoodItem.ImageUrl,
                    c.FoodItem.Price,
                    c.Quantity,
                    SubTotal = c.Quantity * c.FoodItem.Price
                })
            };

            return Ok(result);
        }

        // 2. THÊM VÀO GIỎ HÀNG
        [HttpPost("Add")]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartDto model)
        {
            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.UserId == model.UserId && c.FoodItemId == model.FoodItemId);

            if (cartItem != null)
            {
                // Có rồi thì tăng số lượng
                cartItem.Quantity += model.Quantity;
                _context.CartItems.Update(cartItem);
            }
            else
            {
                // Chưa có thì tạo mới
                cartItem = new CartItem
                {
                    UserId = model.UserId,
                    FoodItemId = model.FoodItemId,
                    Quantity = model.Quantity
                };
                _context.CartItems.Add(cartItem);
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã thêm vào giỏ hàng!" });
        }

        // 3. CẬP NHẬT SỐ LƯỢNG
        [HttpPut("Update")]
        public async Task<IActionResult> UpdateQuantity([FromBody] UpdateCartDto model)
        {
            // Thay "Id" bằng thuộc tính khóa chính trong model CartItem của bạn
            var cartItem = await _context.CartItems.FindAsync(model.CartItemId); 
            if (cartItem == null) return NotFound(new { message = "Không tìm thấy món!" });

            if (model.Quantity <= 0)
            {
                _context.CartItems.Remove(cartItem);
            }
            else
            {
                cartItem.Quantity = model.Quantity;
                _context.CartItems.Update(cartItem);
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã cập nhật giỏ hàng!" });
        }

        // 4. XÓA MÓN KHỎI GIỎ
        [HttpDelete("Remove/{cartItemId}")]
        public async Task<IActionResult> RemoveFromCart(int cartItemId)
        {
            var cartItem = await _context.CartItems.FindAsync(cartItemId);
            if (cartItem != null)
            {
                _context.CartItems.Remove(cartItem);
                await _context.SaveChangesAsync();
            }
            return Ok(new { message = "Đã xóa món khỏi giỏ!" });
        }

        // 5. LÀM SẠCH GIỎ HÀNG
        [HttpDelete("Clear/{userId}")]
        public async Task<IActionResult> ClearCart(string userId)
        {
            var cartItems = await _context.CartItems.Where(c => c.UserId == userId).ToListAsync();
            
            if (cartItems.Any())
            {
                _context.CartItems.RemoveRange(cartItems);
                await _context.SaveChangesAsync();
            }
            return Ok(new { message = "Đã làm trống giỏ hàng!" });
        }
    }
}