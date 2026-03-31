<template>
  <div class="admin-history-container">
    <div class="mb-4">
      <h3 class="fw-bold font-chunk m-0">LỊCH SỬ HỆ THỐNG 📜</h3>
      <p class="text-muted small fw-bold">Theo dõi và truy vết mọi hoạt động của tất cả nhân sự trong hệ thống (Chỉ dành cho Manager & Admin)</p>
    </div>

    <!-- Cảnh báo nếu không phải Manager/Admin -->
    <div v-if="!['Manager', 'Admin'].includes(authStore.user?.role)" class="alert alert-danger font-sans fw-bold text-center">
      <i class="bi bi-exclamation-triangle-fill fs-4 d-block mb-2"></i>
      BẠN KHÔNG CÓ QUYỀN TRUY CẬP TRANG NÀY!
    </div>

    <div v-else class="card border-0 shadow-sm rounded-4">
      <div v-if="isLoading" class="p-5 text-center text-muted font-sans">
        <div class="spinner-border text-orange mb-3" role="status"></div>
        <div class="fw-bold">Đang tải lịch sử...</div>
      </div>
      
      <div v-else-if="logs.length === 0" class="p-5 text-center text-muted font-sans fw-bold">
        Chưa có lịch sử hoạt động nào được ghi nhận.
      </div>

      <div v-else class="table-responsive p-3">
        <table class="table table-hover align-middle font-sans">
          <thead class="bg-light">
            <tr class="text-muted small text-uppercase fw-bold">
              <th>Thời gian</th>
              <th>Người thực hiện</th>
              <th>Hành động</th>
              <th>Chi tiết tham chiếu</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="log in logs" :key="log.logId">
              <td class="small fw-bold">{{ new Date(log.timestamp).toLocaleString('vi-VN') }}</td>
              <td>
                <div class="d-flex align-items-center gap-2">
                  <div class="bg-orange text-white rounded-circle d-flex justify-content-center align-items-center" style="width: 30px; height: 30px; font-size: 0.8rem">
                    <i class="bi bi-person-fill"></i>
                  </div>
                  <span class="fw-bold">{{ log.userName }}</span>
                </div>
              </td>
              <td>
                <span :class="['badge rounded-pill px-3 py-2 fw-bold text-white', 
                         (log.action.includes('Hủy') || log.action.includes('Xóa')) ? 'bg-danger' : 
                         log.action.includes('Thêm') ? 'bg-success' :
                         (log.action.includes('Cập nhật') || log.action.includes('Giá')) ? 'bg-primary' : 
                         'bg-secondary']">
                  {{ log.action }}
                </span>
              </td>
              <td class="text-dark small">
                {{ log.details }}
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import axios from 'axios';
import { useAuthStore } from '../../stores/auth';
import { useRouter } from 'vue-router';

const authStore = useAuthStore();
const router = useRouter();

const logs = ref([]);
const isLoading = ref(false);

const fetchLogs = async () => {
  // Security guard ở Frontend (Backend cũng đã chặn bằng vòng [Authorize])
  if (!['Manager', 'Admin'].includes(authStore.user?.role)) {
    return;
  }

  isLoading.value = true;
  try {
    const response = await axios.get('http://localhost:5266/api/AuditLogs');
    logs.value = response.data;
  } catch (error) {
    if (error.response?.status === 403) {
      alert("Bạn không đủ quyền hạn (Forbidden).");
    } else {
      console.error("Lỗi lấy lịch sử:", error);
    }
  } finally {
    isLoading.value = false;
  }
};

onMounted(() => {
  if (!['Manager', 'Admin'].includes(authStore.user?.role)) {
    router.replace('/admin/dashboard'); // Redirect auto
  } else {
    fetchLogs();
  }
});
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Be+Vietnam+Pro:wght@400;700;900&family=Rowdies:wght@700&display=swap');

.font-chunk { font-family: 'Rowdies', cursive; text-transform: uppercase;}
.font-sans { font-family: 'Be Vietnam Pro', sans-serif; }
.text-orange { color: #FF5E00 !important; }
.bg-orange { background-color: #FF5E00 !important; }

.admin-history-container {
  animation: fadeIn 0.4s ease;
}

@keyframes fadeIn {
  from { opacity: 0; transform: translateY(10px); }
  to { opacity: 1; transform: translateY(0); }
}
</style>
