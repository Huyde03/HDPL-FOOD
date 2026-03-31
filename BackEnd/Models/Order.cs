using System.ComponentModel.DataAnnotations;

namespace Assigment.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        // --- CÁC TRƯỜNG CẬP NHẬT MỚI CHO GUEST & TRACKING ---

        [Required]
        public string OrderCode { get; set; } // Mã hóa đơn để khách tra cứu

        [Required]
        public string FullName { get; set; } // Tên người nhận (Dùng cho cả vãng lai và thành viên)

        [Required]
        [EmailAddress]
        public string Email { get; set; } // Để gửi hóa đơn điện tử

        public bool RequestInvoice { get; set; } // Khách có yêu cầu hóa đơn không?

        // --- CÁC TRƯỜNG CŨ ---

        public string? UserId { get; set; } // Null nếu là khách vãng lai

        public DateTime OrderDate { get; set; }

        [Required]
        public string ShippingAddress { get; set; }

        [Required]
        [Phone]
        public string PhoneNumber { get; set; }

        public string? Note { get; set; }

        public decimal TotalAmount { get; set; }

        public string Status { get; set; } // Pending, Confirmed, Shipping, Shipped, Cancelled

        // Navigation property
        public ICollection<OrderDetail> OrderDetails { get; set; }
    }
}