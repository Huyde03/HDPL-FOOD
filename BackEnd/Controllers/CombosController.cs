using Assigment.Data;
using Assigment.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Json;

namespace Assigment.Controllers
{
    // Lớp hứng dữ liệu từ Vue.js
    public class ComboItemInputDto
    {
        public int FoodItemId { get; set; }
        public int Quantity { get; set; }
    }

    public class ComboDto
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public IFormFile? ImageFile { get; set; }
        public string? ComboItemsJson { get; set; } // Nhận chuỗi JSON chứa các món
    }

    [Route("api/[controller]")]
    [ApiController]
    public class CombosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public CombosController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: /api/Combos
        [HttpGet]
        public async Task<IActionResult> GetCombos()
        {
            var combos = await _context.Combos
                .Include(c => c.ComboItems)
                .ThenInclude(ci => ci.FoodItem)
                .Select(c => new 
                {
                    c.ComboId, c.Name, c.Price, c.ImageUrl, c.Description, c.IsActive,
                    Items = c.ComboItems.Select(ci => new {
                        ci.FoodItemId,
                        FoodName = ci.FoodItem.Name,
                        ci.Quantity
                    })
                }).ToListAsync();

            return Ok(combos);
        }

        // GET: /api/Combos/5
        // Trong CombosController.cs của Huy
        [HttpGet("{id}")]
        public async Task<ActionResult<Combo>> GetCombo(int id)
        {
            var combo = await _context.Combos
                .Include(c => c.ComboItems)           // Lấy danh sách ID các món trong combo
                    .ThenInclude(ci => ci.FoodItem)    // QUAN TRỌNG: Lấy thông tin Tên, Giá từ bảng FoodItems
                .FirstOrDefaultAsync(c => c.ComboId == id);

            if (combo == null) return NotFound();

            return Ok(combo);
        }
        // POST: /api/Combos
        [HttpPost]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<IActionResult> CreateCombo([FromForm] ComboDto model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var combo = new Combo
            {
                Name = model.Name, Price = model.Price, Description = model.Description,
                IsActive = model.IsActive, ImageUrl = "default-combo.jpg"
            };

            // Lưu file ảnh
            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.ImageFile.FileName);
                string uploadPath = Path.Combine(_env.WebRootPath, "images");
                if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);
                using (var stream = new FileStream(Path.Combine(uploadPath, fileName), FileMode.Create)) 
                { await model.ImageFile.CopyToAsync(stream); }
                combo.ImageUrl = fileName; 
            }

            _context.Combos.Add(combo);
            LogAction("Thêm Combo", $"Đã thêm combo mới: '{combo.Name}'");
            await _context.SaveChangesAsync(); 

            // Cập nhật món ăn nếu có gửi kèm JSON
            if (!string.IsNullOrEmpty(model.ComboItemsJson))
            {
                var items = JsonSerializer.Deserialize<List<ComboItemInputDto>>(model.ComboItemsJson);
                if (items != null)
                {
                    foreach (var item in items)
                    {
                        _context.ComboItems.Add(new ComboItem {
                            ComboId = combo.ComboId, FoodItemId = item.FoodItemId, Quantity = item.Quantity
                        });
                    }
                    await _context.SaveChangesAsync();
                }
            }

            return Ok(new { message = "Thêm Combo thành công!" });
        }

        // PUT: /api/Combos/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<IActionResult> UpdateCombo(int id, [FromForm] ComboDto model)
        {
            var combo = await _context.Combos.Include(c => c.ComboItems).FirstOrDefaultAsync(c => c.ComboId == id);
            if (combo == null) return NotFound(new { message = "Không tìm thấy Combo!" });

            // LOGIC KIỂM TRA ĐỔI GIÁ (AUDIT LOGGING)
            if (combo.Price != model.Price)
            {
                LogAction("Cập nhật Giá Combo", $"Đổi giá combo '{combo.Name}' ({id}) từ {combo.Price:N0}đ thành {model.Price:N0}đ");
            }
            LogAction("Cập nhật Combo", $"Đã cập nhật thông tin combo: '{model.Name}' ({id})");

            combo.Name = model.Name; combo.Price = model.Price;
            combo.Description = model.Description; combo.IsActive = model.IsActive;

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.ImageFile.FileName);
                using (var stream = new FileStream(Path.Combine(_env.WebRootPath, "images", fileName), FileMode.Create))
                { await model.ImageFile.CopyToAsync(stream); }

                if (!string.IsNullOrEmpty(combo.ImageUrl) && combo.ImageUrl != "default-combo.jpg")
                {
                    string oldPath = Path.Combine(_env.WebRootPath, "images", combo.ImageUrl);
                    if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
                }
                combo.ImageUrl = fileName;
            }

            // Xóa món cũ, nạp món mới
            if (model.ComboItemsJson != null)
            {
                _context.ComboItems.RemoveRange(combo.ComboItems);
                if (model.ComboItemsJson != "[]" && model.ComboItemsJson != "")
                {
                    var items = JsonSerializer.Deserialize<List<ComboItemInputDto>>(model.ComboItemsJson);
                    if (items != null)
                    {
                        foreach (var item in items)
                        {
                            _context.ComboItems.Add(new ComboItem { ComboId = combo.ComboId, FoodItemId = item.FoodItemId, Quantity = item.Quantity });
                        }
                    }
                }
            }

            _context.Combos.Update(combo);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Cập nhật Combo thành công!" });
        }

        // DELETE: /api/Combos/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<IActionResult> DeleteCombo(int id)
        {
            var combo = await _context.Combos.FindAsync(id);
            if (combo == null) return NotFound();

            if (!string.IsNullOrEmpty(combo.ImageUrl) && combo.ImageUrl != "default-combo.jpg")
            {
                string filePath = Path.Combine(_env.WebRootPath, "images", combo.ImageUrl);
                if (System.IO.File.Exists(filePath)) System.IO.File.Delete(filePath);
            }

            var comboName = combo.Name;
            _context.Combos.Remove(combo);
            LogAction("Xóa Combo", $"Đã xóa combo: '{comboName}' ({id})");
            await _context.SaveChangesAsync();
            return Ok(new { message = "Xóa Combo thành công!" });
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