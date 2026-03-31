<template>
  <div class="juicy-wrapper">
    
    <div class="container pt-4 mb-5">
      <div class="bento-card bg-orange position-relative overflow-hidden shadow-lg" style="min-height: 350px;">
        <div class="row align-items-center h-100 position-relative z-index-2 p-5">
          
          <div class="col-md-7 text-white">
            <span class="badge bg-white text-orange fw-black px-3 py-2 rounded-pill mb-3 font-sans shadow-sm">
              TIẾT KIỆM TỚI 30% 💰
            </span>
            <h1 class="font-chunk display-4 mb-2 lh-1 text-white text-uppercase">
              Combo <br> Siêu Hời
            </h1>
            <p class="font-sans fw-bold mb-4 fs-5 opacity-90">
              Mua theo set - Ăn ngon hơn - Giá rẻ hơn.<br>Chốt đơn ngay kẻo lỡ!
            </p>
            <a href="#combo-list" class="btn-pill-white text-decoration-none">
              XEM COMBO NGAY 👇
            </a>
          </div>

          <div class="col-md-5 h-100 position-relative d-none d-md-block">
            <img :src="selectedHeroImage" class="banner-hero-img position-absolute shadow-lg" alt="Combo Banner">
                 
            <div class="position-absolute top-0 end-0 p-4" style="z-index: 5;">
              <div class="sticker-circle bg-lime border-2 border-dark text-dark font-chunk shadow-sm p-3 text-center rotate-n3">
                <span class="d-block font-sans fs-6 fw-bold">BEST</span>
                SELLER
              </div>
            </div>
          </div>
        </div>
        
        <div class="circle-decor bg-white opacity-10" style="width: 400px; height: 400px; top: -100px; right: -50px;"></div>
      </div>
    </div>

    <div class="container pb-5" id="combo-list">
      
      <div v-if="loading" class="text-center py-5">
        <div class="spinner-border text-orange" role="status"></div>
        <p class="mt-2 font-sans fw-bold text-muted">Đang tải danh sách combo...</p>
      </div>

      <div v-else-if="combos.length === 0" class="text-center py-5">
        <div class="bg-light rounded-circle d-inline-flex p-4 mb-3">
          <i class="bi bi-inbox-fill display-4 text-muted opacity-50"></i>
        </div>
        <h5 class="font-chunk text-dark">Chưa có Combo nào</h5>
        <p class="font-sans text-muted fw-bold">Vui lòng quay lại sau nhé!</p>
      </div>

      <div v-else class="row g-4">
        <div v-for="combo in combos" :key="combo.comboId" class="col-lg-3 col-md-4 col-sm-6">
          <div class="food-card h-100 bg-white p-3 d-flex flex-column position-relative group-hover shadow-sm">
            
            <router-link :to="`/combo/${combo.comboId}`" class="text-decoration-none text-dark d-flex flex-column flex-grow-1">
              <div class="img-box rounded-4 bg-light mb-3 position-relative d-flex align-items-center justify-content-center">
                <img :src="getImageUrl(combo.imageUrl)" class="img-fluid food-img transition-transform" :alt="combo.name">
                
                <span class="badge bg-danger text-white shadow-sm position-absolute top-0 start-0 m-3 fw-bold font-sans rounded-pill px-3 py-1">
                  HOT 🔥
                </span>
              </div>

              <h5 class="font-chunk text-dark mb-1 text-truncate" :title="combo.name">{{ combo.name }}</h5>
              
              <p class="small text-muted fw-bold mb-3 flex-grow-1 font-sans lh-sm" style="display: -webkit-box; -webkit-line-clamp: 2; -webkit-box-orient: vertical; overflow: hidden;">
                {{ combo.description || "Combo tiết kiệm siêu hời." }}
              </p>
            </router-link>

            <div class="mt-auto d-flex justify-content-between align-items-center pt-2">
              <h4 class="font-chunk text-orange m-0">{{ formatPrice(combo.price) }}</h4>
              
              <button @click="addToCart(combo)" class="btn-add-circle bg-dark text-white shadow-lg">
                <i class="bi bi-plus-lg"></i>
              </button>
            </div>
            
          </div>
        </div>
      </div>
    </div>

    <div class="toast-container position-fixed bottom-0 end-0 p-3 z-index-fix">
      <div id="comboCartToast" class="toast align-items-center text-white bg-dark border-0 shadow-lg rounded-4" role="alert">
        <div class="d-flex p-2 align-items-center">
          <span class="fs-2 me-3">😋</span>
          <div>
            <div class="toast-body fw-bold font-sans fs-6">Đã thêm vào giỏ!</div>
          </div>
          <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
        </div>
      </div>
    </div>

  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import api from '../stores/api'; // Đảm bảo đường dẫn này khớp với project của cậu
import { useCartStore } from '../stores/cart';
import * as bootstrap from 'bootstrap';

// --- STATE ---
const cartStore = useCartStore();
const combos = ref([]);
const loading = ref(true);
const selectedHeroImage = ref('');

// Danh sách ảnh Banner để Random
const heroImages = [
  "https://images.unsplash.com/photo-1594212699903-ec8a3eca50f5?auto=format&fit=crop&w=800&q=80", 
  "https://images.unsplash.com/photo-1513104890138-7c749659a591?auto=format&fit=crop&w=800&q=80", 
  "https://images.unsplash.com/photo-1626082927389-6cd097cdc6ec?auto=format&fit=crop&w=800&q=80", 
  "https://images.unsplash.com/photo-1561758033-d89a9ad46330?auto=format&fit=crop&w=800&q=80"  
];

// --- LOGIC ---

// Format giá tiền
const formatPrice = (p) => {
  if (!p) return '0₫';
  return p.toLocaleString() + '₫';
};

// Xử lý link ảnh
const getImageUrl = (url) => {
  if (!url) return 'https://via.placeholder.com/300?text=No+Image';
  if (url.startsWith('http')) return url;
  if (url.includes('/images/')) return url.startsWith('/') ? `http://localhost:5266${url}` : `http://localhost:5266/${url}`;
  return url.startsWith('/') ? `http://localhost:5266/images${url}` : `http://localhost:5266/images/${url}`;
};

// Gọi API lấy danh sách Combo
const fetchCombos = async () => {
  try {
    loading.value = true;
    // GIẢ ĐỊNH API LÀ: /Combos. Cậu nhớ check lại Swagger xem đúng tên API không nhé.
    const res = await api.get('/Combos'); 
    combos.value = res.data;
  } catch (error) {
    console.error("Lỗi khi tải dữ liệu Combo:", error);
  } finally {
    loading.value = false;
  }
};

// Thêm vào giỏ hàng
const addToCart = (combo) => {
  cartStore.addToCart(combo); 
  
  const toastEl = document.getElementById('comboCartToast');
  if (toastEl) {
    const toast = new bootstrap.Toast(toastEl);
    toast.show();
  }
};

// Chạy khi mở trang
onMounted(() => {
  // Random ảnh Hero
  selectedHeroImage.value = heroImages[Math.floor(Math.random() * heroImages.length)];
  
  // Tải dữ liệu
  fetchCombos();
});
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Nunito:wght@400;600;700;800;900&family=Outfit:wght@400;500;700;900&display=swap');
@import url('https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css');

/* --- CSS RIÊNG CHO TRANG COMBO --- */
:root {
  --color-orange: #FF5E00;
  --color-cream: #FFF5E1;
  --color-lime: #CCFF00;
  --color-dark: #1A1A1A;
  --border-radius: 24px;
}

/* 1. Font Fix */
.font-chunk { 
  font-family: 'Nunito', sans-serif; 
  font-weight: 900; 
  letter-spacing: -0.5px;
}
.font-sans { font-family: 'Outfit', sans-serif; }
.fw-black { font-weight: 900; }

.z-index-fix { z-index: 9999 !important; }

/* 2. Banner Image Style */
.bg-orange { background-color: #FF5E00 !important; }
.bg-lime { background-color: #CCFF00 !important; }
.text-orange { color: #FF5E00 !important; }

.banner-hero-img {
  height: 350px; width: 350px; 
  object-fit: cover;
  bottom: -30px; right: 20px;
  border: 4px solid #000; 
  border-radius: 50%; 
  z-index: 3;
  transform: rotate(-10deg);
  transition: transform 0.3s;
  background-color: #fff;
}
.bento-card:hover .banner-hero-img { transform: rotate(0deg) scale(1.05); }

.sticker-circle {
  width: 100px; height: 100px; 
  display: flex; flex-direction: column; justify-content: center;
  border-radius: 50%;
}

/* 3. Cards & Colors */
.bento-card { border-radius: 24px; box-shadow: 0 10px 30px -10px rgba(255, 94, 0, 0.2); }

.food-card { border-radius: 24px; border: 1px solid #EEE; transition: 0.3s; }
.food-card:hover { border-color: #FF5E00; box-shadow: 0 10px 30px rgba(0,0,0,0.05); transform: translateY(-5px); }
  
.img-box { height: 200px; overflow: hidden; }
.food-img { height: 90%; object-fit: contain; transition: 0.4s; }
.food-card:hover .food-img { transform: scale(1.1); }

/* 4. Buttons */
.btn-pill-white {
  background: white; color: #FF5E00; padding: 12px 30px; border-radius: 50px;
  font-weight: 800; text-decoration: none; display: inline-block; font-family: 'Outfit', sans-serif;
  box-shadow: 0 5px 15px rgba(0,0,0,0.1); position: relative; z-index: 5;
}
.btn-pill-white:hover { transform: scale(1.05); color: #FF5E00; }
  
.btn-add-circle { width: 45px; height: 45px; border-radius: 50%; border: none; display: flex; align-items: center; justify-content: center; transition: 0.2s; cursor: pointer; }
.btn-add-circle:hover { background-color: #FF5E00 !important; transform: rotate(90deg); }

/* Utility */
.circle-decor { position: absolute; border-radius: 50%; pointer-events: none; }
.rotate-n3 { transform: rotate(-3deg); }
</style>