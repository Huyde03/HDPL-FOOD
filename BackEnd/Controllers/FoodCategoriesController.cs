using Assigment.Data;
using Assigment.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Assigment.Controllers // Đưa ra thư mục Controllers gốc (chuẩn API)
{
    [Route("api/[controller]")] // Đường dẫn chuẩn API: /api/FoodCategories
    [ApiController]
    public class FoodCategoriesController : ControllerBase // Sử dụng ControllerBase thay vì Controller
    {
        private readonly ApplicationDbContext _context;

        public FoodCategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. GET: Lấy danh sách danh mục
        // Gọi: GET /api/FoodCategories
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var categories = await _context.FoodCategories.ToListAsync();
            return Ok(categories); // Trả về mảng JSON
        }

        // ==========================================
        // 2. GET: Lấy chi tiết 1 danh mục
        // Gọi: GET /api/FoodCategories/5
        // ==========================================
        [HttpGet("{id}")]
        public async Task<IActionResult> Details(int id)
        {
            var foodCategory = await _context.FoodCategories.FindAsync(id);
            if (foodCategory == null) 
                return NotFound(new { message = "Không tìm thấy danh mục!" });

            return Ok(foodCategory); // Trả về Object JSON
        }

        // ==========================================
        // 3. POST: Thêm mới danh mục
        // Gọi: POST /api/FoodCategories
        // ==========================================
        [HttpPost]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<IActionResult> Create([FromBody] FoodCategory foodCategory)
        {
            if (!ModelState.IsValid) 
                return BadRequest(ModelState);

            _context.FoodCategories.Add(foodCategory);
            LogAction("Thêm Loại Món", $"Đã thêm danh mục mới: '{foodCategory.Name}'");
            await _context.SaveChangesAsync();

            // Trả về JSON thông báo thành công kèm dữ liệu vừa tạo
            return Ok(new { message = "Tạo mới danh mục thành công!", data = foodCategory });
        }

        // ==========================================
        // 4. PUT: Cập nhật danh mục
        // Gọi: PUT /api/FoodCategories/5
        // ==========================================
        [HttpPut("{id}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<IActionResult> Edit(int id, [FromBody] FoodCategory foodCategory)
        {
            if (id != foodCategory.CategoryId) 
                return BadRequest(new { message = "ID không khớp!" });

            if (!ModelState.IsValid) 
                return BadRequest(ModelState);

            try
            {
                _context.Update(foodCategory);
                LogAction("Cập nhật Loại Món", $"Đã cập nhật danh mục: '{foodCategory.Name}' (ID: {id})");
                await _context.SaveChangesAsync();
                
                return Ok(new { message = "Cập nhật danh mục thành công!", data = foodCategory });
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FoodCategoryExists(id))
                    return NotFound(new { message = "Không tìm thấy danh mục để cập nhật!" });
                else
                    throw;
            }
        }

        // ==========================================
        // 5. DELETE: Xóa danh mục
        // Gọi: DELETE /api/FoodCategories/5
        // ==========================================
        [HttpDelete("{id}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var foodCategory = await _context.FoodCategories.FindAsync(id);
            if (foodCategory == null) 
                return NotFound(new { message = "Không tìm thấy danh mục để xóa!" });

            var categoryName = foodCategory.Name;
            _context.FoodCategories.Remove(foodCategory);
            LogAction("Xóa Loại Món", $"Đã xóa danh mục: '{categoryName}' (ID: {id})");
            await _context.SaveChangesAsync();

            return Ok(new { message = "Xóa danh mục thành công!" });
        }

        // ==========================================
        // HÀM KIỂM TRA TỒN TẠI (Giữ nguyên)
        // ==========================================
        private bool FoodCategoryExists(int id)
        {
            return _context.FoodCategories.Any(e => e.CategoryId == id);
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
        }
    }
}