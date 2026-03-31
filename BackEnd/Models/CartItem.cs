using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assigment.Models
{
    public class CartItem
    {
        [Key]
        public int Id { get; set; } // Controller gọi c.Id

        [Required]
        public string UserId { get; set; } // Controller gọi c.UserId

        [Required]
        public int FoodItemId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        // Liên kết với bảng FoodItem để lấy Tên, Giá, Ảnh
        [ForeignKey("FoodItemId")]
        public virtual FoodItem FoodItem { get; set; }
    }
}