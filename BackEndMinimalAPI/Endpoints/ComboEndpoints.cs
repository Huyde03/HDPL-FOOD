using Assigment.Data;
using Assigment.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace BackEndMinimalAPI.Endpoints
{
    public class ComboItemInputDto
    {
        public int FoodItemId { get; set; }
        public int Quantity { get; set; }
    }

    public static class ComboEndpoints
    {
        public static void MapComboEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/Combos").WithTags("Combos");

            group.MapGet("/", async (ApplicationDbContext db) =>
            {
                var combos = await db.Combos.Include(c => c.ComboItems).ThenInclude(ci => ci.FoodItem).Select(c => new
                {
                    c.ComboId, c.Name, c.Price, c.ImageUrl, c.Description, c.IsActive,
                    Items = c.ComboItems.Select(ci => new { ci.FoodItemId, FoodName = ci.FoodItem.Name, ci.Quantity })
                }).ToListAsync();
                return Results.Ok(combos);
            })
            .WithSummary("Lấy danh sách thông tin các Combo")
            .WithDescription("Cung cấp danh sách Combo cùng các món ăn chi tiết bên trong từng Combo.");

            group.MapGet("/{id:int}", async (int id, ApplicationDbContext db) =>
            {
                var combo = await db.Combos.Include(c => c.ComboItems).ThenInclude(ci => ci.FoodItem).FirstOrDefaultAsync(c => c.ComboId == id);
                return combo != null ? Results.Ok(combo) : Results.NotFound();
            })
            .WithSummary("Lấy thông tin chi tiết của 1 Combo")
            .WithDescription("Lấy đầy đủ thông tin Combo theo mã ID (Bao gồm danh sách các món ăn lẻ trong nó).");

            group.MapPost("/", async ([FromForm] string name, [FromForm] decimal price, [FromForm] string? description, [FromForm] bool isActive, [FromForm] string? comboItemsJson, IFormFile? imageFile, ApplicationDbContext db, IWebHostEnvironment env) =>
            {
                var combo = new Combo { Name = name, Price = price, Description = description, IsActive = isActive, ImageUrl = "default-combo.jpg" };

                if (imageFile != null && imageFile.Length > 0)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                    string path = Path.Combine(env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "images");
                    if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                    using (var stream = new FileStream(Path.Combine(path, fileName), FileMode.Create)) await imageFile.CopyToAsync(stream);
                    combo.ImageUrl = fileName;
                }

                db.Combos.Add(combo);
                await db.SaveChangesAsync();

                if (!string.IsNullOrEmpty(comboItemsJson) && comboItemsJson != "[]")
                {
                    List<ComboItemInputDto>? items = null;
                    try { items = JsonSerializer.Deserialize<List<ComboItemInputDto>>(comboItemsJson); }
                    catch { return Results.BadRequest(new { message = "Dữ liệu cấu trúc ComboItems sai định dạng JSON." }); }

                    if (items != null)
                    {
                        foreach (var item in items) db.ComboItems.Add(new ComboItem { ComboId = combo.ComboId, FoodItemId = item.FoodItemId, Quantity = item.Quantity });
                        await db.SaveChangesAsync();
                    }
                }
                return Results.Ok(new { message = "Thêm thành công!" });
            }).RequireAuthorization(new Microsoft.AspNetCore.Authorization.AuthorizeAttribute { Roles = "Manager,Admin" }).DisableAntiforgery()
            .WithSummary("Thêm mới 1 Combo trọn gói (Form-Data)")
            .WithDescription("Dành cho Quản trị viên tải hình ảnh bằng Form-Data và lưu trữ Combo phức tạp.");

            group.MapPut("/{id:int}", async (int id, [FromForm] string name, [FromForm] decimal price, [FromForm] string? description, [FromForm] bool isActive, [FromForm] string? comboItemsJson, IFormFile? imageFile, ApplicationDbContext db, IWebHostEnvironment env) =>
            {
                var combo = await db.Combos.Include(c => c.ComboItems).FirstOrDefaultAsync(c => c.ComboId == id);
                if (combo == null) return Results.NotFound();

                combo.Name = name; combo.Price = price; combo.Description = description; combo.IsActive = isActive;

                if (imageFile != null && imageFile.Length > 0)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                    string path = Path.Combine(env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "images");
                    if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                    using (var stream = new FileStream(Path.Combine(path, fileName), FileMode.Create)) await imageFile.CopyToAsync(stream);
                    if (combo.ImageUrl != "default-combo.jpg")
                    {
                        string oldPath = Path.Combine(path, combo.ImageUrl);
                        if (File.Exists(oldPath)) File.Delete(oldPath);
                    }
                    combo.ImageUrl = fileName;
                }

                if (comboItemsJson != null)
                {
                    db.ComboItems.RemoveRange(combo.ComboItems);
                    if (comboItemsJson != "[]" && comboItemsJson != "")
                    {
                        List<ComboItemInputDto>? items = null;
                        try { items = JsonSerializer.Deserialize<List<ComboItemInputDto>>(comboItemsJson); }
                        catch { return Results.BadRequest(new { message = "Dữ liệu cấu trúc ComboItems sai định dạng JSON." }); }

                        if (items != null) foreach (var item in items) db.ComboItems.Add(new ComboItem { ComboId = combo.ComboId, FoodItemId = item.FoodItemId, Quantity = item.Quantity });
                    }
                }

                await db.SaveChangesAsync();
                return Results.Ok(new { message = "Cập nhật thành công!" });
            }).RequireAuthorization(new Microsoft.AspNetCore.Authorization.AuthorizeAttribute { Roles = "Manager,Admin" }).DisableAntiforgery()
            .WithSummary("Cập nhật thông tin Combo (Form-Data)")
            .WithDescription("Ghi đè hình ảnh, chỉnh sửa chi tiết các món ăn có trong Combo.");

            group.MapDelete("/{id:int}", async (int id, ApplicationDbContext db, IWebHostEnvironment env) =>
            {
                var combo = await db.Combos.FindAsync(id);
                if (combo == null) return Results.NotFound();
                if (combo.ImageUrl != "default-combo.jpg")
                {
                    string path = Path.Combine(env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "images", combo.ImageUrl);
                    if (File.Exists(path)) File.Delete(path);
                }
                db.Combos.Remove(combo);
                await db.SaveChangesAsync();
                return Results.Ok(new { message = "Xóa thành công!" });
            }).RequireAuthorization(new Microsoft.AspNetCore.Authorization.AuthorizeAttribute { Roles = "Manager,Admin" })
            .WithSummary("Xóa Combo hệ thống")
            .WithDescription("Xóa toàn bộ ảnh đi kèm lưu bằng ID cung cấp.");
        }
    }
}
