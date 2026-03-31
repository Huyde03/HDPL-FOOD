<template>
  <header class="header-main sticky-top bg-white border-bottom-dark shadow-sm z-index-fix">
    <nav class="navbar navbar-expand-lg py-2">
      <div class="container d-flex align-items-center justify-content-between flex-nowrap">
        
        <router-link to="/" class="navbar-brand font-chunk fs-3 m-0 d-flex align-items-center flex-shrink-0">
          HDPL <span class="text-orange ms-1">FOOD</span> <span class="ms-2">🍔</span>
        </router-link>

        <ul class="navbar-nav d-none d-xl-flex flex-row justify-content-center font-sans fw-bold flex-nowrap px-0 mx-auto">
  <li class="nav-item mx-2">
    <router-link to="/" class="nav-link-bento" exact-active-class="active">Trang Chủ</router-link>
  </li>
  <li class="nav-item mx-2">
    <router-link to="/food" class="nav-link-bento" exact-active-class="active">Thực Đơn</router-link>
  </li>
  <li class="nav-item mx-2">
    <router-link to="/combo" class="nav-link-bento" exact-active-class="active">Combo</router-link>
  </li>
  <li class="nav-item mx-2"> 
    <router-link to="/about" class="nav-link-bento" exact-active-class="active">Giới Thiệu</router-link>
  </li>
  <li class="nav-item mx-2">
    <router-link to="/contact" class="nav-link-bento" exact-active-class="active">Liên Hệ</router-link>
  </li>
</ul>

        <div class="d-flex align-items-center gap-2 flex-shrink-0">
          
          <div class="btn-status bg-lime border-2 border-dark d-none d-md-flex align-items-center gap-2 px-3 py-1 rounded-pill">
            <i class="bi bi-bicycle"></i>
            <span class="font-sans fw-black x-small">GIAO HÀNG</span>
          </div>

          <div class="btn-status bg-light border-2 border-dark d-none d-lg-flex align-items-center gap-2 px-3 py-1 rounded-pill">
            <i class="bi bi-bag-check"></i>
            <span class="font-sans fw-black x-small">MANG ĐI</span>
          </div>

          <router-link to="/cart" class="btn-cart-circle bg-white border-2 border-dark position-relative ms-1">
            <i class="bi bi-cart3 fs-5 text-dark"></i>
            <span v-if="cartItemCount > 0" class="cart-badge bg-orange border border-white rounded-circle position-absolute top-0 start-100 translate-middle">
              {{ cartItemCount }}
            </span>
          </router-link>

     <div v-if="authStore.isLoggedIn" class="dropdown ms-1">
  <button class="btn btn-dark rounded-pill px-3 py-2 fw-bold small dropdown-toggle d-flex align-items-center" 
          type="button" id="userDropdown" data-bs-toggle="dropdown">
    <i class="bi bi-person-circle me-1"></i>
    <span class="d-none d-sm-inline">{{ authStore.user?.userName?.toUpperCase() }}</span>
  </button>
  
  <ul class="dropdown-menu dropdown-menu-end shadow bento-dropdown border-2 border-dark mt-2">
    <li v-if="['Manager', 'Admin', 'Accountant', 'Kitchen'].includes(authStore.user?.role)">
      <router-link class="dropdown-item fw-bold text-orange" :to="['Manager', 'Admin', 'Accountant'].includes(authStore.user?.role) ? '/admin/dashboard' : '/admin/orders'">
        ⚙️ TRANG QUẢN TRỊ
      </router-link>
    </li>
    <li v-if="['Manager', 'Admin', 'Accountant', 'Kitchen'].includes(authStore.user?.role)"><hr class="dropdown-divider border-dark"></li>

    <li><router-link class="dropdown-item fw-bold" to="/profile">👤 HỒ SƠ</router-link></li>
    <li><router-link class="dropdown-item fw-bold" to="/history">📜 ĐƠN HÀNG</router-link></li>
    <li><hr class="dropdown-divider border-dark"></li>
    <li><a class="dropdown-item fw-bold text-danger" href="#" @click.prevent="handleLogout">🚪 ĐĂNG XUẤT</a></li>
  </ul>
</div>

          <div v-else class="d-flex gap-2 ms-1">
            <router-link to="/register" class="btn-auth-white d-none d-sm-block">Đăng Ký</router-link>
            <router-link to="/login" class="btn-auth-dark">Đăng Nhập</router-link>
          </div>
        </div>

      </div>
    </nav>
  </header>
</template>

<script setup>
import { computed } from 'vue';
import { useAuthStore } from '../stores/auth';
import { useCartStore } from '../stores/cart';
import { useRouter } from 'vue-router';

const authStore = useAuthStore();
const cartStore = useCartStore();
const router = useRouter();

const cartItemCount = computed(() => cartStore.totalItems ?? 0);

const handleLogout = () => {
  authStore.logout();
  router.push('/login');
};
</script>

<style scoped>
/* Import font phá cách cho đồng bộ */
@import url('https://fonts.googleapis.com/css2?family=Be+Vietnam+Pro:wght@400;700;900&family=Rowdies:wght@700&display=swap');

.header-main { z-index: 1050; }
.font-chunk { font-family: 'Rowdies', cursive; letter-spacing: -1px; }
.font-sans { font-family: 'Be Vietnam Pro', sans-serif; }
.fw-black { font-weight: 900; }
.x-small { font-size: 0.65rem; }

/* Colors */
.text-orange { color: #FF5E00 !important; }
.bg-orange { background-color: #FF5E00 !important; }
.bg-lime { background-color: #CCFF00 !important; }
.border-bottom-dark { border-bottom: 3px solid #1A1A1A; }

.nav-link-bento {
  color: #1A1A1A;
  font-size: 0.9rem;
  text-decoration: none;
  transition: 0.2s;
  text-transform: uppercase;
  font-weight: 700;
  position: relative;
}

/* KHI ACTIVE: Sử dụng đúng class .active Huy đã đặt ở trên */
.nav-link-bento.active {
  color: #FF5E00 !important;
}

/* Gạch chân chỉ hiện khi có class .active */
.nav-link-bento.active::after {
  content: "";
  position: absolute;
  bottom: -5px;
  left: 0;
  width: 100%;
  height: 3px;
  background-color: #FF5E00;
  border-radius: 10px;
}

.nav-link-bento:hover {
  color: #FF5E00;
  transform: translateY(-2px);
}

/* Status Buttons (Giao hàng/Mang đi) */
.btn-status {
  border: 2px solid #1A1A1A;
  cursor: default;
}

/* Giỏ hàng Circle */
.btn-cart-circle {
  width: 40px; height: 40px;
  border-radius: 50%;
  display: flex; align-items: center; justify-content: center;
  transition: 0.2s;
  text-decoration: none;
  position: relative;
}
.btn-cart-circle:hover { transform: scale(1.1) rotate(5deg); }

.cart-badge {
  position: absolute;
  top: -5px; right: -5px;
  width: 20px; height: 20px;
  display: flex; align-items: center; justify-content: center;
  font-size: 0.65rem; color: white; font-weight: 900;
  border: 2px solid #1A1A1A;
}

/* Auth Buttons */
.btn-auth-white {
  background: white; border: 2px solid #1A1A1A;
  padding: 6px 15px; border-radius: 50px; font-size: 0.8rem;
  color: #1A1A1A; text-decoration: none; font-weight: 800;
  transition: 0.2s;
}
.btn-auth-white:hover { background: #f8f9fa; transform: scale(1.05); }

.btn-auth-dark {
  background: #1A1A1A; color: white;
  padding: 6px 15px; border-radius: 50px; font-size: 0.8rem;
  text-decoration: none; border: 2px solid #1A1A1A; font-weight: 800;
  transition: 0.2s;
}
.btn-auth-dark:hover { background: #CCFF00; color: #1A1A1A; box-shadow: 4px 4px 0px rgba(0,0,0,0.1); }

/* Dropdown */
.bento-dropdown { 
  border: 3px solid #1A1A1A !important;
  border-radius: 16px; 
  padding: 10px; 
  box-shadow: 8px 8px 0px #1A1A1A !important;
}
.dropdown-item { 
  border-radius: 8px; 
  transition: 0.2s; 
  font-weight: 700;
  margin-bottom: 4px;
}
.dropdown-item:hover { 
  background-color: #FFF5E1 !important; 
  color: #FF5E00 !important; 
  transform: translateX(5px); 
}
</style>