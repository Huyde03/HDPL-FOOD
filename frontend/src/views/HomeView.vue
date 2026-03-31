<template>
  <div class="juicy-wrapper">
    <div class="container mt-4 mb-2">
      <div class="marquee-top bg-black py-2 overflow-hidden d-flex align-items-center">
        <div class="marquee-content font-sans fw-bold text-white small text-uppercase px-3">
          🔥 FREESHIP ĐƠN TỪ 0Đ 🔥 GIẢM 50% CHO NGƯỜI MỚI 🔥 ĐẶT LÀ CÓ - ĂN LÀ MÊ 🔥
        </div>
      </div>
    </div>

    <div class="container pt-4 mb-5">
      <div class="row g-4">
        <div class="col-lg-8">
          <div class="bento-card bg-orange h-100 p-5 position-relative overflow-hidden d-flex align-items-center">
            <div class="position-relative z-index-2 text-white" style="max-width: 60%;">
              <span class="badge bg-white text-orange fw-black px-3 py-2 rounded-pill mb-3 font-sans shadow-sm">
                NEW ARRIVAL 🍔
              </span>
              <h1 class="display-3 font-chunk mb-3 lh-sm">BÙNG NỔ <br> VỊ GIÁC</h1>
              <p class="font-sans fs-5 mb-4 opacity-90 fw-medium">
                Burger bò nướng lửa hồng & Gà sốt cay phô mai.
              </p>
              <a href="#menu" class="btn-pill-white">CHỐT ĐƠN NGAY 🚀</a>
            </div>
          </div>
        </div>
        <div class="col-lg-4">
          <div class="d-flex flex-column h-100 gap-4">
            <div class="bento-card bg-cream flex-grow-1 p-4 d-flex flex-column justify-content-center text-center position-relative">
              <h3 class="font-chunk text-dark mb-0 display-5">GIẢM 50%</h3>
              <p class="font-sans text-muted fw-bold">Dành cho Mem mới</p>
              <div class="coupon-dashed mt-2 font-sans fw-black text-orange">CODE: GENZ50</div>
            </div>
            <div class="bento-card bg-lime flex-grow-1 p-4 d-flex align-items-center position-relative overflow-hidden">
              <div class="z-index-2" style="max-width: 60%;">
                <h4 class="font-chunk text-dark mb-1">BEST SELLER</h4>
                <a href="#menu" class="text-dark fw-bold text-decoration-underline font-sans">Xem ngay -></a>
              </div>
                <img src="https://images.unsplash.com/photo-1568901346375-23c9450c58cd?auto=format&fit=crop&w=400&q=80" class="img-fluid position-absolute end-0 bottom-0 w-50 mb-n2 me-n2 rounded-circle shadow-sm" alt="Burger Best Seller" style="object-fit: cover; height: 80%; top: 25px; margin-right: 15px;">               </div>
          </div>
        </div>
      </div>
    </div>

    <div class="container pb-5" id="menu">
      <div class="row g-5">
        
        <div class="col-lg-9">
          <div class="d-flex justify-content-between align-items-end mb-4">
            <h2 class="font-chunk text-dark m-0">THỰC ĐƠN</h2>
          </div>

          <div class="d-flex gap-3 overflow-auto pb-3 no-scrollbar mb-4">
            <button @click="activeCategory = null" :class="['cat-pill border-0', { active: activeCategory === null }]">🔥 Tất cả</button>
            <button v-for="cat in categories" :key="cat.categoryId" 
                    @click="activeCategory = cat.categoryId" 
                    :class="['cat-pill border-0', { active: activeCategory === cat.categoryId }]">
              {{ cat.name }}
            </button>
          </div>

          <div v-if="loading" class="text-center w-100 py-5">
            <div class="spinner-border text-orange" role="status"></div>
          </div>

          <div v-else class="row g-4">
            <div v-if="filteredFoods.length === 0" class="col-12 text-center py-5 font-sans text-muted bg-white rounded-4 shadow-sm border border-2 border-light">
              <h5 class="fw-bold mb-0">Không có món ăn nào trong danh mục này.</h5>
            </div>

            <div v-else v-for="item in filteredFoods" :key="item.foodItemId" class="col-md-4 col-sm-6">
              <div class="food-card h-100 bg-white p-3 d-flex flex-column position-relative group-hover">
                
                <router-link :to="`/food/${item.foodItemId}`" class="text-decoration-none text-dark">
                  <div class="img-box rounded-4 bg-light mb-3 position-relative d-flex align-items-center justify-content-center">
                    <img :src="getImageUrl(item.imageUrl)" class="img-fluid food-img transition-transform" :alt="item.name">
                    
                    <span v-if="item.category" class="badge bg-black text-white shadow-sm position-absolute top-0 start-0 m-3 fw-bold font-sans text-uppercase border border-white">
                      {{ item.category.name }}
                    </span>
                  </div>

                  <h5 class="font-chunk mb-1 text-truncate" :title="item.name">{{ item.name }}</h5>
                </router-link>
                <p class="font-sans text-muted small fw-bold mb-3 text-truncate">{{ item.description || "Ngon xoắn lưỡi" }}</p>
                
                <div class="mt-auto d-flex justify-content-between align-items-center">
                  <h4 class="font-chunk text-orange m-0">{{ item.price.toLocaleString() }}₫</h4>
                  
                  <button @click="addToCart(item)" class="btn-add-circle bg-dark text-white shadow-lg">
                    <i class="bi bi-plus-lg"></i>
                  </button>
                </div>
              </div>
            </div>
          </div>

          <nav aria-label="Page navigation" class="mt-5" v-if="totalPages > 1 && !loading">
            <ul class="pagination justify-content-center font-sans fw-bold">
              
              <li class="page-item" :class="{ disabled: currentPage === 1 }">
                <button class="page-link shadow-sm border-0 rounded-start-pill px-4" @click="changePage(currentPage - 1)"><</button>
              </li>

              <li class="page-item mx-1" v-for="page in totalPages" :key="page" :class="{ active: currentPage === page }">
                <button class="page-link shadow-sm border-0 rounded" @click="changePage(page)">{{ page }}</button>
              </li>

              <li class="page-item" :class="{ disabled: currentPage === totalPages }">
                <button class="page-link shadow-sm border-0 rounded-end-pill px-4" @click="changePage(currentPage + 1)">></button>
              </li>
              
            </ul>
          </nav>
          </div>

        <div class="col-lg-3">
          <div class="sticky-top" style="top: 115px;">
            <div class="sidebar-box bg-white border-2 border-dark border p-4 rounded-4 position-relative overflow-hidden shadow-sm">
              <h4 class="font-chunk text-dark mb-4 border-bottom border-2 pb-2">COMBO HOT 🔥</h4>
              
              <div class="d-flex flex-column gap-3">
                <div v-if="combos.length === 0" class="text-muted small text-center">Đang cập nhật combo...</div>
                
                <div v-for="combo in combos.slice(0, 5)" :key="combo.comboId" class="combo-item d-flex align-items-center gap-3 p-2 rounded-3 bg-light hover-bg-cream transition-fast cursor-pointer">
                  <img :src="getImageUrl(combo.imageUrl) || 'https://cdn-icons-png.flaticon.com/512/1046/1046784.png'" width="50" height="50" class="rounded-circle bg-white shadow-sm p-1 object-fit-cover">
                  <div class="lh-1">
                    <h6 class="font-sans fw-bold mb-1 text-dark text-truncate" style="max-width: 130px;">{{ combo.name }}</h6>
                    <small class="text-orange fw-black">{{ combo.price.toLocaleString() }}₫</small>
                  </div>
                </div>
              </div>
              <button class="btn btn-dark w-100 rounded-pill mt-4 fw-bold font-sans">Xem tất cả Combo</button>
            </div>
          </div>
        </div>
      </div>
    </div>

    <div class="toast-container position-fixed bottom-0 end-0 p-3 z-index-fix">
      <div id="cartToast" class="toast align-items-center text-white bg-dark border-0 shadow-lg rounded-4" role="alert">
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
import { ref, computed, onMounted } from 'vue';
import api from '../stores/api';
import { useCartStore } from '../stores/cart';
import * as bootstrap from 'bootstrap';

// --- STATE CHUNG ---
const foods = ref([]);
const categories = ref([]);
const combos = ref([]);
const loading = ref(true);
const activeCategory = ref(null);
const cartStore = useCartStore();

// --- STATE PHÂN TRANG ---
const currentPage = ref(1);
const totalPages = ref(1);
const pageSize = 9; // Hiển thị 9 món 1 trang (để lưới 3 cột trông cân đối nhất)

// Lọc món ăn theo danh mục được chọn (trên dữ liệu trang hiện tại)
const filteredFoods = computed(() => {
  if (!activeCategory.value) return foods.value;
  return foods.value.filter(food => food.categoryId === activeCategory.value);
});

// Hàm xử lý đường dẫn ảnh 
const getImageUrl = (url) => {
  if (!url) return 'https://via.placeholder.com/300?text=No+Image';
  if (url.startsWith('http')) return url;
  if (url.includes('/images/')) return url.startsWith('/') ? `http://localhost:5266${url}` : `http://localhost:5266/${url}`;
  return url.startsWith('/') ? `http://localhost:5266/images${url}` : `http://localhost:5266/images/${url}`;
};

// --- LOGIC GỌI API ---

// 1. Hàm lấy danh sách danh mục (Gọi riêng bằng API /FoodCategories)
const fetchCategories = async () => {
  try {
    const res = await api.get('/FoodCategories');
    categories.value = res.data;
  } catch (error) {
    console.error("Lỗi khi tải danh mục:", error);
  }
};

// 2. Hàm lấy dữ liệu món ăn THEO TRANG
const fetchFoodsByPage = async (page) => {
  try {
    loading.value = true;
    // Gọi API paged truyền tham số
    const res = await api.get(`/FoodItems/paged?page=${page}&pageSize=${pageSize}`);
    
    // Gán dữ liệu từ backend trả về
    foods.value = res.data.data;       
    totalPages.value = res.data.totalPages; 
    currentPage.value = res.data.currentPage; 
  } catch (error) {
    console.error("Lỗi khi tải dữ liệu phân trang:", error);
  } finally {
    loading.value = false;
  }
};

// 3. Hàm chuyển trang
const changePage = (page) => {
  if (page >= 1 && page <= totalPages.value) {
    fetchFoodsByPage(page);
    
    // Cuộn mượt mà lên đầu phần Thực Đơn
    const menuSection = document.getElementById('menu');
    if (menuSection) {
      window.scrollTo({
        top: menuSection.offsetTop - 50,
        behavior: 'smooth'
      });
    }
  }
};

// Gọi API lấy dữ liệu khi trang vừa mở
onMounted(async () => {
  await fetchCategories();   // Lấy danh mục trước
  await fetchFoodsByPage(1); // Lấy danh sách món ăn trang 1
});

// Hàm thêm vào giỏ và hiện Toast
const addToCart = (item) => {
  cartStore.addToCart(item);
  
  const toastEl = document.getElementById('cartToast');
  if (toastEl) {
    const toast = new bootstrap.Toast(toastEl);
    toast.show();
  }
};
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Be+Vietnam+Pro:wght@400;500;600;700;900&family=Rowdies:wght@300;400;700&display=swap');
@import url('https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css');

.juicy-wrapper { 
  background-color: #FAFAFA; 
  font-family: 'Be Vietnam Pro', sans-serif; 
  color: #1A1A1A; 
}

/* Font Rowdies cho các tiêu đề phá cách, trẻ trung */
.font-chunk { font-family: 'Rowdies', cursive; letter-spacing: 0.5px; }

/* Font Be Vietnam Pro chuẩn Việt Nam cho chữ thường */
.font-sans { font-family: 'Be Vietnam Pro', sans-serif; }

.bg-orange { background-color: #FF5E00 !important; }
.bg-cream { background-color: #FFF5E1 !important; }
.bg-lime { background-color: #CCFF00 !important; }
.text-orange { color: #FF5E00 !important; }

.fw-black { font-weight: 900; }
.bg-orange { background-color: var(--color-orange); }
.bg-cream { background-color: var(--color-cream); }
.bg-lime { background-color: var(--color-lime); }
.text-orange { color: var(--color-orange); }

.bento-card {border-radius: var(--bs-border-radius-xl) !important; box-shadow: 0 10px 30px -10px rgba(255, 94, 0, 0.2); transition: transform 0.3s; }
.bento-card:hover { transform: translateY(-3px); }

.btn-pill-white { background: white; color: #FF5E00; padding: 12px 30px; border-radius: 50px; font-weight: 800; text-decoration: none; display: inline-block; box-shadow: 0 5px 15px rgba(0,0,0,0.1); }
.btn-pill-white:hover { transform: scale(1.05); }

.btn-add-circle { width: 40px; height: 40px; border-radius: 50%; border: none; display: flex; align-items: center; justify-content: center; transition: 0.2s; cursor: pointer; }
.btn-add-circle:hover { background-color: var(--color-orange) !important; transform: rotate(90deg); }

.food-card {border-radius: var(--bs-border-radius-xl) !important; border: 1px solid #EEE; transition: 0.3s; }
.food-card:hover { border-color: var(--color-orange); box-shadow: 0 10px 30px rgba(0,0,0,0.05); transform: translateY(-5px); }
.img-box { height: 200px; overflow: hidden; }
.food-img { height: 90%; object-fit: contain; transition: 0.4s; }
.food-card:hover .food-img { transform: scale(1.1); }

.hover-bg-cream:hover { background-color: var(--color-cream) !important; }
.transition-fast { transition: all 0.2s; }
.cat-pill { display: inline-flex; align-items: center; padding: 10px 20px; border-radius: 100px; background: white; color: #1A1A1A; text-decoration: none; font-weight: 700; border: 2px solid #EEE; transition: 0.2s; white-space: nowrap; cursor: pointer; }
.cat-pill:hover, .cat-pill.active { background: #1A1A1A; color: white; border-color: #1A1A1A; }

.coupon-dashed { border: 2px dashed var(--color-orange); padding: 8px; border-radius: 10px; display: inline-block; background: white; }
.marquee-content { display: inline-block; white-space: nowrap; animation: scroll 20s linear infinite; }
@keyframes scroll { from { transform: translateX(0); } to { transform: translateX(-50%); } }
.no-scrollbar::-webkit-scrollbar { display: none; }
.z-index-fix { z-index: 5000 !important; }

/* Động cơ dải chữ chạy ngang từ trái sang phải */
.marquee-content {
  display: inline-block;
  white-space: nowrap;
  animation: scroll-left-right 15s linear infinite;
}

@keyframes scroll-left-right {
  from { transform: translateX(-100%); }
  to { transform: translateX(100vw); }
}

/* CSS Tùy chỉnh cho Phân Trang */
.page-link { color: #1A1A1A; cursor: pointer; }
.page-item.active .page-link { background-color: #FF5E00; border-color: #FF5E00; color: white; }
.page-link:hover { background-color: #FFF5E1; color: #FF5E00; }
.page-item.disabled .page-link { color: #ccc; cursor: not-allowed; }
</style>