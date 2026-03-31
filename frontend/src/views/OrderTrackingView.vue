<template>
  <div class="juicy-wrapper py-5 bg-light min-vh-100">
    <div class="container">
      <div class="col-lg-6 mx-auto">
        <div class="bento-card bg-white p-4 border-2 border-dark border shadow-sm mb-4">
          <h3 class="font-chunk text-center mb-3">TRA CỨU ĐƠN HÀNG 🔍</h3>
          <div class="d-flex gap-2">
            <input v-model="orderCode" class="form-control bento-input" placeholder="Nhập mã HDPL-..." @keyup.enter="trackOrder" />
            <button @click="trackOrder" :disabled="loading" class="btn btn-dark fw-bold px-4 rounded-3">
              <span v-if="!loading">TÌM</span>
              <span v-else class="spinner-border spinner-border-sm"></span>
            </button>
          </div>
        </div>

        <div v-if="orderResult" class="invoice-paper p-4 p-md-5 shadow-lg position-relative overflow-hidden">
          <div class="zigzag-top"></div>

          <div class="text-center mb-4">
            <h2 class="font-chunk mb-1">HDPL FOOD 🍔</h2>
            <p class="font-sans small text-muted mb-0">HÓA ĐƠN ĐIỆN TỬ TẠM TÍNH</p>
            <div class="divider-dashed my-3"></div>
          </div>

          <div class="row font-sans small mb-4">
            <div class="col-6">
              <p class="mb-1 text-muted">MÃ HÓA ĐƠN:</p>
              <p class="fw-bold text-dark">{{ orderResult.orderCode }}</p>
            </div>
            <div class="col-6 text-end">
              <p class="mb-1 text-muted">NGÀY ĐẶT:</p>
              <p class="fw-bold text-dark">{{ new Date(orderResult.orderDate).toLocaleString('vi-VN') }}</p>
            </div>
            <div class="col-12 mt-2">
              <p class="mb-1 text-muted">KHÁCH HÀNG:</p>
              <p class="fw-bold text-dark mb-0">{{ orderResult.fullName?.toUpperCase() }}</p>
              <p class="text-dark mb-0">{{ orderResult.phoneNumber }}</p>
              <p class="text-dark small italic">{{ orderResult.shippingAddress }}</p>
            </div>
          </div>

          <div class="divider-dashed mb-4"></div>

          <div class="invoice-items mb-4">
            <div v-for="item in orderResult.items" :key="item.foodItemId" class="d-flex justify-content-between mb-2">
              <div class="font-sans">
                <span class="fw-bold">{{ item.quantity }}x</span> {{ item.foodName }}
              </div>
              <div class="font-sans fw-bold">
                {{ (item.price * item.quantity)?.toLocaleString() }}₫
              </div>
            </div>
          </div>

          <div class="divider-dashed mb-4"></div>

          <div class="d-flex justify-content-between align-items-center mb-2">
            <span class="font-sans fw-bold">TỔNG CỘNG:</span>
            <span class="font-chunk fs-4 text-orange">
              {{ (orderResult.totalAmount ?? 0).toLocaleString() }}₫
            </span>
          </div>

          <div class="text-center mt-5">
            <p class="font-sans small fw-bold mb-1">TRẠNG THÁI: {{ orderResult.status?.toUpperCase() }}</p>
            <p class="font-sans x-small text-muted">Cảm ơn quý khách đã ủng hộ HDPL FOOD!</p>
            <div class="qr-placeholder mx-auto mt-3">
              <i class="bi bi-qr-code fs-1"></i>
            </div>
          </div>
          
          <div class="zigzag-bottom"></div>
        </div>

        <div v-if="error" class="alert alert-danger border-2 border-danger font-sans fw-bold text-center rounded-4">
          {{ error }}
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { useRoute } from 'vue-router';
import api from '../stores/api';

const orderCode = ref('');
const orderResult = ref(null);
const loading = ref(false);
const error = ref(null);

const trackOrder = async () => {
  if (!orderCode.value) return;
  
  loading.value = true;
  error.value = null;
  orderResult.value = null;

  try {
    // Gọi API đã chuẩn hóa mã hóa đơn
    const res = await api.get(`/Orders/Track/${orderCode.value.trim()}`);
    orderResult.value = res.data;
  } catch (err) {
    error.value = "Không tìm thấy mã hóa đơn này. Cậu kiểm tra lại nhé!";
    console.error(err);
  } finally {
    loading.value = false;
  }
};

onMounted(() => {
  const route = useRoute();
  if (route.params.code) {
    orderCode.value = route.params.code;
    trackOrder();
  }
});
</script>

<style scoped>
.invoice-paper {
  background: #fff;
  border: 2px solid #1a1a1a;
  border-radius: 4px; /* Hóa đơn giấy không nên quá bo góc */
}

/* Hiệu ứng đường kẻ đứt đoạn giống hóa đơn thật */
.divider-dashed {
  border-top: 2px dashed #ddd;
}

.font-chunk { font-family: 'Rowdies', cursive; }
.font-sans { font-family: 'Be Vietnam Pro', sans-serif; }

/* Tạo cảm giác giấy bị xé ở đầu và cuối */
.zigzag-top, .zigzag-bottom {
  position: absolute;
  left: 0;
  width: 100%;
  height: 10px;
  background-image: linear-gradient(135deg, transparent 75%, #f8f9fa 75%),
                    linear-gradient(225deg, transparent 75%, #f8f9fa 75%);
  background-size: 15px 15px;
}
.zigzag-top { top: -1px; transform: rotate(180deg); }
.zigzag-bottom { bottom: -1px; }

.text-orange { color: #FF5E00; }
.qr-placeholder {
  width: 80px;
  height: 80px;
  border: 1px solid #eee;
  display: flex;
  align-items: center;
  justify-content: center;
  opacity: 0.5;
}

.italic { font-style: italic; font-size: 0.85rem; }
</style>