<template>
  <div class="container-fluid py-3 font-sans">
    <div class="d-flex justify-content-between align-items-center mb-4">
      <div>
        <h3 class="fw-bold text-dark mb-1 font-chunk">
          <i class="bi bi-speedometer2 me-2 text-orange"></i>Tổng quan hệ thống
        </h3>
        <p class="text-muted mb-0 small fw-bold">Số liệu thống kê tình hình kinh doanh</p>
      </div>
      <div class="text-muted small bg-white px-3 py-2 rounded-pill shadow-sm border fw-bold">
        <i class="bi bi-calendar-check me-1 text-orange"></i> Hôm nay: {{ todayDate }}
      </div>
    </div>

    <div class="row g-3 mb-4">
      <div class="col-md-3" v-for="card in stats" :key="card.label">
        <div class="card stat-card brand-shadow h-100 border-0">
          <div class="card-body d-flex align-items-center">
            <div :class="['stat-icon-box me-3', card.bgColorClass]">
              <i :class="['bi', card.icon]"></i>
            </div>
            <div>
              <div class="stat-label">{{ card.label }}</div>
              <div class="stat-value" :class="card.textClass">{{ card.value }}</div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <div class="row g-4">
      <div class="col-lg-8">
        <div class="card border-0 brand-shadow rounded-4 card-brand-border h-100">
          <div class="card-header bg-white py-3 border-bottom-0">
            <h6 class="card-title fw-bold text-dark mb-0 font-chunk">
              <i class="bi bi-graph-up-arrow me-2 text-primary"></i>Biểu đồ Doanh thu (6 tháng)
            </h6>
          </div>
          <div class="card-body">
            <div class="chart-container">
              <canvas id="revenueChart"></canvas>
            </div>
          </div>
        </div>
      </div>

      <div class="col-lg-4">
        <div class="card border-0 brand-shadow rounded-4 mb-4">
          <div class="card-header bg-white py-3 border-bottom-0">
            <h6 class="card-title fw-bold text-dark mb-0 font-chunk">
              <i class="bi bi-trophy-fill me-2 text-warning"></i>Top Món bán chạy
            </h6>
          </div>
          <div class="card-body">
            <div class="chart-container-sm">
              <canvas id="topFoodChart"></canvas>
            </div>
          </div>
        </div>

        <div class="card border-0 brand-shadow rounded-4">
          <div class="card-header bg-white py-3 border-bottom-0">
            <h6 class="card-title fw-bold text-dark mb-0 font-chunk">
              <i class="bi bi-star-fill me-2 text-danger"></i>Top Combo bán chạy
            </h6>
          </div>
          <div class="card-body">
            <div class="chart-container-sm">
              <canvas id="topComboChart"></canvas>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue';
import Chart from 'chart.js/auto'; // Huy nhớ chạy: npm install chart.js

// --- DỮ LIỆU ---
const todayDate = new Date().toLocaleDateString('vi-VN');
const dashboardData = ref({
  totalFoodItems: 30,
  totalCombos: 3,
  totalOrders: 7,
  totalRevenue: 548000
});

// Thẻ thống kê
const stats = computed(() => [
  { label: 'Tổng Món ăn', value: dashboardData.value.totalFoodItems, icon: 'bi-egg-fried', bgColorClass: 'bg-orange-light', textClass: '' },
  { label: 'Tổng Combo', value: dashboardData.value.totalCombos, icon: 'bi-gift', bgColorClass: 'bg-purple-light', textClass: '' },
  { label: 'Đơn hàng', value: dashboardData.value.totalOrders, icon: 'bi-receipt', bgColorClass: 'bg-blue-light', textClass: '' },
  { label: 'Doanh thu', value: formatRevenue(dashboardData.value.totalRevenue), icon: 'bi-currency-dollar', bgColorClass: 'bg-green-light', textClass: 'text-success' },
]);

// Helper định dạng tiền
const formatRevenue = (val) => {
  if (val >= 1000000) return (val / 1000000).toFixed(1) + ' tr';
  return val.toLocaleString('vi-VN');
};

// --- LOGIC VẼ BIỂU ĐỒ ---
onMounted(() => {
  // 1. Biểu đồ doanh thu
  const ctxRev = document.getElementById('revenueChart');
  new Chart(ctxRev, {
    type: 'line',
    data: {
      labels: ['T9', 'T10', 'T11', 'T12', 'T1', 'T2'],
      datasets: [{
        label: 'Doanh thu',
        data: [400000, 500000, 300000, 800000, 450000, 548000],
        borderColor: '#ff6600',
        backgroundColor: 'rgba(255, 102, 0, 0.1)',
        borderWidth: 3,
        fill: true,
        tension: 0.4
      }]
    },
    options: { responsive: true, maintainAspectRatio: false }
  });

  // 2. Biểu đồ Top Món ăn
  new Chart(document.getElementById('topFoodChart'), {
    type: 'bar',
    data: {
      labels: ['Cánh gà BBQ', 'Gà Giòn Cay'],
      datasets: [{ data: [6, 1], backgroundColor: 'rgba(255, 193, 7, 0.7)' }]
    },
    options: { indexAxis: 'y', plugins: { legend: { display: false } } }
  });

  // 3. Biểu đồ Top Combo
  new Chart(document.getElementById('topComboChart'), {
    type: 'bar',
    data: {
      labels: ['Combo Nghỉ Mát'],
      datasets: [{ data: [3], backgroundColor: 'rgba(255, 87, 34, 0.7)' }]
    },
    options: { indexAxis: 'y', plugins: { legend: { display: false } } }
  });
});
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Be+Vietnam+Pro:wght@400;700;900&family=Rowdies:wght@700&display=swap');

.font-chunk { font-family: 'Rowdies', cursive; }
.font-sans { font-family: 'Be Vietnam Pro', sans-serif; }
.text-orange { color: #ff6600 !important; }

.brand-shadow { box-shadow: 0 10px 30px rgba(255, 102, 0, 0.08); }
.card-brand-border { border-top: 4px solid #ff6600; }

/* Stat Cards */
.stat-card { border-radius: 16px; transition: transform 0.3s ease; }
.stat-card:hover { transform: translateY(-5px); box-shadow: 0 15px 35px rgba(255, 102, 0, 0.15); }

.stat-icon-box {
  width: 60px; height: 60px; border-radius: 12px;
  display: flex; align-items: center; justify-content: center; font-size: 1.8rem;
}

.bg-orange-light { background-color: #fff5e6; color: #ff6600; }
.bg-blue-light { background-color: #e3f2fd; color: #2196f3; }
.bg-green-light { background-color: #e8f5e9; color: #4caf50; }
.bg-purple-light { background-color: #f3e5f5; color: #9c27b0; }

.stat-label { font-size: 0.85rem; font-weight: 700; color: #6c757d; text-transform: uppercase; }
.stat-value { font-size: 1.7rem; font-weight: 800; color: #2d3436; }

.chart-container { height: 300px; width: 100%; }
.chart-container-sm { height: 180px; width: 100%; }
</style>