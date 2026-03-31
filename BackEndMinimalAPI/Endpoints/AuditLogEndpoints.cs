using Assigment.Data;
using Microsoft.EntityFrameworkCore;

namespace BackEndMinimalAPI.Endpoints
{
    public static class AuditLogEndpoints
    {
        public static void MapAuditLogEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/AuditLogs").WithTags("AuditLogs")
                .RequireAuthorization(new Microsoft.AspNetCore.Authorization.AuthorizeAttribute { Roles = "Manager,Admin" });

            group.MapGet("/", async (ApplicationDbContext db) => Results.Ok(await db.AuditLogs.OrderByDescending(l => l.Timestamp).ToListAsync()))
                .WithSummary("Lấy danh sách Nhật ký Thu ngân")
                .WithDescription("Xem lại toàn bộ Audit Logs về các thao tác xóa, sửa quan trọng.");
        }
    }
}
