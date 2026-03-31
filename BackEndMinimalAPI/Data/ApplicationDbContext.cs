using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Assigment.Models;

namespace Assigment.Data
{
    // QUAN TRỌNG: Kế thừa IdentityDbContext<User> để có tính năng Đăng nhập/Phân quyền
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Lưu ý: Không cần khai báo DbSet<User> vì IdentityDbContext đã có sẵn
        public DbSet<FoodCategory> FoodCategories { get; set; }
        public DbSet<FoodItem> FoodItems { get; set; }
        public DbSet<Combo> Combos { get; set; }
        public DbSet<ComboItem> ComboItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Voucher> Vouchers { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; } // THÊM BẢNG LƯU VẾT LOGS
        
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // --- 1. CẤU HÌNH KHÓA CHÍNH TỔ HỢP CHO COMBO ITEM ---
            builder.Entity<ComboItem>()
                .HasKey(ci => new { ci.ComboId, ci.FoodItemId });

            // Cấu hình mối quan hệ rõ ràng (Optional)
            builder.Entity<ComboItem>()
                .HasOne(ci => ci.Combo)
                .WithMany(c => c.ComboItems)
                .HasForeignKey(ci => ci.ComboId);

            builder.Entity<ComboItem>()
                .HasOne(ci => ci.FoodItem)
                .WithMany(f => f.ComboItems)
                .HasForeignKey(ci => ci.FoodItemId);


            // --- 2. SEED DATA: DANH MỤC (CATEGORIES) ---
            builder.Entity<FoodCategory>().HasData(
                new FoodCategory { CategoryId = 1, Name = "Gà Rán", Description = "Gà rán giòn tan chuẩn vị" },
                new FoodCategory { CategoryId = 2, Name = "Burger & Cơm", Description = "Bữa chính no bụng" },
                new FoodCategory { CategoryId = 3, Name = "Thức Uống", Description = "Giải khát mát lạnh" },
                new FoodCategory { CategoryId = 4, Name = "Món Ăn Kèm", Description = "Khoai tây, Salad và hơn thế nữa" }
            );

            // --- 3. SEED DATA: 30 SẢN PHẨM (FOOD ITEMS) ---
            builder.Entity<FoodItem>().HasData(
                // --- DM 1: GÀ RÁN (8 Món) ---
                new FoodItem { FoodItemId = 1, Name = "Gà Rán Truyền Thống (1 miếng)", Price = 35000, Description = "Da giòn thịt mềm, vị nguyên bản.", ImageUrl = "/images/food/ga-truyen-thong.jpg", CategoryId = 1 },
                new FoodItem { FoodItemId = 2, Name = "Gà Giòn Cay (1 miếng)", Price = 38000, Description = "Vị cay nồng kích thích vị giác.", ImageUrl = "/images/food/ga-cay.jpg", CategoryId = 1 },
                new FoodItem { FoodItemId = 3, Name = "Cánh Gà Sốt BBQ (3 cánh)", Price = 85000, Description = "Đẫm sốt BBQ đậm đà.", ImageUrl = "/images/food/canh-ga-bbq.jpg", CategoryId = 1 },
                new FoodItem { FoodItemId = 4, Name = "Đùi Gà Quay Tiêu", Price = 40000, Description = "Thơm lừng mùi tiêu đen.", ImageUrl = "/images/food/dui-ga-tieu.jpg", CategoryId = 1 },
                new FoodItem { FoodItemId = 5, Name = "Gà Popcorn (Lớn)", Price = 65000, Description = "Gà viên giòn rụm, ăn vặt cực đã.", ImageUrl = "/images/food/ga-popcorn.jpg", CategoryId = 1 },
                new FoodItem { FoodItemId = 6, Name = "Gà Sốt Phô Mai", Price = 45000, Description = "Phủ lớp phô mai béo ngậy.", ImageUrl = "/images/food/ga-pho-mai.jpg", CategoryId = 1 },
                new FoodItem { FoodItemId = 7, Name = "Gà Rán Không Xương (3 miếng)", Price = 90000, Description = "Thịt nạc mềm mọng, không lo xương.", ImageUrl = "/images/food/ga-khong-xuong.jpg", CategoryId = 1 },
                new FoodItem { FoodItemId = 8, Name = "Gà Tắm Nước Mắm", Price = 42000, Description = "Vị mặn ngọt hài hòa kiểu Việt.", ImageUrl = "/images/food/ga-nuoc-mam.jpg", CategoryId = 1 },

                // --- DM 2: BURGER & CƠM (8 Món) ---
                new FoodItem { FoodItemId = 9, Name = "Burger Gà Giòn", Price = 55000, Description = "Kẹp thịt gà chiên giòn và xà lách.", ImageUrl = "/images/food/burger-ga.jpg", CategoryId = 2 },
                new FoodItem { FoodItemId = 10, Name = "Burger Bò Phô Mai", Price = 65000, Description = "Bò nướng lửa hồng cùng phô mai Cheddar.", ImageUrl = "/images/food/burger-bo.jpg", CategoryId = 2 },
                new FoodItem { FoodItemId = 11, Name = "Burger Tôm", Price = 60000, Description = "Nhân tôm tươi sần sật.", ImageUrl = "/images/food/burger-tom.jpg", CategoryId = 2 },
                new FoodItem { FoodItemId = 12, Name = "Burger 2 Tầng (Double)", Price = 95000, Description = "Gấp đôi thịt, gấp đôi năng lượng.", ImageUrl = "/images/food/burger-double.jpg", CategoryId = 2 },
                new FoodItem { FoodItemId = 13, Name = "Cơm Gà Giòn Sốt Nấm", Price = 45000, Description = "Cơm trắng dẻo cùng sốt nấm hương.", ImageUrl = "/images/food/com-ga-nam.jpg", CategoryId = 2 },
                new FoodItem { FoodItemId = 14, Name = "Cơm Gà Quay Teriyaki", Price = 50000, Description = "Sốt Nhật bản mặn ngọt.", ImageUrl = "/images/food/com-teriyaki.jpg", CategoryId = 2 },
                new FoodItem { FoodItemId = 15, Name = "Cơm Phi Lê Gà Xiên Que", Price = 40000, Description = "Tiện lợi và ngon miệng.", ImageUrl = "/images/food/com-xien-que.jpg", CategoryId = 2 },
                new FoodItem { FoodItemId = 16, Name = "Mì Ý Sốt Bò Bằm", Price = 55000, Description = "Món Âu kinh điển được yêu thích.", ImageUrl = "/images/food/mi-y-bo.jpg", CategoryId = 2 },

                // --- DM 3: THỨC UỐNG (7 Món) ---
                new FoodItem { FoodItemId = 17, Name = "Coca Cola Tươi (L)", Price = 25000, Description = "Sảng khoái tức thì.", ImageUrl = "/images/food/coca.jpg", CategoryId = 3 },
                new FoodItem { FoodItemId = 18, Name = "Pepsi Tươi (L)", Price = 25000, Description = "Giải nhiệt cuộc sống.", ImageUrl = "/images/food/pepsi.jpg", CategoryId = 3 },
                new FoodItem { FoodItemId = 19, Name = "Trà Đào Cam Sả", Price = 45000, Description = "Thanh mát, giải nhiệt.", ImageUrl = "/images/food/tra-dao.jpg", CategoryId = 3 },
                new FoodItem { FoodItemId = 20, Name = "Trà Sữa Trân Châu", Price = 40000, Description = "Vị trà đậm đà, trân châu dai ngon.", ImageUrl = "/images/food/tra-sua.jpg", CategoryId = 3 },
                new FoodItem { FoodItemId = 21, Name = "Milo Dầm", Price = 35000, Description = "Thức uống năng lượng cho giới trẻ.", ImageUrl = "/images/food/milo.jpg", CategoryId = 3 },
                new FoodItem { FoodItemId = 22, Name = "Nước Cam Ép", Price = 50000, Description = "Vitamin C tự nhiên.", ImageUrl = "/images/food/nuoc-cam.jpg", CategoryId = 3 },
                new FoodItem { FoodItemId = 23, Name = "7Up Chanh", Price = 25000, Description = "Vị chanh tươi mát.", ImageUrl = "/images/food/7up.jpg", CategoryId = 3 },

                // --- DM 4: MÓN ĂN KÈM (7 Món) ---
                new FoodItem { FoodItemId = 24, Name = "Khoai Tây Chiên (L)", Price = 30000, Description = "Giòn rụm, chấm tương ớt cực đã.", ImageUrl = "/images/food/khoai-tay.jpg", CategoryId = 4 },
                new FoodItem { FoodItemId = 25, Name = "Khoai Tây Lắc Phô Mai", Price = 35000, Description = "Thêm lớp bột phô mai mặn béo.", ImageUrl = "/images/food/khoai-lac.jpg", CategoryId = 4 },
                new FoodItem { FoodItemId = 26, Name = "Salad Bắp Cải (Coleslaw)", Price = 20000, Description = "Giải ngấy hiệu quả.", ImageUrl = "/images/food/salad.jpg", CategoryId = 4 },
                new FoodItem { FoodItemId = 27, Name = "Súp Gà Nấm", Price = 25000, Description = "Khai vị nhẹ nhàng, ấm bụng.", ImageUrl = "/images/food/sup-ga.jpg", CategoryId = 4 },
                new FoodItem { FoodItemId = 28, Name = "Bánh Tart Trứng (1 cái)", Price = 18000, Description = "Vỏ xốp, nhân trứng mềm mịn.", ImageUrl = "/images/food/tart-trung.jpg", CategoryId = 4 },
                new FoodItem { FoodItemId = 29, Name = "Mực Vòng Chiên Giòn", Price = 60000, Description = "Hải sản ăn kèm thú vị.", ImageUrl = "/images/food/muc-chien.jpg", CategoryId = 4 },
                new FoodItem { FoodItemId = 30, Name = "Mash Potatoes (Khoai nghiền)", Price = 25000, Description = "Mềm mịn, tan trong miệng.", ImageUrl = "/images/food/khoai-nghien.jpg", CategoryId = 4 }
            );
             // --- 4. SEED DATA: VOUCHER MẪU ---
            builder.Entity<Voucher>().HasData(
                // Mã giảm cố định 50,000đ, đơn tối thiểu 200,000đ
                new Voucher
                {
                    VoucherId = 1,
                    Code = "GIAM50K",
                    DiscountType = "Fixed",
                    DiscountValue = 50000,
                    MinOrderAmount = 200000,
                    ExpiryDate = new DateTime(2026, 12, 31),
                    IsActive = true,
                    MaxUses = 100,
                    UsedCount = 0
                },
                // Mã giảm 10%, đơn tối thiểu 100,000đ
                new Voucher
                {
                    VoucherId = 2,
                    Code = "SALE10",
                    DiscountType = "Percent",
                    DiscountValue = 10,
                    MinOrderAmount = 100000,
                    ExpiryDate = new DateTime(2026, 12, 31),
                    IsActive = true,
                    MaxUses = 200,
                    UsedCount = 0
                },
                // Mã test đã hết hạn — dùng để kiểm tra logic từ chối
                new Voucher
                {
                    VoucherId = 3,
                    Code = "HETHAN",
                    DiscountType = "Fixed",
                    DiscountValue = 30000,
                    MinOrderAmount = 0,
                    ExpiryDate = new DateTime(2024, 1, 1),
                    IsActive = true,
                    MaxUses = 50,
                    UsedCount = 0
                }
            );
        }
    }
}