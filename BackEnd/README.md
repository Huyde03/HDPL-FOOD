À, lỗi 401 (Unauthorized) chính là do bạn chưa gửi token JWT lên cho server lúc gọi API đó!

Và nguyên nhân là do lúc nãy giao diện Swagger chưa được cấu hình nút Authorize để bạn nhập JWT Token vào. Tôi vừa bổ sung cấu hình bảo mật JWT Token cho file 

Program.cs
 rồi nhé.

Bây giờ bạn hãy làm đúng theo trình tự sau để demo mượt mà 100% nha:

Trở lại Terminal/Command Prompt đang chạy Backend, bấm Ctrl + C để tắt server đang chạy đi.
Gõ lệnh dotnet run để chạy lại server (để nó nhận code mới của file Program.cs).
Mở lại đường dẫn Swagger trên trình duyệt web, lần này bạn sẽ thấy xuất hiện một nút Authorize hình ổ khóa rất to ở góc trên cùng bên phải.

--Bạn kéo xuống tìm API POST /api/Auth/Login, chạy thử bằng tài khoản:
json
{
  "email": "admin@gmail.com",
  "password": "Admin@123"
}

--Nhận kết quả trả về, copy chuỗi token siêu dài đó.
Cuộn lên trên cùng trang Swagger, bấm vào nút Authorize.
Nhập vào ô trống chữ Bearer  (nhớ có 1 dấu cách), rồi dán chuỗi token vừa copy vào sau đó (Ví dụ: Bearer eyJhbGc...) rồi ấn Authorize.
Tất cả các API lúc nãy bị lỗi 401 giờ đã được "kích hoạt" thành công! Bạn kéo xuống gọi lại API GET /api/summary (hoặc POST /api/FoodItems) là sẽ thấy data trả về thành công 200 OK ngay lập tức. Bạn thử lại xem được chưa nhé!


À, tôi vừa nhìn bức ảnh bạn gửi và đã phát hiện ra nguyên nhân rồi! 😂

Trong hình ảnh dòng lệnh `curl` của bạn, phần Header hiển thị là: 
`-H 'Authorization: "eyJhbGciOi...`

**Có 2 lỗi sai khi bạn dán token vào Swagger lúc nãy:**
1. Bạn đã quên gõ chữ `Bearer ` (kèm khoảng trắng) ở đằng trước.
2. Lúc copy token, bạn copy dính luôn cả **2 dấu ngoặc kép `"`** bao quanh chữ `eyJ...`. Token hợp lệ hoàn toàn không được có dấu ngoặc kép.

Chính vì token bị sai định dạng nên hệ thống không nhận diện được và báo **401 Unauthorized**.

### 🛠️ Tôi đã Code tính năng "Tự Động" báo lỗi này cho bạn!
Để bạn (và cả giáo viên chấm bài) không bao giờ bị nhầm lẫn nữa, tôi vừa nhảy vào file [Program.cs](cci:7://file:///e:/HDLP-FOOD/BackEnd/Program.cs:0:0-0:0) và nâng cấp nút **Authorize** của Swagger lên chế độ thông minh hơn:
- Bây giờ **bạn KHÔNG CẦN phải tự gõ chữ `Bearer ` nữa**. Hệ thống Swagger sẽ tự động thêm vào giúp bạn!

### Cách test lại cho đúng 100%:
1. Ra Terminal, bấm **Ctrl + C** tắt phiên bản cũ, rồi gõ `dotnet run` chạy lại Server.
2. Ra web Swagger (Refresh lại trang). 
3. Vào API [Login](cci:1://file:///e:/HDLP-FOOD/BackEnd/Controllers/AuthController.cs:91:8-153:9), lấy token. **CHÚ Ý CỰC KỲ QUAN TRỌNG:** Copy token cực kỳ cẩn thận, **BỎ 2 DẤU NGOẶC KÉP `"` Ở TRƯỚC VÀ SAU TOKEN ĐI NGAY LẬP TỨC**. Chỉ copy đoạn chữ ở giữa (bắt đầu bằng `eyJ...`).
4. Kéo lên trên, bấm nút **Authorize**. Dán cái đoạn chữ vừa copy vào (Swagger bây giờ đã có giao diện mới, bạn không cần gõ chữ Bearer nữa). Bấm OK.
5. Gọi lại API [Users](cci:1://file:///e:/HDLP-FOOD/BackEnd/Controllers/UserController.cs:63:8-92:9) hoặc `Vouchers`. Lần này bạn sẽ thấy ánh sáng chân lý (Mã `200 OK`) xuất hiện!

Bạn thử lại cẩn thận rồi báo lại tôi kết quả nhé!
