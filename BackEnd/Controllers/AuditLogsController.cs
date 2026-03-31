using Assigment.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assigment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    [Authorize(Roles = "Manager,Admin")]
    public class AuditLogsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AuditLogsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /api/AuditLogs
        [HttpGet]
        public async Task<IActionResult> GetAuditLogs()
        {
            // Trả về danh sách log sếp theo thời gian mới nhất lên đầu (chỉ Manager được xem)
            var logs = await _context.AuditLogs
                .OrderByDescending(l => l.Timestamp)
                .ToListAsync();

            return Ok(logs);
        }
    }
}
