<template>
  <div class="admin-container d-flex">
    <aside class="sidebar bg-white border-end shadow-sm">
      <div class="sidebar-header p-4 d-flex align-items-center gap-2">
        <div class="logo-box bg-orange rounded-circle d-flex align-items-center justify-content-center">
          <i class="bi bi-shield-lock-fill text-white fs-5"></i>
        </div>
        <h4 class="m-0 font-chunk text-dark">BeHuyFood</h4>
      </div>

      <nav class="sidebar-menu px-3">
        <div class="menu-label small fw-bold text-muted mb-2 ps-2">MENU CHÍNH</div>
        <router-link v-if="['Manager', 'Admin', 'Accountant'].includes(authStore.user?.role)" to="/admin/dashboard" class="nav-link admin-link" active-class="active">
          <i class="bi bi-grid-1x2-fill me-2"></i> Dashboard
        </router-link>
        <router-link v-if="['Manager', 'Admin', 'Accountant', 'Kitchen'].includes(authStore.user?.role)" to="/admin/orders" class="nav-link admin-link" active-class="active">
          <i class="bi bi-file-earmark-text-fill me-2"></i> Đơn hàng
        </router-link>

        <template v-if="['Manager', 'Admin'].includes(authStore.user?.role)">
          <div class="menu-label small fw-bold text-muted mt-4 mb-2 ps-2">QUẢN LÝ MÓN</div>
          <router-link to="/admin/categories" class="nav-link admin-link" active-class="active">
            <i class="bi bi-folder-fill me-2"></i> Loại món
          </router-link>
          <router-link to="/admin/foods" class="nav-link admin-link" active-class="active">
            <i class="bi bi-egg-fried me-2"></i> Món ăn
          </router-link>
          <router-link to="/admin/combos" class="nav-link admin-link" active-class="active">
            <i class="bi bi-box-seam-fill me-2"></i> Combo
          </router-link>
          <router-link to="/admin/vouchers" class="nav-link admin-link" active-class="active">
            <i class="bi bi-ticket-perforated-fill me-2"></i> Mã giảm giá
          </router-link>
        </template>

        <template v-if="['Manager', 'Admin'].includes(authStore.user?.role)">
          <div class="menu-label small fw-bold text-muted mt-4 mb-2 ps-2">HỆ THỐNG</div>
          <router-link to="/admin/users" class="nav-link admin-link" active-class="active">
            <i class="bi bi-people-fill me-2"></i> Quản lý người dùng
          </router-link>
          
          <router-link v-if="['Manager', 'Admin'].includes(authStore.user?.role)" to="/admin/history" class="nav-link admin-link text-danger fw-bold" active-class="active">
            <i class="bi bi-shield-exclamation me-2"></i> Lịch sử hệ thống
          </router-link>
        </template>
      </nav>

      <div class="sidebar-footer p-3 border-top mt-auto">
        <router-link to="/" class="nav-link admin-link mb-2 text-primary">
          <i class="bi bi-house-door-fill me-2"></i> Về trang người dùng
        </router-link>
        <button @click="handleLogout" class="nav-link admin-link text-danger w-100 border-0 bg-transparent text-start">
          <i class="bi bi-box-arrow-right me-2"></i> Đăng xuất
        </button>
      </div>
    </aside>

    <main class="main-content flex-grow-1 bg-light min-vh-100">
      <header class="topbar bg-white border-bottom px-4 d-flex align-items-center justify-content-between sticky-top">
        <div class="search-bar position-relative w-25">
          <i class="bi bi-search position-absolute top-50 start-0 translate-middle-y ms-3 text-muted"></i>
          <input type="text" class="form-control ps-5 rounded-pill border-light bg-light" placeholder="Tìm kiếm đơn hàng, món ăn...">
        </div>

        <div class="admin-profile d-flex align-items-center gap-3">
          <div class="notifications position-relative me-2">
            <i class="bi bi-bell fs-5"></i>
            <span class="badge rounded-pill bg-danger position-absolute top-0 start-100 translate-middle" style="font-size: 0.5rem;">3</span>
          </div>
          <div class="user-info text-end border-start ps-3 d-none d-sm-block">
            <div class="fw-bold small">{{ authStore.user?.fullName || 'Người dùng' }}</div>
            <small class="text-muted" style="font-size: 0.7rem;">{{ authStore.user?.role || 'Staff' }}</small>
          </div>
          <img :src="`https://ui-avatars.com/api/?name=${authStore.user?.fullName || 'User'}&background=FF5E00&color=fff`" class="rounded-circle border" width="38" height="38">
        </div>
      </header>

      <div class="admin-view-content p-4">
        <router-view />
      </div>
    </main>
  </div>
</template>

<script setup>
import { useRouter } from 'vue-router';
import { useAuthStore } from '../stores/auth';

const router = useRouter();
const authStore = useAuthStore();

const handleLogout = () => {
  authStore.logout();
  router.push('/login');
};
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Be+Vietnam+Pro:wght@400;700;900&family=Rowdies:wght@700&display=swap');

.font-chunk { font-family: 'Rowdies', cursive; }
.bg-orange { background-color: #FF5E00 !important; }

.sidebar { width: 260px; height: 100vh; position: sticky; top: 0; display: flex; flex-direction: column; }
.logo-box { width: 35px; height: 35px; }

.admin-link {
  color: #555;
  font-weight: 500;
  border-radius: 12px;
  padding: 10px 15px;
  margin-bottom: 4px;
  transition: 0.2s;
  font-family: 'Be Vietnam Pro', sans-serif;
  text-decoration: none;
}

.admin-link:hover { background-color: #f8f9fa; transform: translateX(5px); color: #FF5E00; }

.admin-link.active {
  background-color: #FFF5E1;
  color: #FF5E00;
  font-weight: 800;
}

.topbar { height: 70px; }
.main-content { overflow-x: hidden; }
</style>