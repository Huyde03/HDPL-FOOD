using Assigment.Data;
using Assigment.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BackEndMinimalAPI.Endpoints
{
    public static class FoodItemEndpoints
    {
        public static void MapFoodItemEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/FoodItems").WithTags("FoodItems");

            group.MapGet("/", async (ApplicationDbContext db) => 
                Results.Ok(await db.FoodItems.Include(f => f.Category).ToListAsync()))
                .WithSummary("Lấy danh sách tất cả món ăn")
                .WithDescription("Trả về danh sách toàn bộ món ăn đang có trong cơ sở dữ liệu kèm theo thông tin của Danh mục tương ứng.");

            group.MapGet("/{id:int}", async (int id, ApplicationDbContext db) =>
            {
                var food = await db.FoodItems.FindAsync(id);
                return food != null ? Results.Ok(food) : Results.NotFound();
            })
            .WithSummary("Lấy thông tin chi tiết của 1 món ăn")
            .WithDescription("Dựa vào ID để truy xuất chi tiết thông tin của một món ăn cụ thể.");

            group.MapGet("/paged", async (int page, int pageSize, ApplicationDbContext db) =>
            {
                page = page < 1 ? 1 : page;
                pageSize = pageSize < 1 ? 8 : pageSize;
                var total = await db.FoodItems.CountAsync();
                var items = await db.FoodItems.Include(f => f.Category).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
                return Results.Ok(new { TotalItems = total, TotalPages = (int)Math.Ceiling(total / (double)pageSize), CurrentPage = page, Data = items });
            })
            .WithSummary("Lấy danh sách món ăn phân trang (Pagination)")
            .WithDescription("Truyền vào page và pageSize để lấy danh sách món ăn theo từng trang.");

            group.MapGet("/search", async (string? name, decimal? minPrice, decimal? maxPrice, int? categoryId, ApplicationDbContext db) =>
            {
                var query = db.FoodItems.Include(f => f.Category).AsQueryable();
                if (!string.IsNullOrEmpty(name)) query = query.Where(f => f.Name.Contains(name) || (f.Description != null && f.Description.Contains(name)));
                if (minPrice.HasValue) query = query.Where(f => f.Price >= minPrice.Value);
                if (maxPrice.HasValue) query = query.Where(f => f.Price <= maxPrice.Value);
                if (categoryId.HasValue) query = query.Where(f => f.CategoryId == categoryId.Value);
                return Results.Ok(await query.ToListAsync());
            })
            .WithSummary("Tìm kiếm và lọc món ăn nâng cao")
            .WithDescription("Hỗ trợ tìm kiếm theo tên, theo khoảng giá (min-max) và lọc theo ID danh mục.");

            group.MapPost("/", async ([FromForm] string name, [FromForm] decimal price, [FromForm] string? description, [FromForm] int categoryId, [FromForm] bool isActive, IFormFile? imageFile, ApplicationDbContext db, IWebHostEnvironment env) =>
            {
                var foodItem = new FoodItem { Name = name, Price = price, Description = description, CategoryId = categoryId, IsActive = isActive, ImageUrl = "default.jpg" };

                if (imageFile != null && imageFile.Length > 0)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                    string path = Path.Combine(env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "images");
                    if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                    using (var stream = new FileStream(Path.Combine(path, fileName), FileMode.Create)) await imageFile.CopyToAsync(stream);
                    foodItem.ImageUrl = fileName;
                }

                db.FoodItems.Add(foodItem);
                await db.SaveChangesAsync();
                return Results.Ok(new { message = "Thêm món ăn thành công!", data = foodItem });
            }).RequireAuthorization(new Microsoft.AspNetCore.Authorization.AuthorizeAttribute { Roles = "Manager,Admin" }).DisableAntiforgery()
            .WithSummary("Thêm mới một món ăn (Cần quyền Admin/Manager)")
            .WithDescription("Hỗ trợ Upload file hình ảnh và lưu trữ vào thư mục cấu hình sẵn.");
            
            group.MapDelete("/{id:int}", async (int id, ApplicationDbContext db, IWebHostEnvironment env) =>
            {
                var food = await db.FoodItems.FindAsync(id);
                if (food == null) return Results.NotFound();
                if (food.ImageUrl != "default.jpg")
                {
                    string path = Path.Combine(env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "images", food.ImageUrl);
                    if (File.Exists(path)) File.Delete(path);
                }
                db.FoodItems.Remove(food);
                await db.SaveChangesAsync();
                return Results.Ok(new { message = "Xóa thành công!" });
            }).RequireAuthorization(new Microsoft.AspNetCore.Authorization.AuthorizeAttribute { Roles = "Manager,Admin" })
            .WithSummary("Xóa món ăn (Cần quyền Admin/Manager)")
            .WithDescription("Xóa món ăn theo ID, đồng thời xóa file hình ảnh đính kèm khỏi thư mục lưu trữ nếu có.");
        }
    }
}
