using Assigment.Data;
using Assigment.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims; // Them vao de lay role/name cho Identity

namespace Assigment.Controllers
{
    // Lớp DTO (Data Transfer Object) dùng để hứng dữ liệu từ Vue.js gửi lên
    // Bao gồm cả IFormFile để nhận file ảnh
    public class FoodItemDto
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }
        public int CategoryId { get; set; }
        public bool IsActive { get; set; }
        public IFormFile? ImageFile { get; set; } // File ảnh gửi từ Vue
    }

    [Route("api/[controller]")]
    [ApiController]
    public class FoodItemsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env; // Dùng để lấy đường dẫn lưu ảnh

        public FoodItemsController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ==========================================
        // 1. GET: Lấy danh sách món ăn (Ai cũng xem được)
        // Gọi: GET /api/FoodItems
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> GetFoodItems()
        {
            // Bao gồm cả thông tin Category (thể loại) đi kèm
            var foods = await _context.FoodItems
            .Include(f => f.Category) 
            .ToListAsync();
            return Ok(foods);
        }

        // ==========================================
        // 2. GET: Lấy chi tiết 1 món ăn
        // Gọi: GET /api/FoodItems/5
        // ==========================================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetFoodItem(int id)
        {
            var foodItem = await _context.FoodItems.FindAsync(id);
            if (foodItem == null) return NotFound(new { message = "Không tìm thấy món ăn!" });

            return Ok(foodItem);
        }

        [HttpGet("paged")]
        public async Task<ActionResult> GetPagedFoodItems(int page = 1, int pageSize = 8)
        {
            // 1. Đếm tổng số sản phẩm trong Database
            var totalItems = await _context.FoodItems.CountAsync();
            
            // 2. Tính tổng số trang
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // 3. Lấy dữ liệu của trang hiện tại (Dùng Skip và Take)
            var items = await _context.FoodItems
                .Include(f => f.Category)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // 4. Trả về cả dữ liệu lẫn thông tin phân trang
            return Ok(new 
            { 
                TotalItems = totalItems, 
                TotalPages = totalPages, 
                CurrentPage = page, 
                Data = items 
            });
        }

        // ==========================================
        // 2.5. GET: Tìm kiếm món ăn (Cơ bản & Nâng cao)
        // Gọi: GET /api/FoodItems/search?name=ga&minPrice=10000&maxPrice=50000&categoryId=1
        // ==========================================
        [HttpGet("search")]
        public async Task<IActionResult> SearchFoodItems(
            [FromQuery] string? name, 
            [FromQuery] decimal? minPrice, 
            [FromQuery] decimal? maxPrice, 
            [FromQuery] int? categoryId)
        {
            var query = _context.FoodItems.Include(f => f.Category).AsQueryable();

            if (!string.IsNullOrEmpty(name))
            {
                query = query.Where(f => f.Name.Contains(name) || (f.Description != null && f.Description.Contains(name)));
            }

            if (minPrice.HasValue)
            {
                query = query.Where(f => f.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(f => f.Price <= maxPrice.Value);
            }

            if (categoryId.HasValue)
            {
                query = query.Where(f => f.CategoryId == categoryId.Value);
            }

            var results = await query.ToListAsync();
            return Ok(results);
        }

        // ==========================================
        // 3. POST: Thêm món ăn mới (Dành cho Admin)
        // Gọi: POST /api/FoodItems
        // ==========================================
        [HttpPost]
        [Authorize(Roles = "Manager,Admin")] // Đã thêm kiểm tra quyền Manager
        public async Task<IActionResult> CreateFood([FromForm] FoodItemDto model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var foodItem = new FoodItem
            {
                Name = model.Name,
                Price = model.Price,
                Description = model.Description,
                CategoryId = model.CategoryId,
                IsActive = model.IsActive,
                ImageUrl = "default.jpg" // Ảnh mặc định nếu không upload
            };

            // Xử lý lưu file ảnh
            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                // Tạo tên file ngẫu nhiên để không bị trùng
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.ImageFile.FileName);
                string uploadPath = Path.Combine(_env.WebRootPath, "images"); // Đường dẫn wwwroot/images
                
                // Đảm bảo thư mục tồn tại
                if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);

                string filePath = Path.Combine(uploadPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ImageFile.CopyToAsync(stream);
                }

                foodItem.ImageUrl = fileName; // Lưu tên ảnh vào Database
            }

            _context.FoodItems.Add(foodItem);
            LogAction("Thêm Món Ăn", $"Đã thêm món ăn mới: '{foodItem.Name}'");
            await _context.SaveChangesAsync();

            return Ok(new { message = "Thêm món ăn thành công!", data = foodItem });
        }

        // ==========================================
        // 4. PUT: Cập nhật món ăn
        // Gọi: PUT /api/FoodItems/5
        // ==========================================
        [HttpPut("{id}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<IActionResult> UpdateFood(int id, [FromForm] FoodItemDto model)
        {
            var foodItem = await _context.FoodItems.FindAsync(id);
            if (foodItem == null) return NotFound(new { message = "Không tìm thấy món ăn!" });

            // LOGIC KIỂM TRA ĐỔI GIÁ (AUDIT LOGGING)
            if (foodItem.Price != model.Price)
            {
                LogAction("Cập nhật Giá Món", $"Đổi giá món '{foodItem.Name}' ({id}) từ {foodItem.Price:N0}đ thành {model.Price:N0}đ");
            }
            LogAction("Cập nhật Món Ăn", $"Đã cập nhật thông tin món ăn: '{model.Name}' ({id})");

            // Cập nhật thông tin cơ bản
            foodItem.Name = model.Name;
            foodItem.Price = model.Price;
            foodItem.Description = model.Description;
            foodItem.CategoryId = model.CategoryId;
            foodItem.IsActive = model.IsActive;

            // Nếu có upload ảnh mới thì xử lý lưu ảnh mới
            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.ImageFile.FileName);
                string filePath = Path.Combine(_env.WebRootPath, "images", fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ImageFile.CopyToAsync(stream);
                }

                // Tùy chọn: Bạn có thể viết code xóa ảnh cũ ở đây để tiết kiệm dung lượng

                foodItem.ImageUrl = fileName; // Cập nhật tên ảnh mới
            }

            _context.FoodItems.Update(foodItem);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Cập nhật thành công!", data = foodItem });
        }

        // ==========================================
        // 5. DELETE: Xóa món ăn
        // Gọi: DELETE /api/FoodItems/5
        // ==========================================
        [HttpDelete("{id}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<IActionResult> DeleteFood(int id)
        {
            var foodItem = await _context.FoodItems.FindAsync(id);
            if (foodItem == null) return NotFound(new { message = "Không tìm thấy món ăn!" });

            // Tùy chọn: Xóa luôn file ảnh trong thư mục wwwroot/images
            if (!string.IsNullOrEmpty(foodItem.ImageUrl) && foodItem.ImageUrl != "default.jpg")
            {
                string filePath = Path.Combine(_env.WebRootPath, "images", foodItem.ImageUrl);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }

            var foodName = foodItem.Name;
            _context.FoodItems.Remove(foodItem);
            LogAction("Xóa Món Ăn", $"Đã xóa món ăn: '{foodName}' ({id})");
            await _context.SaveChangesAsync();

            return Ok(new { message = "Xóa món ăn thành công!" });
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