using Assigment.Data;
using Assigment.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Assigment.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Assigment.Controllers
{
    // --- DTOs để hứng dữ liệu từ Vue.js ---
    public class CartItemRequest
    {
        public int? FoodItemId { get; set; }
        public int? ComboId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }

    public class CheckoutDto
    {
        public string? UserId { get; set; } // Null nếu là khách vãng lai
        public string FullName { get; set; } = string.Empty; // Tên người nhận
        public string Email { get; set; } = string.Empty; // Để gửi hóa đơn điện tử
        public string ShippingAddress { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Note { get; set; }
        public bool RequestInvoice { get; set; } // Khách có muốn nhận hóa đơn qua email không?
        public string? VoucherCode { get; set; } // Thêm mã voucher khách nhập
        public List<CartItemRequest> CartItems { get; set; } = new List<CartItemRequest>();
    }
    public class UpdateOrderStatusDto
    {
        public string Status { get; set; } = string.Empty;
    }

    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailSender _emailSender;

        public OrdersController(ApplicationDbContext context, IEmailSender emailSender)
        {
            _context = context;
            _emailSender = emailSender;
        }

        // 1. POST: Đặt hàng (Hỗ trợ cả Thành viên & Vãng lai)
        [HttpPost("Checkout")] // Đường dẫn đầy đủ: api/Orders/Checkout
        public async Task<IActionResult> Checkout([FromBody] CheckoutDto model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (model.CartItems == null || !model.CartItems.Any())
                return BadRequest(new { message = "Giỏ hàng trống!" });

            // --- SINH MÃ ĐƠN HÀNG TỰ ĐỘNG (Dùng để tra cứu) ---
            // Ví dụ: HDPL-20260223-A1B2
            string orderCode = "HDPL-" + DateTime.Now.ToString("yyyyMMdd") + "-" + Guid.NewGuid().ToString().Substring(0, 4).ToUpper();

            // Tính toán tổng tiền giỏ hàng
            decimal totalAmount = model.CartItems.Sum(item => item.Quantity * item.Price);
            decimal discountAmount = 0;

            // Xử lý Voucher nếu khách có nhập mã
            if (!string.IsNullOrEmpty(model.VoucherCode))
            {
                var normalizedCode = model.VoucherCode.Trim().ToUpper();
                var voucher = await _context.Vouchers.FirstOrDefaultAsync(v => v.Code.ToUpper() == normalizedCode);

                // Kiểm tra voucher hợp lệ
                if (voucher != null && voucher.IsActive && DateTime.Now <= voucher.ExpiryDate && voucher.UsedCount < voucher.MaxUses && totalAmount >= voucher.MinOrderAmount)
                {
                    // Validation Voucher cá nhân: nếu voucher có UserId mà khách khác dùng thì đá ra lỗi
                    if (!string.IsNullOrEmpty(voucher.UserId) && voucher.UserId != model.UserId)
                    {
                        return BadRequest(new { message = "Mã giảm giá này không dành cho tài khoản của bạn." });
                    }
                    if (voucher.DiscountType == "Percent")
                    {
                        discountAmount = Math.Round(totalAmount * voucher.DiscountValue / 100);
                    }
                    else
                    {
                        discountAmount = voucher.DiscountValue;
                    }

                    discountAmount = Math.Min(discountAmount, totalAmount);
                    
                    // Tăng số lượt sử dụng
                    voucher.UsedCount++;
                }
            }

            var order = new Order
            {
                OrderCode = orderCode, // Mã định danh đơn hàng
                UserId = model.UserId, // Nếu null = Khách vãng lai
                FullName = model.FullName,
                Email = model.Email,
                OrderDate = DateTime.Now,
                ShippingAddress = model.ShippingAddress,
                PhoneNumber = model.PhoneNumber,
                Note = model.Note,
                Status = "Pending",
                RequestInvoice = model.RequestInvoice,
                TotalAmount = totalAmount - discountAmount
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Lưu chi tiết món ăn và Snapshot Tên món
            foreach (var item in model.CartItems)
            {
                string? snapshotName = null;
                
                // Lấy tên thật từ DB ở thời điểm hiện tại để làm Snapshot
                if (item.FoodItemId.HasValue)
                {
                    var food = await _context.FoodItems.FindAsync(item.FoodItemId.Value);
                    if (food != null) snapshotName = food.Name;
                }
                else if (item.ComboId.HasValue)
                {
                    var combo = await _context.Combos.FindAsync(item.ComboId.Value);
                    if (combo != null) snapshotName = combo.Name;
                }

                _context.OrderDetails.Add(new OrderDetail
                {
                    OrderId = order.OrderId,
                    FoodItemId = item.FoodItemId,
                    ComboId = item.ComboId,
                    Quantity = item.Quantity,
                    Price = item.Price,
                    FoodNameSnapshot = snapshotName // Lưu cứng tên món ăn vào thời điểm này
                });
            }

            await _context.SaveChangesAsync();

            // --- LOGIC GỬI EMAIL (Nếu khách yêu cầu) ---
            if (model.RequestInvoice && !string.IsNullOrEmpty(model.Email))
            {
                string subject = $"Xác nhận đơn hàng: {orderCode}";
                string body = $@"<h3>Cảm ơn bạn đã đặt hàng tại HDPL Food!</h3>
                                 <p>Mã đơn hàng của bạn là: <strong>{orderCode}</strong></p>
                                 <p>Tổng tiền: <strong>{order.TotalAmount:N0} VNĐ</strong></p>
                                 <p>Vui lòng giữ mã đơn hàng để tra cứu trên hệ thống.</p>
                                 <p>Chúng tôi sẽ xử lý và giao hàng sớm nhất có thể!</p>";
                try 
                {
                    await _emailSender.SendAsync(model.Email, subject, body);
                } 
                catch (Exception ex)
                {
                    // Lỗi gửi mail không ngăn cản việc tạo đơn hàng
                    Console.WriteLine("Lỗi gửi email: " + ex.Message);
                }
            }

            return Ok(new
            {
                success = true,
                message = "Đặt hàng thành công!",
                orderCode = orderCode, // Trả mã này về để Vue hiển thị cho khách
                orderId = order.OrderId
            });
        }

        // 6. GET: Tra cứu đơn hàng cho khách vãng lai
        [HttpGet("Track/{orderCode}")]
        public async Task<IActionResult> TrackGuestOrder(string orderCode)
        {
            if (string.IsNullOrEmpty(orderCode)) return BadRequest();

            // Chuẩn hóa mã nhập vào: Viết hoa và xóa khoảng trắng 2 đầu
            string cleanCode = orderCode.Trim().ToUpper();

            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.FoodItem)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Combo)
                // So sánh chính xác sau khi đã chuẩn hóa
                .FirstOrDefaultAsync(o => o.OrderCode.ToUpper() == cleanCode);

            if (order == null) 
            {
                return NotFound(new { message = $"Không tìm thấy đơn hàng với mã: {orderCode}" });
            }

            var result = new
            {
                order.OrderId,
                order.OrderCode,
                order.OrderDate,
                order.FullName,
                order.PhoneNumber,
                order.ShippingAddress,
                order.Status,
                order.TotalAmount,
                Items = order.OrderDetails.Select(od => new
                {
                    od.FoodItemId,
                    od.ComboId,
                    FoodName = !string.IsNullOrEmpty(od.FoodNameSnapshot) 
                                ? od.FoodNameSnapshot 
                                : (od.FoodItem != null ? od.FoodItem.Name : (od.Combo != null ? od.Combo.Name : "Món đã xóa")),
                    od.Quantity,
                    od.Price
                })
            };

            return Ok(result);
        }

        // 3. GET: Admin lấy tất cả đơn hàng
        [HttpGet]
        [Authorize(Roles = "Manager,Admin,Accountant,Kitchen")]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _context.Orders
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
            return Ok(orders);
        }

        // 4. GET: Chi tiết 1 đơn hàng
        [HttpGet("{id}")]
        [Authorize(Roles = "Manager,Admin,Accountant,Kitchen")]
        public async Task<IActionResult> GetDetails(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.FoodItem)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Combo)
                        .ThenInclude(c => c!.ComboItems)
                            .ThenInclude(ci => ci.FoodItem)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null) return NotFound();

            var result = new
            {
                order.OrderId,
                order.Status,
                order.TotalAmount,
                order.ShippingAddress,
                Items = order.OrderDetails.Select(od => new
                {
                    od.FoodItemId,
                    od.ComboId,
                    FoodName = !string.IsNullOrEmpty(od.FoodNameSnapshot) 
                                ? od.FoodNameSnapshot 
                                : (od.FoodItem != null ? od.FoodItem.Name : (od.Combo != null ? od.Combo.Name : "Món đã xóa")),
                    od.Quantity,
                    od.Price,
                    ComboItems = od.Combo != null ? od.Combo.ComboItems.Select(ci => new {
                        FoodName = ci.FoodItem != null ? ci.FoodItem.Name : "Món rỗng",
                        Quantity = ci.Quantity
                    }) : null
                })
            };

            return Ok(result);
        }

        // 5. PUT: Cập nhật trạng thái (Admin)
        [HttpPut("{id}/Status")]
        [Authorize(Roles = "Manager,Admin,Kitchen")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateOrderStatusDto model)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound();

            var currentRole = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;

            // Định nghĩa luồng trạng thái chuẩn cho Role Kitchen
            var validTransitions = new Dictionary<string, List<string>>
            {
                { "Pending", new List<string> { "Preparing" } },   // Chỉ cho phép chuyển từ Pending sang Preparing
                { "Preparing", new List<string> { "Shipping" } }, // Preparing -> Shipping
                { "Shipping", new List<string> { "Completed" } }, // Shipping -> Completed
                { "Completed", new List<string>() },
                { "Cancelled", new List<string>() }
            };

            // Nếu không phải Manager/Admin, phải tuân thủ luồng trạng thái khép kín
            if (currentRole != "Manager" && currentRole != "Admin")
            {
                if (!validTransitions.ContainsKey(order.Status) || !validTransitions[order.Status].Contains(model.Status))
                {
                    return BadRequest(new { message = $"Nhân viên không được phép chuyển từ trạng thái '{order.Status}' sang '{model.Status}'!" });
                }
            }

            // Nếu trạng thái thay đổi thì tạo log
            if (model.Status != order.Status)
            {
                var actionName = model.Status == "Cancelled" ? "Hủy Đơn Hàng" : "Cập nhật Đơn Hàng";
                LogAction(actionName, $"Đơn hàng #{order.OrderId} (Mã: {order.OrderCode}) chuyển từ '{order.Status}' sang '{model.Status}'");
            }

            order.Status = model.Status;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Cập nhật thành công!" });
        }
        [HttpGet("History/{userId}")]
        public async Task<IActionResult> GetHistory(string userId)
        {
            var orders = await _context.Orders
                .Where(o => o.UserId == userId)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.FoodItem)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Combo)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            var result = orders.Select(order => new
            {
                order.OrderId,
                order.OrderCode,
                order.OrderDate,
                order.Status,
                order.TotalAmount,
                order.ShippingAddress,
                Items = order.OrderDetails.Select(od => new
                {
                    od.FoodItemId,
                    od.ComboId,
                    FoodName = !string.IsNullOrEmpty(od.FoodNameSnapshot) 
                                ? od.FoodNameSnapshot 
                                : (od.FoodItem != null ? od.FoodItem.Name : (od.Combo != null ? od.Combo.Name : "Món đã xóa")),
                    od.Quantity,
                    od.Price
                })
            });

            return Ok(result);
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
        }
    }
}