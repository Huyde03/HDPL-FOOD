using System.ComponentModel.DataAnnotations;

namespace Assigment.Models
{
    public class AuditLog
    {
        [Key]
        public int LogId { get; set; }

        public string? UserId { get; set; }
        public string? UserName { get; set; }

        [Required]
        public string Action { get; set; } // Ví dụ: "Cập nhật trạng thái đơn hàng", "Thay đổi giá món ăn"

        [Required]
        public string Details { get; set; } // Ví dụ: "Đơn hàng #123 chuyển thành Cancelled", "Trà sữa: 30k -> 35k"

        [Required]
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}
