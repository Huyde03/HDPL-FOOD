<template>
  <div class="juicy-wrapper pb-5">
    <div class="toast-container position-fixed bottom-0 end-0 p-3" style="z-index: 5000">
      <div id="comboDetailToast" class="toast align-items-center text-white bg-dark border-0 shadow-lg rounded-4" role="alert">
        <div class="d-flex p-2 align-items-center">
          <span class="fs-2 me-3">😋</span>
          <div class="toast-body fw-bold font-sans fs-6">Đã thêm {{ combo?.name }} vào giỏ!</div>
          <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
        </div>
      </div>
    </div>

    <div class="container pt-4 mb-5">
      <div v-if="loading" class="text-center py-5">
        <div class="spinner-border text-orange" role="status"></div>
        <p class="mt-2 font-sans fw-bold text-muted">Đang bày biện món ăn...</p>
      </div>

      <div v-else-if="!combo" class="text-center py-5">
        <h2 class="font-chunk text-dark">Lỗi rồi! 😥</h2>
        <p class="font-sans text-muted">Không tìm thấy combo này.</p>
        <router-link to="/combo" class="btn-action-lg bg-orange text-white mt-3">Quay lại danh sách</router-link>
      </div>

      <div v-else>
        <nav aria-label="breadcrumb" class="mb-4">
          <ol class="breadcrumb font-sans fw-bold">
            <li class="breadcrumb-item"><router-link to="/" class="text-muted text-decoration-none">Trang chủ</router-link></li>
            <li class="breadcrumb-item"><router-link to="/combo" class="text-muted text-decoration-none">Combo</router-link></li>
            <li class="breadcrumb-item active text-orange" aria-current="page">{{ combo.name }}</li>
          </ol>
        </nav>

        <div class="bento-card bg-white p-4 p-lg-5 position-relative border-2 border-dark border shadow-sm overflow-hidden">
          <div class="row g-5 align-items-center">
            
            <div class="col-lg-6">
              <div class="img-container bg-cream rounded-4 d-flex align-items-center justify-content-center position-relative p-5">
                <img v-if="combo.imageUrl" :src="getImageUrl(combo.imageUrl)" 
                     class="img-fluid food-main-img filter-shadow" :alt="combo.name">
                
                <div v-else class="text-center text-muted py-5 opacity-50">
                  <i class="bi bi-image fs-1"></i>
                  <p class="font-sans fw-bold">Đang cập nhật ảnh</p>
                </div>

                <div class="position-absolute top-0 start-0 m-4">
                  <span class="badge bg-danger text-white border-2 border-white border rounded-pill px-3 py-2 font-chunk shadow-sm">
                    HOT DEAL 🔥
                  </span>
                </div>
              </div>
            </div>

            <div class="col-lg-6">
              <div class="d-flex flex-column h-100">
                <div class="mb-2">
                  <span class="badge bg-lime text-dark border border-dark rounded-pill px-3 py-2 font-sans fw-black text-uppercase">
                    TIẾT KIỆM HƠN
                  </span>
                </div>

                <h1 class="display-4 font-chunk text-dark mb-3 lh-1">{{ combo.name }}</h1>

                <div class="d-flex align-items-center mb-4">
                  <h2 class="text-orange font-chunk mb-0 me-3 display-5">{{ combo.price?.toLocaleString() }}₫</h2>
                  <span class="font-sans fw-bold text-success bg-success-subtle px-3 py-1 rounded-pill small">
                    ● Còn hàng
                  </span>
                </div>

                <div class="description-box mb-4">
                  <p class="font-sans text-muted lh-base fs-5">
                    {{ combo.description || "Combo tuyệt hảo dành cho bạn bè và gia đình. Ăn ngon, giá hời!" }}
                  </p>
                </div>

                <div class="mb-4 bg-light rounded-4 p-3 border border-light">
                <h6 class="font-chunk text-dark mb-3 text-uppercase small">COMBO BAO GỒM:</h6>
                <div class="d-flex flex-column gap-2">
                    
                    <div v-for="item in combo.items" :key="item.foodItemId" 
                        class="d-flex align-items-center bg-white p-2 rounded-3 shadow-sm border border-light">
                    
                    <div class="bg-cream rounded-circle d-flex align-items-center justify-content-center me-3" style="width: 40px; height: 40px;">
                        <i class="bi bi-check-lg text-orange fw-bold"></i>
                    </div>

                    <div class="flex-grow-1">
                        <span class="font-sans fw-bold text-dark">{{ item.foodName }}</span>
                    </div>

                    <span class="badge bg-dark text-white rounded-pill px-3 py-1 font-sans">
                        x {{ item.quantity }}
                    </span>

                    </div>

                </div>
            </div>
                <div class="mt-auto d-flex gap-3 flex-column flex-sm-row pt-3">
                  <button @click="addToCart(combo)"
                          class="btn-action-lg bg-orange text-white flex-grow-1 shadow-sm border-0">
                    <i class="bi bi-bag-plus-fill me-2"></i> THÊM COMBO
                  </button>
                  <router-link to="/combo" class="btn-action-lg bg-white text-dark border-2 border-dark">
                    XEM COMBO KHÁC
                  </router-link>
                </div>

              </div>
            </div>

          </div>
        </div>
      </div>

    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { useRoute } from 'vue-router';
import api from '../stores/api';
import { useCartStore } from '../stores/cart';
import * as bootstrap from 'bootstrap';

// --- STATE ---
const route = useRoute();
const cartStore = useCartStore();
const combo = ref(null);
const loading = ref(true);

// --- LOGIC ---

// Xử lý hiển thị đường dẫn ảnh
const getImageUrl = (url) => {
  if (!url) return 'https://via.placeholder.com/400?text=No+Image';
  if (url.startsWith('http')) return url;
  if (url.includes('/images/')) return url.startsWith('/') ? `http://localhost:5266${url}` : `http://localhost:5266/${url}`;
  return url.startsWith('/') ? `http://localhost:5266/images${url}` : `http://localhost:5266/images/${url}`;
};

// Gọi API lấy chi tiết combo
const fetchComboDetail = async () => {
  try {
    loading.value = true;
    const comboId = route.params.id; // Lấy ID từ URL
    
    // Lưu ý: Backend cần .Include(c => c.ComboItems).ThenInclude(ci => ci.FoodItem)
    const res = await api.get(`/Combos/${comboId}`);
    combo.value = res.data;
    
    // Đổi tiêu đề trang
    document.title = `${combo.value.name} - HDPL FOOD`;
  } catch (error) {
    console.error("Lỗi khi tải combo:", error);
  } finally {
    loading.value = false;
  }
};

// Thêm vào giỏ hàng
const addToCart = (item) => {
  cartStore.addToCart(item);
  const toastEl = document.getElementById('comboDetailToast');
  if (toastEl) {
    const toast = new bootstrap.Toast(toastEl);
    toast.show();
    
    // Animation nhẹ cho ảnh khi thêm vào giỏ
    const mainImg = document.querySelector('.food-main-img');
    if(mainImg) {
        mainImg.animate([
            { transform: 'scale(1) rotate(0deg)' },
            { transform: 'scale(1.1) rotate(5deg)' },
            { transform: 'scale(1) rotate(0deg)' }
        ], { duration: 300 });
    }
  }
};

onMounted(() => {
  fetchComboDetail();
});
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Outfit:wght@400;500;700;900&family=Rowdies:wght@300;400;700&display=swap');

.juicy-wrapper { 
  background-color: #FAFAFA; 
}

/* Fonts */
.font-chunk { font-family: 'Rowdies', cursive; font-weight: 700; letter-spacing: -0.5px; }
.font-sans { font-family: 'Outfit', sans-serif; }
.fw-black { font-weight: 900; }

/* Colors */
.bg-cream { background-color: #FFF5E1 !important; }
.bg-lime { background-color: #CCFF00 !important; }
.text-orange { color: #FF5E00 !important; }
.bg-orange { background-color: #FF5E00 !important; }

/* Bento Details */
.bento-card { border-radius: 24px; }
.img-container { min-height: 400px; }
.food-main-img { 
    max-height: 380px; width: auto; 
    filter: drop-shadow(0 20px 30px rgba(0,0,0,0.15));
    transition: transform 0.4s cubic-bezier(0.175, 0.885, 0.32, 1.275);
}
.food-main-img:hover { transform: scale(1.05) rotate(-2deg); }

/* Buttons */
.btn-action-lg {
    display: inline-flex; align-items: center; justify-content: center;
    padding: 15px 30px; border-radius: 50px;
    font-family: 'Outfit', sans-serif; font-weight: 800; text-transform: uppercase;
    text-decoration: none; transition: all 0.2s;
    border: 2px solid transparent; cursor: pointer;
}
.btn-action-lg:hover { transform: scale(1.03); opacity: 0.95; }
</style>