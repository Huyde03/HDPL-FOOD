<template>
  <div class="juicy-wrapper">
    <div class="container pt-5 pb-5">
      
      <div class="d-flex align-items-end justify-content-between mb-4">
        <div>
          <span class="badge bg-lime text-dark border-2 border-dark border rounded-pill px-3 py-1 font-sans fw-bold mb-2">
            👋 HỒ SƠ CỦA {{ authStore.user?.userName?.toUpperCase() }}
          </span>
          <h1 class="font-chunk text-dark lh-1 m-0">TRUNG TÂM CÁ NHÂN</h1>
        </div>
      </div>

      <div class="row g-4">
        <div class="col-lg-4">
          <div class="bento-card bg-orange h-100 p-4 position-relative overflow-hidden d-flex flex-column text-white border-2 border-dark border shadow-lg">
            <div class="mt-5 text-center position-relative z-index-2">
              <div class="avatar-vip mx-auto mb-3 bg-white border-2 border-dark border p-1 rounded-circle shadow-sm">
                <img src="https://cdn-icons-png.flaticon.com/512/4333/4333609.png" class="img-fluid rounded-circle" alt="Avatar">
              </div>
              <h2 class="font-chunk mb-0">{{ authStore.user?.fullName }}</h2>
              <p class="font-sans opacity-75 fw-bold">{{ authStore.user?.email }}</p>
            </div>
            <div class="mt-auto mb-4 text-center">
              <div class="d-inline-block bg-white text-dark border-2 border-dark border rounded-pill px-4 py-2 font-chunk shadow-sm rotate-n3">
                <span>😎 THÀNH VIÊN MỚI</span>
              </div>
            </div>
          </div>
        </div>

        <div class="col-lg-8">
          <div class="bento-card bg-white p-4 border-2 border-dark border h-100 shadow-sm">
            <div class="d-flex justify-content-between align-items-center mb-4">
              <h4 class="font-chunk text-dark m-0">{{ isEditing ? 'ĐANG CHỈNH SỬA 📝' : 'THÔNG TIN CÁ NHÂN 📝' }}</h4>
              
              <div class="d-flex gap-2">
                <button v-if="!isEditing" @click="startEdit" class="btn-icon-circle bg-light border border-dark text-dark">
                  <i class="bi bi-pencil-fill"></i>
                </button>
                <template v-else>
                  <button @click="saveProfile" class="btn-pill-lime py-1 px-3 fs-6">LƯU ✅</button>
                  <button @click="cancelEdit" class="btn-pill-white py-1 px-3 fs-6 border-2 border-dark">HỦY ❌</button>
                </template>
              </div>
            </div>

            <div class="row g-4 font-sans">
              <div class="col-sm-6">
                <label class="fw-bold text-muted small text-uppercase mb-1">Họ và tên</label>
                <input v-if="isEditing" v-model="tempUser.fullName" class="form-control bento-input" />
                <div v-else class="p-3 bg-light rounded-3 border fw-bold text-dark">{{ authStore.user?.fullName }}</div>
              </div>

              <div class="col-sm-6">
                <label class="fw-bold text-muted small text-uppercase mb-1">Số điện thoại</label>
                <input v-if="isEditing" v-model="tempUser.phoneNumber" class="form-control bento-input" />
                <div v-else class="p-3 bg-light rounded-3 border fw-bold text-dark">{{ authStore.user?.phoneNumber || '---' }}</div>
              </div>

              <div class="col-sm-6">
                <label class="fw-bold text-muted small text-uppercase mb-1">Ngày sinh</label>
                <input v-if="isEditing" v-model="tempUser.dateOfBirth" type="date" class="form-control bento-input" />
                <div v-else class="p-3 bg-light rounded-3 border fw-bold text-dark">{{ formattedDate }}</div>
              </div>

              <div class="col-12">
                <label class="fw-bold text-muted small text-uppercase mb-1">Địa chỉ giao hàng</label>
                <textarea v-if="isEditing" v-model="tempUser.address" class="form-control bento-input" rows="2"></textarea>
                <div v-else class="p-3 bg-light rounded-3 border fw-bold text-dark d-flex align-items-center">
                  <i class="bi bi-geo-alt-fill text-danger me-2"></i>
                  {{ authStore.user?.address || 'Chưa cập nhật địa chỉ' }}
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
import { ref, computed } from 'vue';
import { useAuthStore } from '../stores/auth';

const authStore = useAuthStore();
const isEditing = ref(false);

// Biến tạm để lưu dữ liệu khi đang sửa (tránh sửa trực tiếp vào Store khi chưa nhấn Lưu)
const tempUser = ref({});

const startEdit = () => {
  tempUser.value = { ...authStore.user }; // Sao chép dữ liệu từ store sang biến tạm
  isEditing.value = true;
};

const cancelEdit = () => {
  isEditing.value = false;
};

const saveProfile = async () => {
  // 1. Tại đây Huy sẽ gọi API Backend của ASP.NET Core để lưu vào DB
  // await api.put('/api/Users/Update', tempUser.value);
  
  // 2. Cập nhật lại "trí nhớ" của Pinia và LocalStorage
  authStore.user = { ...tempUser.value };
  localStorage.setItem('user', JSON.stringify(tempUser.value));
  
  isEditing.value = false;
  alert("Đã cập nhật hồ sơ thành công! 🎉");
};

const formattedDate = computed(() => {
  const dob = authStore.user?.dateOfBirth;
  if (!dob) return '---';
  return new Date(dob).toLocaleDateString('vi-VN');
});
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Be+Vietnam+Pro:wght@400;500;600;700;900&family=Rowdies:wght@300;400;700&display=swap');

.juicy-wrapper { background-color: #FAFAFA; min-height: 100vh; }
.font-chunk { font-family: 'Rowdies', cursive; letter-spacing: 0.5px; }
.font-sans { font-family: 'Be Vietnam Pro', sans-serif; }

/* Tránh lỗi màu tàng hình bằng mã hex trực tiếp */
.bg-orange { background-color: #FF5E00 !important; }
.bg-lime { background-color: #CCFF00 !important; }

.bento-card { border-radius: 24px; transition: transform 0.2s; }

.bento-input {
  border: 2px solid #1A1A1A;
  border-radius: 12px;
  padding: 10px;
  font-weight: 600;
}

.btn-icon-circle { 
  width: 45px; height: 45px; border-radius: 50%; 
  display: flex; align-items: center; justify-content: center; 
  cursor: pointer;
}

.btn-pill-lime { 
  background: #CCFF00; border: 2px solid #1A1A1A; 
  border-radius: 50px; font-weight: 800;
}

.avatar-vip { width: 150px; height: 150px; }
</style>