using Assigment.Data;
using Assigment.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Assigment.Controllers
{
    // DTO: Dữ liệu mà Vue gửi lên khi khách bấm "Áp dụng"
    public class ValidateVoucherDto
    {
        // Mã voucher khách nhập vào ô input
        public string Code { get; set; } = "";

        // Tổng tiền giỏ hàng hiện tại (chưa bao gồm giảm giá)
        public decimal CartTotal { get; set; }

        // Mới thêm: UserId của phiên đăng nhập hiện tại
        public string? UserId { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController]
    public class VoucherController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        // Inject DbContext qua constructor để truy cập database
        public VoucherController(ApplicationDbContext context)
        {
            _context = context;
        }

        // --- BỔ SUNG: CÁC API CRUD CHO QUẢN TRỊ VIÊN ---

        [HttpGet]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<IActionResult> GetAll()
        {
            var vouchers = await _context.Vouchers.OrderByDescending(v => v.VoucherId).ToListAsync();
            return Ok(vouchers);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<IActionResult> GetById(int id)
        {
            var voucher = await _context.Vouchers.FindAsync(id);
            if (voucher == null) return NotFound(new { message = "Mã giảm giá không tồn tại." });
            return Ok(voucher);
        }

        [HttpPost]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<IActionResult> Create([FromBody] Voucher voucher)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var code = voucher.Code.Trim().ToUpper();
            var exists = await _context.Vouchers.AnyAsync(v => v.Code.ToUpper() == code);
            if (exists) return BadRequest(new { message = "Mã giảm giá này đã tồn tại!" });

            voucher.Code = code;
            _context.Vouchers.Add(voucher);
            LogAction("Thêm Mã Giảm Giá", $"Đã thêm voucher mới: '{voucher.Code}'");
            await _context.SaveChangesAsync();
            
            return Ok(voucher);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] Voucher voucher)
        {
            if (id != voucher.VoucherId) return BadRequest(new { message = "ID không trùng khớp." });

            var existing = await _context.Vouchers.FindAsync(id);
            if (existing == null) return NotFound(new { message = "Mã giảm giá không tồn tại." });

            var newCode = voucher.Code.Trim().ToUpper();
            if (existing.Code.ToUpper() != newCode)
            {
                var exists = await _context.Vouchers.AnyAsync(v => v.Code.ToUpper() == newCode);
                if (exists) return BadRequest(new { message = "Mã giảm giá này đã tồn tại!" });
            }

            existing.Code = newCode;
            existing.UserId = voucher.UserId;
            existing.DiscountType = voucher.DiscountType;
            existing.DiscountValue = voucher.DiscountValue;
            existing.MinOrderAmount = voucher.MinOrderAmount;
            existing.ExpiryDate = voucher.ExpiryDate;
            existing.IsActive = voucher.IsActive;
            existing.MaxUses = voucher.MaxUses;
            
            await _context.SaveChangesAsync();
            LogAction("Cập nhật Mã Giảm Giá", $"Đã cập nhật voucher: '{voucher.Code}' (ID: {id})");
            return Ok(new { message = "Cập nhật thành công!" });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var voucher = await _context.Vouchers.FindAsync(id);
            if (voucher == null) return NotFound(new { message = "Mã giảm giá không tồn tại." });

            var voucherCode = voucher.Code;
            _context.Vouchers.Remove(voucher);
            LogAction("Xóa Mã Giảm Giá", $"Đã xóa voucher: '{voucherCode}' (ID: {id})");
            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã xóa mã giảm giá thành công!" });
        }

        // --- END CRUD ---

        // POST: api/Voucher/Validate
        // Endpoint chính: Nhận mã voucher + tổng tiền, trả về kết quả JSON không reload trang
        [HttpPost("Validate")]
        public async Task<IActionResult> Validate([FromBody] ValidateVoucherDto dto)
        {
            // Bước 1: Chuẩn hóa mã — xóa khoảng trắng 2 đầu và viết hoa để so sánh không phân biệt hoa thường
            // Ví dụ: "  giam50k  " → "GIAM50K"
            var normalizedCode = dto.Code.Trim().ToUpper();

            // Bước 2: Tìm voucher trong database (không phân biệt hoa/thường)
            var voucher = await _context.Vouchers
                .FirstOrDefaultAsync(v => v.Code.ToUpper() == normalizedCode);

            // Trường hợp 1: Mã không tồn tại trong hệ thống
            if (voucher == null)
                return Ok(new { isValid = false, discountAmount = 0, message = "Mã giảm giá không tồn tại." });

            // Trường hợp 2: Mã đã bị Admin vô hiệu hóa (IsActive = false)
            if (!voucher.IsActive)
                return Ok(new { isValid = false, discountAmount = 0, message = "Mã giảm giá đã bị vô hiệu hóa." });

            // Trường hợp 3: Mã đã quá ngày hết hạn
            if (DateTime.Now > voucher.ExpiryDate)
                return Ok(new { isValid = false, discountAmount = 0, message = "Mã giảm giá đã hết hạn." });

            // Trường hợp 4: Đã dùng hết số lượt cho phép
            if (voucher.UsedCount >= voucher.MaxUses)
                return Ok(new { isValid = false, discountAmount = 0, message = "Mã giảm giá đã được sử dụng hết số lượt." });

            // Trường hợp bổ sung: Voucher chỉ dành riêng cho một user nhất định
            if (!string.IsNullOrEmpty(voucher.UserId) && voucher.UserId != dto.UserId)
                return Ok(new { isValid = false, discountAmount = 0, message = "Mã giảm giá này không dành cho tài khoản của bạn." });

            // Trường hợp 5: Tổng đơn chưa đủ giá trị tối thiểu
            // Ví dụ: Đơn 150k nhưng voucher yêu cầu tối thiểu 200k
            if (dto.CartTotal < voucher.MinOrderAmount)
                return Ok(new
                {
                    isValid = false,
                    discountAmount = 0,
                    // Thông báo lỗi chi tiết, có kèm số tiền tối thiểu cụ thể
                    message = $"Đơn hàng của bạn chưa đủ {voucher.MinOrderAmount:N0}₫ để áp dụng mã này."
                });

            // Bước 3: Tính số tiền được giảm dựa trên DiscountType
            decimal discountAmount;

            if (voucher.DiscountType == "Percent")
            {
                // Giảm theo %: ví dụ 10% của 300,000đ = 30,000đ
                discountAmount = Math.Round(dto.CartTotal * voucher.DiscountValue / 100);
            }
            else
            {
                // Giảm cố định: ví dụ voucher giảm thẳng 50,000đ
                discountAmount = voucher.DiscountValue;
            }

            // Bước 4: Đảm bảo tiền giảm không vượt quá tổng đơn (không để tổng âm)
            discountAmount = Math.Min(discountAmount, dto.CartTotal);

            // Bước 5: Trả về kết quả thành công — Vue sẽ cập nhật UI ngay lập tức
            return Ok(new
            {
                isValid = true,
                discountAmount,
                message = $"Áp dụng thành công! Bạn được giảm {discountAmount:N0}₫"
            });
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
            _context.SaveChanges();
        }
    }
}
