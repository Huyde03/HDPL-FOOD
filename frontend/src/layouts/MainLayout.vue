<template>
  <div class="main-layout d-flex flex-column min-vh-100">
    <TheHeader />

    <main class="flex-grow-1">
      <router-view v-slot="{ Component }">
        <transition name="fade" mode="out-in">
          <component :is="Component" />
        </transition>
      </router-view>
    </main>

    <footer class="bg-dark text-white py-4 mt-5 border-top-orange">
      <div class="container text-center">
        <p class="mb-0 fw-bold">© 2026 HDPL FOOD - Ngon Nhức Nách 🍔</p>
      </div>
    </footer>
  </div>
</template>

<script setup>
import TheHeader from '../components/TheHeader.vue'; // Huy đảm bảo file này đã có
</script>

<style scoped>
.border-top-orange { border-top: 4px solid #FF5E00; }

/* Hiệu ứng chuyển trang mượt mà cho Acer Aspire 5 */
.fade-enter-active, .fade-leave-active { transition: opacity 0.2s ease; }
.fade-enter-from, .fade-leave-to { opacity: 0; }
</style>