using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assigment.Models
{
    public class OrderDetail
    {
        [Key]
        public int OrderDetailId { get; set; }

        [Required]
        public int OrderId { get; set; }

        public int? FoodItemId { get; set; }

        public int? ComboId { get; set; }

        [Required]
        public int Quantity { get; set; }

        // --- VỀ TÍNH TOÀN VẸN (SNAPSHOT DATA) ---
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public string? FoodNameSnapshot { get; set; } // Lưu cứng Tên món tại thời điểm khách đặt

        // --- LIÊN KẾT DỮ LIỆU ---
        [ForeignKey("OrderId")]
        public virtual Order? Order { get; set; }

        [ForeignKey("FoodItemId")]
        public virtual FoodItem? FoodItem { get; set; }

        [ForeignKey("ComboId")]
        public virtual Combo? Combo { get; set; }
    }
}