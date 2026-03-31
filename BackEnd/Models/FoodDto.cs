using System.ComponentModel.DataAnnotations;

namespace Assigment.Models
{
    public class FoodDto
    {
        public int FoodItemId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên món")]
        public string Name { get; set; }

        public string? Description { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 0")]
        public decimal Price { get; set; }

        // Trường này để hiển thị ảnh cũ (nếu có)
        public string? ImageUrl { get; set; }

        // Trường này để hứng file ảnh mới upload lên (QUAN TRỌNG)
        public IFormFile? ImageFile { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn danh mục")]
        public int CategoryId { get; set; }

        // Trường này để hiển thị tên danh mục ra bảng
        public string? CategoryName { get; set; }

        public bool IsActive { get; set; }
    }
}
