<template>
  <div class="juicy-wrapper pb-5">
    <div class="container pt-5">
      <div class="d-flex align-items-end justify-content-between mb-4 border-bottom border-2 border-dark pb-3">
        <div>
          <span class="badge bg-white text-dark border-2 border-dark border rounded-pill px-3 py-1 font-sans fw-bold mb-2 shadow-sm">
            📦 MY ORDERS
          </span>
          <h1 class="font-chunk text-dark lh-1 m-0 uppercase">LỊCH SỬ ĐƠN HÀNG</h1>
        </div>
        <div class="d-none d-md-block">
          <router-link to="/food" class="btn-pill-lime text-dark text-decoration-none border-2 border-dark">
            <i class="bi bi-cart-plus-fill me-2"></i> ĐẶT MÓN MỚI
          </router-link>
        </div>
      </div>

      <div v-if="loading" class="text-center py-5">
        <div class="spinner-border text-orange" role="status"></div>
        <p class="font-sans fw-bold mt-2">Đang lấy lịch sử món ngon...</p>
      </div>

      <div v-else-if="orders.length === 0" class="bento-card bg-white p-5 text-center border-2 border-dark border shadow-lg position-relative overflow-hidden">
        <div class="circle-decor bg-cream opacity-50" style="width: 200px; height: 200px; top: -50px; left: -50px;"></div>
        <div class="bg-light rounded-circle d-inline-flex p-4 mb-4 border-2 border-dark border border-dashed">
          <span class="display-1">🍽️</span>
        </div>
        <h3 class="font-chunk text-dark">CHƯA CÓ ĐƠN HÀNG NÀO!</h3>
        <p class="font-sans text-muted fw-bold mb-4">Bụng đói cồn cào mà chưa chọn món nào sao?</p>
        <router-link to="/food" class="btn-pill-orange text-decoration-none border-2 border-dark">
          ĐẶT MÓN NGAY 🚀
        </router-link>
      </div>

      <div v-else class="row g-4">
        <div v-for="order in orders" :key="order.orderId" class="col-md-6 col-lg-4">
          <div class="bento-card bg-white p-0 border-2 border-dark border h-100 d-flex flex-column hover-lift shadow-sm position-relative overflow-hidden">
            
            <div class="p-3 d-flex justify-content-between align-items-center bg-light border-bottom border-2 border-dark">
              <span class="font-chunk text-dark">#{{ order.orderCode || order.orderId }}</span>
              <span class="font-sans fw-bold text-muted small">{{ formatDate(order.orderDate) }}</span>
            </div>

            <div class="p-3 flex-grow-1">
              <div class="mb-3">
                <span :class="['badge', getStatusClass(order.status), 'border border-dark rounded-pill px-3 py-1 font-sans fw-bold']">
                  {{ getStatusText(order.status) }}
                </span>
              </div>

              <div class="font-sans fw-bold text-dark mb-3" style="min-height: 40px;">
                {{ getItemSummary(order.items) }}
              </div>

              <div class="d-flex justify-content-between align-items-end mt-auto pt-3 border-top border-dark border-dashed">
                <span class="text-muted small fw-bold font-sans">TỔNG CỘNG</span>
                <span class="font-chunk text-orange fs-4 lh-1">{{ (order.totalAmount ?? 0).toLocaleString() }}₫</span>
              </div>
            </div>

            <div class="p-2 bg-cream border-top border-2 border-dark text-center">
              <router-link :to="`/track/${order.orderCode}`" class="btn btn-sm w-100 fw-bold font-sans text-dark hover-underline">
                XEM CHI TIẾT <i class="bi bi-arrow-right"></i>
              </router-link>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { useAuthStore } from '../stores/auth';
import api from '../stores/api';

const authStore = useAuthStore();
const orders = ref([]);
const loading = ref(true);

// 1. Lấy dữ liệu từ Backend C#
const fetchHistory = async () => {
  try {
    if (!authStore.user) return;
    const res = await api.get(`/Orders/History/${authStore.user.id}`);
    orders.value = res.data;
  } catch (err) {
    console.error("Lỗi khi tải lịch sử:", err);
  } finally {
    loading.value = false;
  }
};

// 2. Logic hiển thị trạng thái
const getStatusClass = (status) => {
  const map = {
    'Pending': 'bg-warning text-dark',
    'Processing': 'bg-info text-white',
    'Completed': 'bg-success text-white',
    'Cancelled': 'bg-danger text-white'
  };
  return map[status] || 'bg-secondary text-white';
};

const getStatusText = (status) => {
  const map = {
    'Pending': 'Đang chờ ⏳',
    'Processing': 'Đang làm món 🍳',
    'Completed': 'Đã giao ✅',
    'Cancelled': 'Đã hủy ❌'
  };
  return map[status] || 'Không xác định';
};

// 3. Tóm tắt danh sách món
const getItemSummary = (items) => {
  if (!items || items.length === 0) return "Chi tiết đơn hàng";
  const names = items.slice(0, 2).map(i => i.foodName);
  let summary = names.join(", ");
  if (items.length > 2) summary += `... (+${items.length - 2} món)`;
  return summary;
};

const formatDate = (dateStr) => {
  return new Date(dateStr).toLocaleDateString('vi-VN');
};

onMounted(fetchHistory);
</script>

<style scoped>
.font-chunk { font-family: 'Rowdies', cursive; }
.font-sans { font-family: 'Outfit', sans-serif; }
.bg-cream { background-color: #FFF5E1 !important; }
.text-orange { color: #FF5E00 !important; }

.bento-card { border-radius: 20px; transition: 0.2s; }
.hover-lift:hover { transform: translateY(-5px); box-shadow: 8px 8px 0px #000 !important; }

.btn-pill-lime {
  background: #CCFF00; padding: 10px 25px; border-radius: 50px;
  font-weight: 800; display: inline-block; transition: 0.2s;
}
.btn-pill-lime:hover { transform: translate(-2px, -2px); box-shadow: 4px 4px 0px #000; }

.btn-pill-orange {
  background: #FF5E00; color: white; padding: 12px 30px; border-radius: 50px;
  font-weight: 800; display: inline-block; transition: 0.2s;
}
.hover-underline:hover { text-decoration: underline !important; color: #FF5E00 !important; }

.circle-decor { position: absolute; border-radius: 50%; pointer-events: none; }
</style>