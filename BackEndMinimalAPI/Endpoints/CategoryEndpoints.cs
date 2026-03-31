using Assigment.Data;
using Assigment.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BackEndMinimalAPI.Endpoints
{
    public static class CategoryEndpoints
    {
        public static void MapCategoryEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/FoodCategories").WithTags("FoodCategories");

            group.MapGet("/", async (ApplicationDbContext db) => Results.Ok(await db.FoodCategories.ToListAsync()))
                .WithSummary("Lấy danh sách Danh mục Hệ thống")
                .WithDescription("Trả về danh sách tất cả các Danh mục đồ ăn đang kinh doanh.");

            group.MapGet("/{id:int}", async (int id, ApplicationDbContext db) =>
            {
                var cat = await db.FoodCategories.FindAsync(id);
                return cat != null ? Results.Ok(cat) : Results.NotFound();
            })
            .WithSummary("Lấy thông tin một Danh mục")
            .WithDescription("Truy vấn thông tin chi tiết của một Danh mục theo ID.");

            group.MapPost("/", async (FoodCategory category, ApplicationDbContext db) =>
            {
                db.FoodCategories.Add(category);
                await db.SaveChangesAsync();
                return Results.Ok(category);
            }).RequireAuthorization(new Microsoft.AspNetCore.Authorization.AuthorizeAttribute { Roles = "Manager,Admin" })
            .WithSummary("Thêm mới Danh mục (Cần Quyền Quản trị)")
            .WithDescription("Admin hoặc Manager có thể thêm một Danh mục món ăn mới.");

            group.MapPut("/{id:int}", async (int id, FoodCategory category, ApplicationDbContext db) =>
            {
                if (id != category.CategoryId) return Results.BadRequest();
                
                var existing = await db.FoodCategories.FindAsync(id);
                if (existing == null) return Results.NotFound();

                existing.Name = category.Name;
                existing.Description = category.Description;
                
                await db.SaveChangesAsync();
                return Results.NoContent();
            }).RequireAuthorization(new Microsoft.AspNetCore.Authorization.AuthorizeAttribute { Roles = "Manager,Admin" })
            .WithSummary("Cập nhật Danh mục (Cần Quyền Quản trị)")
            .WithDescription("Cập nhật thông tin Danh mục dựa trên ID.");

            group.MapDelete("/{id:int}", async (int id, ApplicationDbContext db) =>
            {
                var cat = await db.FoodCategories.FindAsync(id);
                if (cat == null) return Results.NotFound();
                db.FoodCategories.Remove(cat);
                await db.SaveChangesAsync();
                return Results.NoContent();
            }).RequireAuthorization(new Microsoft.AspNetCore.Authorization.AuthorizeAttribute { Roles = "Manager,Admin" })
            .WithSummary("Xóa Danh mục (Cần Quyền Quản trị)")
            .WithDescription("Quản trị viên tiến hành xóa Danh mục theo ID.");
        }
    }
}
