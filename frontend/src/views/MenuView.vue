<template>
  <div class="juicy-wrapper">
    
    <div class="container pt-4 mb-5">
      <div class="hero-banner-fixed position-relative overflow-hidden shadow-lg">
        <div class="row align-items-center h-100 position-relative z-index-2 p-5">
          <div class="col-md-7 text-white">
            <span class="badge bg-white text-orange fw-black px-3 py-2 rounded-pill mb-3 font-sans shadow-sm">
              MENU HÔM NAY 🌟
            </span>
            <h1 class="font-chunk display-4 mb-2 lh-1 text-white text-uppercase">
              Thèm gì <br> gọi nấy!
            </h1>
            <p class="font-sans fw-bold mb-4 fs-5 opacity-90">
              Khám phá hàng trăm món ngon nóng hổi,<br>giao hàng tận nơi chỉ trong tích tắc.
            </p>
            <a href="#menu-list" class="btn-pill-white text-decoration-none">
              ĐẶT MÓN NGAY 🚀
            </a>
          </div>

          <div class="col-md-5 h-100 position-relative d-none d-md-block">
            <img :src="selectedHeroImage" class="banner-hero-img position-absolute" alt="Food Banner">
            <div class="position-absolute top-0 end-0 p-4" style="z-index: 5;">
              <div class="sticker-circle bg-lime border-2 border-dark text-dark font-chunk shadow-sm p-3 text-center rotate-n3">
                <span class="d-block font-sans fs-6 fw-bold">GIẢM</span>
                30%
              </div>
            </div>
          </div>
        </div>
        <div class="circle-decor bg-white opacity-10"></div>
      </div>
    </div>

    <div class="container pb-5" id="menu-list">
      <div class="row g-5">
        
        <div class="col-lg-3">
          <div class="sticky-top" style="top: 100px; z-index: 10;">
            <div class="sidebar-box bg-white border-2 border-dark p-4 rounded-4 mb-4 shadow-sm">
              <h5 class="font-chunk text-dark mb-3">TÌM KIẾM 🔍</h5>
              <div class="position-relative">
                <input v-model="searchQuery" class="form-control rounded-pill border-2 border-dark py-2 ps-3 font-sans fw-bold" placeholder="VD: Gà rán..." />
                <button class="btn btn-warning position-absolute top-0 end-0 m-1 rounded-circle p-1 d-flex align-items-center justify-content-center border-2 border-dark" style="width: 32px; height: 32px;">
                  <i class="bi bi-search text-dark small"></i>
                </button>
              </div>
            </div>

            <div class="sidebar-box bg-white border-2 border-dark p-4 rounded-4 shadow-sm">
              <h5 class="font-chunk text-dark mb-3">DANH MỤC 🍔</h5>
              <div class="d-flex flex-column gap-2">
                <button @click="selectedCategory = null" :class="['cat-link-sidebar border-0 text-start', { active: selectedCategory === null }]">
                  <span class="me-2"><i class="bi bi-grid-fill"></i></span> Tất cả
                </button>
                <button v-for="cat in categories" :key="cat.categoryId" 
                        @click="selectedCategory = cat.categoryId"
                        :class="['cat-link-sidebar border-0 text-start', { active: selectedCategory === cat.categoryId }]">
                  <span class="me-2"><i :class="['bi', getIconClass(cat.name)]"></i></span> {{ cat.name }}
                </button>
              </div>
            </div>
          </div>
        </div>

        <div class="col-lg-9">
          <div class="d-flex justify-content-between align-items-center mb-4 ps-2 border-bottom border-2 border-dark pb-2">
            <span class="font-sans fw-bold">🔥 Hiển thị {{ filteredFoods.length }} món ngon</span>
          </div>

          <div v-for="(group, catName) in groupedFoods" :key="catName" class="mb-5">
            <div class="d-flex align-items-center mb-3">
              <h3 class="font-chunk text-dark mb-0 me-3 bg-lime border-2 border-dark px-3 py-1 rounded-pill shadow-sm">
                {{ catName }}
              </h3>
              <div class="flex-grow-1 border-top border-2 border-dark opacity-25"></div>
            </div>

            <div class="row g-4">
              <div v-for="item in group" :key="item.foodItemId" class="col-md-6 col-lg-4">
                <div class="food-card h-100 bg-white p-3 d-flex flex-column position-relative group-hover shadow-sm">
                  
                  <router-link :to="`/food/${item.foodItemId}`" class="text-decoration-none text-dark">
                    <div class="img-box rounded-4 bg-light mb-3 position-relative d-flex align-items-center justify-content-center">
                      <img :src="getImageUrl(item.imageUrl)" class="img-fluid food-img transition-transform" :alt="item.name">
                    </div>

                    <h5 class="font-chunk text-dark mb-1 text-truncate" :title="item.name">{{ item.name }}</h5>
                  </router-link>
                  <p class="small text-muted fw-bold mb-3 flex-grow-1 text-truncate font-sans">
                    {{ item.description || "Ngon nhức nách 🤤" }}
                  </p>

                  <div class="mt-auto d-flex justify-content-between align-items-center">
                    <h4 class="font-chunk text-orange m-0">{{ formatPrice(item.price) }}</h4>
                    
                    <button @click.stop="addToCart(item)" class="btn-add-circle bg-dark text-white shadow-lg z-index-2">
                      <i class="bi bi-plus-lg"></i>
                    </button>
                  </div>
                  
                  </div>
              </div>
            </div>
          </div>

          <div v-if="filteredFoods.length === 0" class="text-center py-5">
            <h2 class="font-chunk text-muted opacity-50">Huhu hong tìm thấy món nào! 😭</h2>
            <button @click="resetFilters" class="btn btn-dark rounded-pill fw-bold mt-3 font-sans px-4 py-2">XEM TẤT CẢ</button>
          </div>
        </div>
      </div>
    </div>

    <div class="toast-container position-fixed bottom-0 end-0 p-3 z-index-fix">
      <div id="cartToast" class="toast align-items-center text-white bg-dark border-0 shadow-lg rounded-4" role="alert">
        <div class="d-flex p-2 align-items-center">
          <span class="fs-2 me-3">😋</span>
          <div class="toast-body fw-bold font-sans fs-6">Đã thêm vào giỏ!</div>
          <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import axios from 'axios';
import { ref, computed, onMounted } from 'vue';
import { useCartStore } from '../stores/cart';
import * as bootstrap from 'bootstrap';
const cartStore = useCartStore();

// --- STATE ---
const foods = ref([]);
const categories = ref([]);
const searchQuery = ref('');
const selectedCategory = ref(null);
const selectedHeroImage = ref('');

const heroImages = [
  "https://images.unsplash.com/photo-1568901346375-23c9450c58cd?auto=format&fit=crop&w=800&q=80",
  "https://images.unsplash.com/photo-1626082927389-6cd097cdc6ec?auto=format&fit=crop&w=800&q=80",
  "https://images.unsplash.com/photo-1513104890138-7c749659a591?auto=format&fit=crop&w=800&q=80",
  "https://images.unsplash.com/photo-1630384060421-cb20d0e0649d?auto=format&fit=crop&w=800&q=80"
];

// --- LOGIC ---

const getImageUrl = (url) => {
  if (!url) return 'https://via.placeholder.com/300?text=No+Image';
  if (url.startsWith('http')) return url;
  if (url.includes('/images/')) return url.startsWith('/') ? `http://localhost:5266${url}` : `http://localhost:5266/${url}`;
  return url.startsWith('/') ? `http://localhost:5266/images${url}` : `http://localhost:5266/images/${url}`;
};
const formatPrice = (p) => p.toLocaleString() + '₫';

const getIconClass = (name) => {
  if (!name) return "bi-grid";
  const n = name.toLowerCase();
  if (n.includes("gà")) return "bi-egg-fried";
  if (n.includes("burger")) return "bi-layout-text-window-reverse";
  if (n.includes("uống") || n.includes("nước")) return "bi-cup-straw";
  if (n.includes("cơm")) return "bi-bowl";
  if (n.includes("pizza")) return "bi-pie-chart";
  return "bi-grid";
};

// Lọc món ăn Re-active
const filteredFoods = computed(() => {
  return foods.value.filter(f => {
    const matchSearch = f.name.toLowerCase().includes(searchQuery.value.toLowerCase());
    const matchCat = selectedCategory.value ? f.categoryId === selectedCategory.value : true;
    return matchSearch && matchCat;
  });
});

// Nhóm món ăn theo danh mục để hiển thị
const groupedFoods = computed(() => {
  const groups = {};
  filteredFoods.value.forEach(item => {
    const catName = item.category?.name || "Khác";
    if (!groups[catName]) groups[catName] = [];
    groups[catName].push(item);
  });
  return groups;
});

const addToCart = (item) => {
  cartStore.addToCart(item);
  const toastEl = document.getElementById('cartToast');
  const toast = new bootstrap.Toast(toastEl);
  toast.show();
};

const resetFilters = () => {
  searchQuery.value = '';
  selectedCategory.value = null;
};

onMounted(async () => {
  // Random ảnh Hero 
  selectedHeroImage.value = heroImages[Math.floor(Math.random() * heroImages.length)];
  
  try {
    // Dùng trực tiếp axios và đường dẫn đầy đủ để tránh lỗi "not defined"
    const [resFoods, resCats] = await Promise.all([
      axios.get('http://localhost:5266/api/FoodItems'),
      axios.get('http://localhost:5266/api/FoodCategories')
    ]);
    
    // Đổ dữ liệu thật vào các biến
    foods.value = resFoods.data;
    categories.value = resCats.data;
    
  } catch (error) {
    console.error("Lỗi khi lấy dữ liệu từ Backend:", error);
    alert("Không thể kết nối! Vui lòng ấn F12 xem lỗi chi tiết.");
  }
});
</script>

<style scoped>
/* Đồng bộ CSS với thiết kế Bento của Huy */
@import url('https://fonts.googleapis.com/css2?family=Be+Vietnam+Pro:wght@400;600;700;800;900&family=Rowdies:300;400;700&display=swap');

.juicy-wrapper { background-color: #FAFAFA; min-height: 100vh; }
.font-chunk { font-family: 'Rowdies', cursive; letter-spacing: 0.5px; }
.font-sans { font-family: 'Be Vietnam Pro', sans-serif; }

.text-orange { color: #FF5E00 !important; }
.bg-lime { background-color: #CCFF00 !important; }
.z-index-fix { z-index: 9999 !important; }

/* Hero */
.hero-banner-fixed { background-color: #FF5E00 !important; border-radius: 24px; min-height: 320px; }
.banner-hero-img {
    height: 400px; width: 400px; object-fit: cover;
    bottom: -185px; right: 90px;
    border: 4px solid #000; border-radius: 50%;
    z-index: 3; transform: rotate(-10deg); transition: transform 0.3s;
    background-color: #fff;
}
.hero-banner-fixed:hover .banner-hero-img { transform: rotate(0deg) scale(1.05); }
.sticker-circle { width: 100px; height: 100px; display: flex; flex-direction: column; justify-content: center; border-radius: 50%; }

/* Sidebar & Cats */
.cat-link-sidebar { display: block; width: 100%; padding: 10px 15px; border-radius: 12px; color: #666; text-decoration: none; font-weight: 600; transition: all 0.2s; background: transparent; }
.cat-link-sidebar:hover { background-color: #FFF5E1; color: #FF5E00; padding-left: 20px; }
.cat-link-sidebar.active { background-color: #1A1A1A; color: #CCFF00; font-weight: 800; }

/* Cards */
.food-card { border-radius: 24px; border: 1px solid #EEE; transition: 0.3s; }
.food-card:hover { border-color: #FF5E00; transform: translateY(-5px); }
.img-box { height: 200px; overflow: hidden; }
.food-img { height: 90%; object-fit: contain; transition: 0.4s; }
.food-card:hover .food-img { transform: scale(1.1); }

/* Buttons */
.btn-pill-white { background: white; color: #FF5E00; padding: 12px 30px; border-radius: 50px; font-weight: 800; text-decoration: none; display: inline-block; box-shadow: 0 5px 15px rgba(0,0,0,0.1); }
.btn-add-circle { width: 45px; height: 45px; border-radius: 50%; border: none; display: flex; align-items: center; justify-content: center; transition: 0.2s; cursor: pointer; }
.btn-add-circle:hover { background-color: #FF5E00 !important; transform: rotate(90deg); }

.rotate-n3 { transform: rotate(-3deg); }
</style>