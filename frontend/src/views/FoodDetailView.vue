<template>
  <div class="juicy-wrapper pb-5">
    <div class="container pt-4 mb-5">
      
      <div v-if="loading" class="text-center py-5">
        <div class="spinner-border text-orange" role="status"></div>
        <p class="mt-2 font-sans text-muted">Đang chuẩn bị món ăn...</p>
      </div>

      <div v-else-if="!food" class="text-center py-5">
        <h2 class="font-chunk text-dark">Ôi không! 😥</h2>
        <p class="font-sans text-muted">Không tìm thấy món ăn này.</p>
        <router-link to="/" class="btn-action-lg bg-orange text-white mt-3">Quay lại Thực đơn</router-link>
      </div>

      <div v-else>
        <nav aria-label="breadcrumb" class="mb-4">
          <ol class="breadcrumb font-sans fw-bold">
            <li class="breadcrumb-item">
              <router-link to="/" class="text-muted text-decoration-none">Trang chủ</router-link>
            </li>
            <li class="breadcrumb-item">
                <router-link to="/food" class="text-muted text-decoration-none">Thực đơn</router-link>
            </li>
            <li class="breadcrumb-item active text-orange" aria-current="page">{{ food.name }}</li>
          </ol>
        </nav>

        <div class="bento-card bg-white p-4 p-lg-5 position-relative overflow-hidden border-2 border-dark border shadow-sm">
          <div class="row g-5 align-items-center">
            
            <div class="col-lg-6">
              <div class="img-container bg-cream rounded-4 d-flex align-items-center justify-content-center position-relative p-5">
                <img :src="getImageUrl(food.imageUrl)" 
                     class="img-fluid food-main-img filter-shadow" :alt="food.name">
              </div>
            </div>

            <div class="col-lg-6">
              <div class="d-flex flex-column h-100">
                <div class="mb-2">
                  <span v-if="food.category" class="badge bg-lime text-dark border border-dark rounded-pill px-3 py-2 font-chunk text-uppercase">
                    {{ food.category.name }}
                  </span>
                </div>

                <h1 class="display-4 font-chunk text-dark mb-3 lh-1">{{ food.name }}</h1>

                <div class="d-flex align-items-center mb-4">
                  <h2 class="text-orange font-chunk mb-0 me-3 display-5">{{ food.price.toLocaleString() }}₫</h2>
                </div>

                <div class="description-box mb-4">
                  <h6 class="font-chunk text-dark mb-2 text-uppercase">MÔ TẢ:</h6>
                  <p class="font-sans text-muted lh-base fs-5">
                    {{ food.description || "Món ngon đỉnh của chóp, không thử là phí nửa đời người!" }}
                  </p>
                </div>

                <div class="mt-auto d-flex gap-3 flex-column flex-sm-row">
                  <button @click="addToCart(food)" 
                          class="btn-action-lg bg-orange text-white flex-grow-1 shadow-sm border-0">
                    <i class="bi bi-bag-plus-fill me-2"></i> THÊM VÀO GIỎ
                  </button>
                  <router-link to="/" class="btn-action-lg bg-white text-dark border-2 border-dark">
                    XEM MENU KHÁC
                  </router-link>
                </div>
              </div>
            </div>

          </div>
        </div>
      </div>

    </div>

    <div class="toast-container position-fixed bottom-0 end-0 p-3" style="z-index: 5000">
      <div id="detailCartToast" class="toast align-items-center text-white bg-dark border-0 shadow-lg rounded-4" role="alert">
        <div class="d-flex p-2 align-items-center">
          <span class="fs-2 me-3">😋</span>
          <div>
            <div class="toast-body fw-bold font-sans fs-6">Đã thêm {{ food?.name }} vào giỏ!</div>
          </div>
          <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
        </div>
      </div>
    </div>

  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { useRoute } from 'vue-router'; // Lấy ID từ URL
import api from '../stores/api'; // Đường dẫn tới axios của cậu
import { useCartStore } from '../stores/cart';
import * as bootstrap from 'bootstrap';

// --- STATE ---
const route = useRoute();
const cartStore = useCartStore();
const food = ref(null);
const loading = ref(true);

// --- LOGIC ---

// Xử lý link ảnh (giống trang chủ)
const getImageUrl = (url) => {
  if (!url) return 'https://via.placeholder.com/400?text=No+Image';
  if (url.startsWith('http')) return url;
  if (url.includes('/images/')) return url.startsWith('/') ? `http://localhost:5266${url}` : `http://localhost:5266/${url}`;
  return url.startsWith('/') ? `http://localhost:5266/images${url}` : `http://localhost:5266/images/${url}`;
};

// Gọi API lấy chi tiết món ăn
const fetchFoodDetail = async () => {
  try {
    loading.value = true;
    // Lấy ID từ URL (ví dụ: /food/5 -> id = 5)
    const foodId = route.params.id; 
    
    // Gọi API GET /api/FoodItems/{id} mà cậu đã viết ở Backend
    const res = await api.get(`/FoodItems/${foodId}`);
    food.value = res.data;
    
    // Cập nhật tiêu đề tab trình duyệt (Tùy chọn)
    document.title = `${food.value.name} - Juicy App`;
    
  } catch (error) {
    console.error("Lỗi khi tải chi tiết món ăn:", error);
  } finally {
    loading.value = false;
  }
};

// Thêm vào giỏ hàng
const addToCart = (item) => {
  cartStore.addToCart(item);
  
  const toastEl = document.getElementById('detailCartToast');
  if (toastEl) {
    const toast = new bootstrap.Toast(toastEl);
    toast.show();
  }
};

// Chạy hàm khi trang vừa load xong
onMounted(() => {
  fetchFoodDetail();
});
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Be+Vietnam+Pro:wght@400;500;600;700;900&family=Rowdies:wght@300;400;700&display=swap');
@import url('https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css');

.juicy-wrapper { 
  background-color: #FAFAFA; 
  font-family: 'Be Vietnam Pro', sans-serif; 
}

/* Fonts */
.font-chunk { font-family: 'Rowdies', cursive; letter-spacing: 0.5px; }
.font-sans { font-family: 'Be Vietnam Pro', sans-serif; }

/* Colors */
.bg-cream { background-color: #FFF5E1 !important; }
.bg-lime { background-color: #CCFF00 !important; }
.text-orange { color: #FF5E00 !important; }
.bg-orange { background-color: #FF5E00 !important; }

/* CSS Riêng cho trang Details */
.btn-action-lg {
  display: inline-flex; align-items: center; justify-content: center;
  padding: 15px 30px; border-radius: 50px;
  font-family: 'Be Vietnam Pro', sans-serif; font-weight: 800; text-transform: uppercase;
  text-decoration: none; transition: all 0.2s; border: 2px solid transparent; cursor: pointer;
}
.btn-action-lg:hover { transform: scale(1.03); opacity: 0.95; }

.bento-card { border-radius: 24px; }
.food-main-img { filter: drop-shadow(0 20px 30px rgba(0,0,0,0.15)); transition: transform 0.3s; }
.food-main-img:hover { transform: scale(1.05) rotate(5deg); }
</style>