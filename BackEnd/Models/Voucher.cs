namespace Assigment.Models
{
    // Model đại diện cho bảng Vouchers trong database
    public class Voucher
    {
        // Khóa chính, EF Core tự tăng
        public int VoucherId { get; set; }

        // Mã voucher mà khách nhập vào, ví dụ: "GIAM50K"
        public string Code { get; set; } = "";

        // ID của user được gán voucher này. Rỗng = áp dụng toàn hệ thống
        public string? UserId { get; set; }

        // Loại giảm giá: "Fixed" = giảm số tiền cố định, "Percent" = giảm theo %
        public string DiscountType { get; set; } = "Fixed";

        // Giá trị giảm: nếu Fixed thì là số tiền (50000), nếu Percent thì là % (10 = 10%)
        public decimal DiscountValue { get; set; }

        // Tổng tiền giỏ hàng tối thiểu để được áp dụng mã
        public decimal MinOrderAmount { get; set; }

        // Ngày hết hạn của mã voucher
        public DateTime ExpiryDate { get; set; }

        // Trạng thái: true = đang hoạt động, false = đã khóa
        public bool IsActive { get; set; } = true;

        // Giới hạn số lần dùng tối đa
        public int MaxUses { get; set; } = 100;

        // Đếm số lần đã được dùng thực tế
        public int UsedCount { get; set; } = 0;
    }
}
