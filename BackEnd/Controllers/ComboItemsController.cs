using Assigment.Data;
using Assigment.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assigment.Controllers
{
    // DTO để lấy data từ Vue
    public class SingleComboItemDto
    {
        public int ComboId { get; set; }
        public int FoodItemId { get; set; }
        public int Quantity { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController]
    public class ComboItemsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ComboItemsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. GET: Lấy danh sách món ăn thuộc 1 Combo cụ thể
        // Gọi: GET /api/ComboItems/GetByCombo/5
        // ==========================================
        [HttpGet("GetByCombo/{comboId}")]
        public async Task<IActionResult> GetItemsByComboId(int comboId)
        {
            var items = await _context.ComboItems
                .Include(ci => ci.FoodItem)
                .Where(ci => ci.ComboId == comboId)
                .Select(ci => new {
                    ci.ComboId,
                    ci.FoodItemId,
                    FoodName = ci.FoodItem.Name,
                    ci.Quantity,
                    ci.FoodItem.Price // Lấy thêm giá của món để frontend hiển thị
                })
                .ToListAsync();

            return Ok(items);
        }

        // ==========================================
        // 2. POST: Thêm 1 món ăn độc lập vào Combo
        // Gọi: POST /api/ComboItems
        // Body: { "comboId": 1, "foodItemId": 3, "quantity": 2 }
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> AddItemToCombo([FromBody] SingleComboItemDto model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Kiểm tra món này đã có trong Combo chưa? Nếu có thì cộng dồn số lượng.
            var existingItem = await _context.ComboItems
                .FirstOrDefaultAsync(ci => ci.ComboId == model.ComboId && ci.FoodItemId == model.FoodItemId);

            if (existingItem != null)
            {
                existingItem.Quantity += model.Quantity;
                _context.ComboItems.Update(existingItem);
            }
            else
            {
                var newItem = new ComboItem
                {
                    ComboId = model.ComboId,
                    FoodItemId = model.FoodItemId,
                    Quantity = model.Quantity
                };
                _context.ComboItems.Add(newItem);
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Thêm món vào Combo thành công!" });
        }

        // ==========================================
        // 3. DELETE: Xóa 1 món ăn khỏi Combo
        // Gọi: DELETE /api/ComboItems/1/3 (ComboId = 1, FoodItemId = 3)
        // ==========================================
        [HttpDelete("{comboId}/{foodItemId}")]
        public async Task<IActionResult> RemoveItemFromCombo(int comboId, int foodItemId)
        {
            var item = await _context.ComboItems
                .FirstOrDefaultAsync(ci => ci.ComboId == comboId && ci.FoodItemId == foodItemId);

            if (item == null) return NotFound(new { message = "Món ăn không tồn tại trong Combo này!" });

            _context.ComboItems.Remove(item);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Đã xóa món khỏi Combo!" });
        }
    }
}