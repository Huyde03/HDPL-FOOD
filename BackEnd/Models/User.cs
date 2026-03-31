using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Assigment.Models
{
    // 1. Kế thừa IdentityUser
    public class User : IdentityUser
    {
        // --- NHỮNG CỘT SAU ĐÂY ĐÃ BỊ XÓA VÌ IDENTITYUSER ĐÃ CÓ SẴN ---
        // - UserId (Identity dùng chuỗi "Id")
        // - UserName
        // - PasswordHash
        // - Email
        // - PhoneNumber
        // -------------------------------------------------------------

        // 2. Chỉ giữ lại những cột tùy chỉnh của bạn:
        [Required, StringLength(100)]
        public string FullName { get; set; } = null!;

        [Required, StringLength(200)]
        public string Address { get; set; } = null!;

        public DateTime? DateOfBirth { get; set; }

        public bool IsActive { get; set; } = true;

        // Lưu ý: Identity quản lý Role qua bảng riêng (AspNetUserRoles)
        // nên ta không cần cột "Role" ở đây nữa.

        // Relationship
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}