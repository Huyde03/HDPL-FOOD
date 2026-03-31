<template>
  <div class="juicy-wrapper pb-5">
    <div class="container pt-4">
      <div class="mb-4 text-center text-lg-start">
        <span class="badge bg-lime text-dark border-2 border-dark border rounded-pill px-3 py-2 font-sans fw-bold mb-2 shadow-sm">
          🚀 CHỈ CÒN 1 BƯỚC NỮA THÔI
        </span>
        <h1 class="font-chunk text-dark lh-1 mt-2">THANH TOÁN & GIAO HÀNG 📦</h1>
      </div>

      <div class="row g-4">
        <div class="col-lg-7">
          <div class="bento-card bg-white p-4 p-md-5 border-2 border-dark border shadow-lg h-100 position-relative">
            <h3 class="font-chunk text-dark mb-4">
              <i class="bi bi-person-lines-fill text-orange me-2"></i> THÔNG TIN NGƯỜI NHẬN
            </h3>

            <div class="row g-3">
              <div class="col-12">
                <label class="font-sans fw-bold text-muted small text-uppercase mb-1">Họ và tên</label>
                <input v-model="form.fullName" class="form-control bento-input" placeholder="VD: Nguyễn Văn A" />
              </div>

              <div class="col-md-6">
                <label class="font-sans fw-bold text-muted small text-uppercase mb-1">Số điện thoại</label>
                <input v-model="form.phoneNumber" class="form-control bento-input" placeholder="09xxxxxxx" />
              </div>

              <div class="col-md-6">
                <label class="font-sans fw-bold text-muted small text-uppercase mb-1">Email (Nhận hóa đơn)</label>
                <input v-model="form.email" class="form-control bento-input" placeholder="email@example.com" />
              </div>

              <div class="col-12">
                <label class="font-sans fw-bold text-muted small text-uppercase mb-1">Địa chỉ giao hàng</label>
                <textarea v-model="form.address" class="form-control bento-input" rows="2" placeholder="Số nhà, đường..."></textarea>
              </div>

              <div class="col-12 mt-2">
                <div class="form-check form-switch p-3 bg-light rounded-3 border border-dashed border-dark">
                  <input class="form-check-input ms-0 me-3" type="checkbox" v-model="form.requestInvoice" id="invoiceCheck">
                  <label class="form-check-label font-sans fw-bold text-dark cursor-pointer" for="invoiceCheck">
                    NHẬN HÓA ĐƠN ĐIỆN TỬ QUA EMAIL 📧
                  </label>
                </div>
              </div>

              <div class="col-12 mt-4">
                <label class="font-sans fw-bold text-dark text-uppercase mb-2 d-block">Thanh toán bằng</label>
                <div class="d-flex flex-column gap-2">
                  <div class="payment-option">
                    <input type="radio" v-model="form.paymentMethod" value="COD" id="pay1" checked>
                    <label class="d-flex align-items-center w-100 p-3 rounded-3 border-2 border bg-light" for="pay1">
                      <i class="bi bi-cash-stack fs-3 text-success me-3"></i>
                      <span class="fw-bold font-sans">Tiền mặt (COD)</span>
                    </label>
                  </div>
                  <div class="payment-option">
                    <input type="radio" v-model="form.paymentMethod" value="ONLINE" id="pay2">
                    <label class="d-flex align-items-center w-100 p-3 rounded-3 border-2 border bg-light" for="pay2">
                      <i class="bi bi-qr-code-scan fs-3 text-primary me-3"></i>
                      <span class="fw-bold font-sans">Chuyển khoản / Ví điện tử</span>
                    </label>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>

        <div class="col-lg-5">
          <div class="bento-card bg-cream p-4 border-2 border-dark border shadow-lg sticky-lg-top" style="top: 100px;">
            <h4 class="font-chunk text-dark mb-4 text-center border-bottom border-2 border-dark border-dashed pb-3">
              HÓA ĐƠN CỦA BẠN 🧾
            </h4>

            <div class="order-list mb-4" style="max-height: 300px; overflow-y: auto;">
              <div v-for="item in cartStore.items" :key="item.id" class="d-flex align-items-center mb-3">
                <div class="bg-white border-2 border-dark border rounded-3 p-1 me-3 text-center" style="width: 50px;">
                  <span class="fw-bold font-sans">x{{ item.quantity }}</span>
                </div>
                <div class="flex-grow-1">
                  <h6 class="font-chunk text-dark mb-0 text-truncate" style="max-width: 150px;">{{ item.name }}</h6>
                </div>
                <div class="text-end fw-black font-sans">{{ (item.price * item.quantity).toLocaleString() }}₫</div>
              </div>
            </div>

          <!-- VOUCHER SECTION — Khu vực nhập mã giảm giá (MỚI THÊM) -->
            <div class="mb-3">
              <label class="font-sans fw-bold text-dark small text-uppercase mb-1">
                🎟️ Mã giảm giá
              </label>
              <!-- Input + nút "Áp dụng" nằm cùng hàng -->
              <div class="input-group">
                <!-- v-model="voucherCode": bind giá trị ô input với biến voucherCode -->
                <input
                  v-model="voucherCode"
                  class="form-control bento-input rounded-start-3"
                  placeholder="Nhập mã voucher..."
                  style="border-right: none;"
                />
                <!-- @click="applyVoucher": gọi hàm kiểm tra khi bấm nút -->
                <!-- :disabled="voucherLoading": vô hiệu nút khi đang chờ API trả về -->
                <button
                  @click="applyVoucher"
                  class="btn btn-dark fw-bold font-sans px-3 rounded-end-3"
                  :disabled="voucherLoading"
                >
                  <!-- Hiện spinner khi đang gọi API, hiện chữ khi rảnh -->
                  <span v-if="!voucherLoading">Áp dụng</span>
                  <span v-else class="spinner-border spinner-border-sm"></span>
                </button>
              </div>

              <!-- Thông báo kết quả: xanh nếu thành công, đỏ nếu lỗi -->
              <!-- v-if="voucherMessage": chỉ hiện khi có thông báo -->
              <div
                v-if="voucherMessage"
                class="mt-2 small fw-bold px-2 py-1 rounded-2"
                :class="discountAmount > 0 ? 'text-success bg-success bg-opacity-10' : 'text-danger bg-danger bg-opacity-10'"
              >
                {{ voucherMessage }}
              </div>
            </div>
            <!-- KẾT THÚC VOUCHER SECTION -->

           <div class="bg-white p-3 rounded-3 border-2 border-dark border mb-4">
                <!-- Dòng tạm tính: luôn hiển thị tổng gốc chưa giảm -->
                <div class="d-flex justify-content-between mb-2 font-sans fw-bold text-muted">
                    <span>Tạm tính</span>
                    <span>{{ (cartStore.totalAmount ?? 0).toLocaleString() }}₫</span>
                </div>

                <!-- Dòng giảm giá: CHỈ hiện khi discountAmount > 0 (đã áp dụng voucher thành công) -->
                <div
                  v-if="discountAmount > 0"
                  class="d-flex justify-content-between mb-2 font-sans fw-bold text-success"
                >
                    <span>🎉 Giảm giá</span>
                    <!-- Dấu trừ (-) để khách thấy rõ đang được giảm -->
                    <span>- {{ discountAmount.toLocaleString() }}₫</span>
                </div>

                <div class="d-flex justify-content-between mb-2 font-sans fw-bold text-success">
                    <span>Phí vận chuyển</span>
                    <span>Miễn phí</span>
                </div>

                <div class="border-top border-2 border-dark my-2 pt-2 d-flex justify-content-between align-items-center">
                    <span class="font-chunk text-dark fs-5">TỔNG CỘNG</span>
                    <!-- finalTotal là computed property: tự động = tạm tính - giảm giá -->
                    <span class="font-chunk text-orange fs-3">
                        {{ finalTotal.toLocaleString() }}₫
                    </span>
                </div>
            </div>

            <button @click="handleCheckout" :disabled="loading" class="btn-pill-lime w-100 py-3 fs-5 shadow-sm border-2 border-dark">
              <span v-if="!loading">XÁC NHẬN ĐẶT HÀNG 🚀</span>
              <span v-else class="spinner-border spinner-border-sm"></span>
            </button>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, computed } from 'vue';
import { useAuthStore } from '../stores/auth';
import { useCartStore } from '../stores/cart';
import api from '../stores/api';
import { useRouter } from 'vue-router';
import { onMounted } from 'vue';
import Swal from 'sweetalert2'; // Dùng để hiện mã hóa đơn đẹp mắt

const authStore = useAuthStore();
const cartStore = useCartStore();
const router = useRouter();
const loading = ref(false);

const form = reactive({
  fullName: '',
  phoneNumber: '',
  email: '',
  address: '',
  deliveryType: 'Delivery',
  paymentMethod: 'COD',
  note: '',
  requestInvoice: false
});

// --- VOUCHER LOGIC (MỚI THÊM) ---

// Biến lưu mã voucher đang nhập trong ô input
const voucherCode = ref('');

// Biến điều khiển trạng thái loading của nút "Áp dụng"
const voucherLoading = ref(false);

// Thông báo hiển thị dưới ô input (thành công hoặc lỗi)
const voucherMessage = ref('');

// Số tiền được giảm sau khi API xác nhận voucher hợp lệ (mặc định 0)
const discountAmount = ref(0);

// computed property: tự động tính tổng cuối = tạm tính - giảm giá
// Vue sẽ tự re-render bất cứ khi nào cartStore.totalAmount hoặc discountAmount thay đổi
const finalTotal = computed(() =>
  Math.max(0, (cartStore.totalAmount ?? 0) - discountAmount.value)
);

// Hàm gọi API kiểm tra voucher — chạy khi bấm nút "Áp dụng"
const applyVoucher = async () => {
  // Không làm gì nếu ô input trống
  if (!voucherCode.value.trim()) return;

  // Reset trạng thái trước mỗi lần gọi
  voucherLoading.value = true;
  voucherMessage.value = '';
  discountAmount.value = 0;

  try {
    // Gọi POST /api/Voucher/Validate với mã và tổng tiền hiện tại
    // AJAX call — trang KHÔNG reload, chỉ cập nhật dữ liệu
    const res = await api.post('/Voucher/Validate', {
      code: voucherCode.value,
      cartTotal: cartStore.totalAmount,
      userId: authStore.user?.id || null 
    });

    // Gán thông báo từ server (cả thành công lẫn thất bại)
    voucherMessage.value = res.data.message;

    if (res.data.isValid) {
      // Nếu hợp lệ: lưu số tiền giảm → finalTotal computed tự cập nhật ngay
      discountAmount.value = res.data.discountAmount;
    }
  } catch {
    voucherMessage.value = 'Không thể kết nối server. Vui lòng thử lại.';
  } finally {
    // Luôn tắt loading dù thành công hay lỗi
    voucherLoading.value = false;
  }
};
// --- KẾT THÚC VOUCHER LOGIC ---

onMounted(() => {
  // Thêm dấu ?. để nếu user là null thì code không bị sập
  if (authStore.isLoggedIn) {
    form.fullName = authStore.user?.fullName || '';
    form.email = authStore.user?.email || '';
    form.phoneNumber = authStore.user?.phoneNumber || '';
    form.address = authStore.user?.address || '';
  }
});

const handleCheckout = async () => {
  // 1. Validation: Đảm bảo khách điền đủ thông tin
  if (!form.fullName || !form.phoneNumber || !form.address || !form.email) {
    alert("Vui lòng điền đầy đủ thông tin để nhận món và hóa đơn nhé!");
    return;
  }

  try {
    loading.value = true;

    // Lưu lại tổng tiền hiện tại (đã áp dụng voucher) trước khi thực hiện bất kỳ lệnh xóa nào
    const checkoutTotal = finalTotal.value;

    // 2. Map dữ liệu: Tự động lấy UserId nếu đã đăng nhập
    const orderData = {
      // Nếu authStore có user thì lấy ID, không thì để null cho khách vãng lai
      userId: authStore.user?.id || authStore.user?.userId, 
      fullName: form.fullName,
      email: form.email,
      phoneNumber: form.phoneNumber,
      shippingAddress: form.address, 
      note: form.note || "",
      requestInvoice: form.requestInvoice || false,
      voucherCode: discountAmount.value > 0 ? voucherCode.value : null,
      // Đảm bảo tên các trường khớp 100% với DTO ở Backend
      cartItems: cartStore.items.map(item => ({
        foodItemId: item.foodItemId || (item.comboId ? null : item.id),
        comboId: item.comboId || null,
        quantity: item.quantity,
        price: item.price
      }))
    };

    // 3. Gọi API đặt hàng
    const res = await api.post('/Orders/Checkout', orderData);

    // Kiểm tra phản hồi từ Server (Thường là 200 OK)
    if (res.status === 200 || res.data.success) { 
      // KHÔNG gọi clearCart ở đây để tránh giao diện phía sau hiện 0₫ ngay lập tức
      
      Swal.fire({
        title: 'ĐẶT HÀNG THÀNH CỘNG! 🎉',
        html: `
          <div class="text-start font-sans">
            <p>Mã hóa đơn: <b class="text-danger">${res.data.orderCode}</b></p>
            <p>Tổng thanh toán: <b>${checkoutTotal.toLocaleString()}₫</b></p>
            <hr class="border-dark">
            <p class="small text-muted text-center">Tớ đã gửi thông tin hóa đơn về email cho cậu rồi nhé!</p>
          </div>
        `, 
        icon: 'success',
        confirmButtonText: 'Tuyệt vời!',
        confirmButtonColor: '#FF5E00' // Màu cam thương hiệu HDPL
      }).then(() => {
        // CHỈ xóa giỏ hàng và chuyển trang sau khi khách đã nhấn xác nhận
        cartStore.clearCart(); 
        router.push('/');
      });
    } 
  } catch (err) {
    // 4. Bắt lỗi và hiển thị thông báo chi tiết
    console.error("Lỗi đặt hàng chi tiết:", err.response?.data);
    const errorMsg = err.response?.data?.message || "Hệ thống đang bận, cậu thử lại sau nhé!";
    alert(errorMsg);
  } finally {
    loading.value = false;
  }
};
</script>

<style scoped>
/* Đồng bộ CSS Juicy */
.font-chunk { font-family: 'Rowdies', cursive; }
.font-sans { font-family: 'Outfit', sans-serif; }
.bg-lime { background-color: #CCFF00 !important; }
.bg-cream { background-color: #FFF5E1 !important; }
.text-orange { color: #FF5E00 !important; }

.bento-card { border-radius: 24px; }
.bento-input { border: 2px solid #000; border-radius: 12px; padding: 12px; font-weight: 600; }
.bento-input:focus { border-color: #FF5E00; box-shadow: 4px 4px 0px #000; }

.payment-option input { display: none; }
.payment-option label { cursor: pointer; border: 2px solid #EEE; transition: 0.2s; }
.payment-option input:checked + label { border-color: #000; background-color: #CCFF00 !important; box-shadow: 4px 4px 0px #000; }

.btn-pill-lime { background: #CCFF00; border-radius: 50px; font-weight: 800; transition: 0.2s; cursor: pointer; }
.btn-pill-lime:hover { transform: translate(-2px, -2px); box-shadow: 4px 4px 0px #000; }
</style>