<template>
  <div class="juicy-wrapper">
    <div class="container pt-4 mb-4">
      <div class="bento-card bg-cream p-5 text-center border-2 border-dark border position-relative overflow-hidden">
        <div class="position-relative z-index-2">
          <h1 class="display-4 font-chunk text-dark mb-2">GIỎ HÀNG 🛒</h1>
          <p class="font-sans fw-bold text-muted fs-5 mb-0">Kiểm tra lại "bụng đói" trước khi chốt đơn nhé!</p>
        </div>
        <div class="circle-decor bg-white opacity-50" style="width: 200px; height: 200px; top: -50px; left: -50px;"></div>
        <div class="circle-decor bg-orange opacity-10" style="width: 300px; height: 300px; bottom: -100px; right: -50px;"></div>
      </div>
    </div>

    <div class="container pb-5">
      <div v-if="cartStore.items.length === 0" class="bento-card bg-white p-5 text-center border-2 border-dark border shadow-sm">
        <div class="bg-light rounded-circle d-inline-flex p-4 mb-4 border border-2 border-light">
          <span class="display-1">🤷‍♂️</span>
        </div>
        <h3 class="font-chunk text-dark">GIỎ HÀNG TRỐNG TRƠN!</h3>
        <p class="font-sans text-muted fw-bold mb-4">Bụng đói cồn cào mà chưa chọn món nào sao?</p>
        <router-link to="/" class="btn-pill-orange text-decoration-none">
          <i class="bi bi-arrow-left me-2"></i> QUAY LẠI MENU
        </router-link>
      </div>

      <div v-else class="row g-4">
        <div class="col-lg-8">
          <div class="d-flex flex-column gap-3">
            <div v-for="(item, index) in cartStore.items" :key="index" 
                 class="bento-card bg-white p-3 border-2 border-dark border d-flex align-items-center flex-wrap flex-md-nowrap gap-3 position-relative shadow-sm">
              
              <div class="img-thumb rounded-4 border border-dark d-flex align-items-center justify-content-center flex-shrink-0"
                   :class="item.foodItemId ? 'bg-cream' : 'bg-lime'">
                <i v-if="item.foodItemId" class="bi bi-egg-fried fs-1 text-orange"></i>
                <i v-else class="bi bi-box-seam-fill fs-1 text-dark"></i>
              </div>

              <div class="flex-grow-1">
                <div class="d-flex align-items-center gap-2 mb-1">
                  <span class="badge border border-dark text-dark font-sans fw-bold"
                        :class="item.foodItemId ? 'bg-light' : 'bg-warning text-dark'">
                    {{ item.foodItemId ? 'Món lẻ' : 'Combo' }}
                  </span>
                </div>
                <h5 class="font-chunk text-dark mb-1">{{ item.name }}</h5>
                <div class="unit-price text-muted font-sans fw-bold small">
                  Đơn giá: {{ formatVn(item.price) }}
                </div>
              </div>

              <div class="d-flex align-items-center gap-4 ms-auto w-100 w-md-auto justify-content-between justify-content-md-end">
                <div class="quantity-control d-flex align-items-center border-2 border-dark border rounded-pill bg-light p-1">
                  <button type="button" class="btn-qty" @click="cartStore.updateQuantity(index, -1)"><i class="bi bi-dash"></i></button>
                  <input type="number" class="form-control border-0 bg-transparent text-center fw-bold cart-qty p-0 font-sans" 
                         style="width: 40px;" :value="item.quantity" readonly />
                  <button type="button" class="btn-qty" @click="cartStore.updateQuantity(index, 1)"><i class="bi bi-plus"></i></button>
                </div>

                <div class="text-end" style="min-width: 110px;">
                  <h5 class="font-chunk text-orange mb-0">{{ formatVn(item.price * item.quantity) }}</h5>
                </div>

                <button @click="removeItem(index)" class="btn-delete text-danger border-0">
                  <i class="bi bi-trash3-fill fs-5"></i>
                </button>
              </div>
            </div>
          </div>
          
          <div class="mt-4">
            <router-link to="/" class="btn-pill-white border-2 border-dark text-dark text-decoration-none shadow-sm">
              <i class="bi bi-arrow-left me-2"></i> MUA THÊM MÓN KHÁC
            </router-link>
          </div>
        </div>

        <div class="col-lg-4">
          <div class="sticky-top" style="top: 130px;"> <div class="bento-card bg-white border-2 border-dark border p-4 shadow-sm">
              <h4 class="font-chunk text-dark mb-4 border-bottom border-2 border-dark pb-3">TÓM TẮT ĐƠN HÀNG</h4>
              
              <div class="d-flex justify-content-between mb-3 font-sans fw-bold text-muted">
                <span>Tạm tính:</span>
                <span>{{ formatVn(cartStore.totalAmount ?? 0) }}</span>
              </div>

              <div class="d-flex justify-content-between mb-4 font-sans fw-bold text-success">
                <span>Phí giao hàng:</span>
                <span>MIỄN PHÍ</span>
              </div>

              <div class="d-flex justify-content-between align-items-center mb-4 pt-3 border-top border-2 border-dashed border-secondary">
                <span class="font-chunk text-dark fs-5">TỔNG CỘNG</span>
                <span class="font-chunk text-orange fs-3">{{ formatVn(cartStore.totalAmount ?? 0) }}</span>
              </div>

              <button @click="handleCheckout" class="btn-pill-lime w-100 py-3 fs-5 shadow-sm text-dark border-2 border-dark fw-bold">
                THANH TOÁN NGAY <i class="bi bi-arrow-right-short fs-4 align-middle"></i>
              </button>
            </div>
            
            <div class="mt-3 text-center">
              <span class="badge bg-cream text-dark border border-dark rounded-pill px-3 py-2 font-sans fw-bold shadow-sm">
                <i class="bi bi-shield-check text-success"></i> Freeship 100% cho đơn hàng
              </span>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { useCartStore } from '../stores/cart';
import { useAuthStore } from '../stores/auth';
import { useRouter } from 'vue-router';

const cartStore = useCartStore();
const authStore = useAuthStore();
const router = useRouter();

const formatVn = (n) => {
  return n.toLocaleString("vi-VN") + "₫";
};

const removeItem = (index) => {
  if (confirm('Xóa món này khỏi giỏ hàng?')) {
    cartStore.removeItem(index);
  }
};

const handleCheckout = () => {
  // Cậu có thể thêm logic kiểm tra ở đây
  // Ví dụ: if (cartStore.items.length === 0) { alert('Giỏ hàng trống!'); return; }
  
  router.push('/checkout'); // Chuyển hướng sang trang có path là /checkout
};
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Be+Vietnam+Pro:wght@400;600;700;800;900&family=Rowdies:wght@300;400;700&display=swap');

.juicy-wrapper { background-color: #FAFAFA; min-height: 100vh; font-family: 'Be Vietnam Pro', sans-serif; }
.font-chunk { font-family: 'Rowdies', cursive; letter-spacing: 0.5px; }
.font-sans { font-family: 'Be Vietnam Pro', sans-serif; }

.bg-cream { background-color: #FFF5E1 !important; }
.bg-lime { background-color: #CCFF00 !important; }
.bg-orange { background-color: #FF5E00 !important; }
.text-orange { color: #FF5E00 !important; }

.bento-card { border-radius: 20px; transition: transform 0.2s; }
.img-thumb { width: 80px; height: 80px; border: 2px solid #1A1A1A; }

.btn-qty {
  width: 32px; height: 32px;
  border-radius: 50%; border: none;
  background: white; color: #1A1A1A;
  display: flex; align-items: center; justify-content: center;
  transition: 0.2s; cursor: pointer;
  border: 1px solid #1A1A1A;
}
.btn-qty:hover { background-color: #1A1A1A; color: white; }

input[type=number]::-webkit-inner-spin-button { -webkit-appearance: none; }

.btn-pill-orange {
  background: #FF5E00; color: white;
  padding: 12px 30px; border-radius: 50px; font-weight: 800;
  display: inline-block; transition: 0.2s; border: none;
}
.btn-pill-orange:hover { transform: scale(1.05); }

.btn-pill-white {
  background: white; color: #1A1A1A;
  padding: 12px 30px; border-radius: 50px; font-weight: 800;
}

.btn-pill-lime {
  background: #CCFF00; color: #1A1A1A;
  border-radius: 50px; font-weight: 800; border: 2px solid #1A1A1A;
}

.btn-delete {
  width: 40px; height: 40px; border-radius: 50%;
  display: flex; align-items: center; justify-content: center;
  transition: 0.2s; background: #FFF5F5;
}
.btn-delete:hover { background-color: #dc3545; color: white !important; }

.circle-decor { position: absolute; border-radius: 50%; pointer-events: none; }
.z-index-2 { z-index: 2; }
</style>