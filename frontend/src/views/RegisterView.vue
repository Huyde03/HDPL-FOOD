<template>
  <div class="register-wrapper d-flex align-items-center justify-content-center">
    <div class="register-card">
      
      <div class="card-left d-none d-lg-flex">
        <div class="brand-badge">
          <i class="bi bi-egg-fried"></i> HDPL FOOD
        </div>

        <img src="https://images.unsplash.com/photo-1565299624946-b28f40a0ae38?auto=format&fit=crop&w=500&q=80" 
             alt="Food Graphic" class="img-fluid mb-4 food-hero-img" />

        <h2 class="text-stroke-bento">GIA NHẬP<br>NGAY!</h2>
        <p class="text-white text-center fw-bold px-4 mt-3 opacity-90">
          Tạo tài khoản để nhận hàng ngàn ưu đãi độc quyền mỗi ngày.
        </p>
        
        <i class="bi bi-flower1 position-absolute bottom-0 end-0 m-2 text-dark opacity-10 decor-icon"></i>
      </div>

      <div class="card-right">
        <h3 class="register-title">TẠO TÀI KHOẢN</h3>
        <p class="register-subtitle">Vui lòng điền đầy đủ thông tin bên dưới</p>

        <form @submit.prevent="handleRegister">
          <div class="row g-3">
            <div class="col-md-6">
              <label class="brand-label">Tên đăng nhập</label>
              <input v-model="form.userName" required class="form-control brand-input" placeholder="User123" />
            </div>

            <div class="col-md-6">
              <label class="brand-label">Email</label>
              <input v-model="form.email" required type="email" class="form-control brand-input" placeholder="name@email.com" />
            </div>

            <div class="col-md-6">
              <label class="brand-label">Mật khẩu</label>
              <input v-model="form.password" required type="password" class="form-control brand-input" placeholder="••••••••" />
            </div>

            <div class="col-md-6">
              <label class="brand-label">Nhập lại mật khẩu</label>
              <input v-model="form.confirmPassword" required type="password" class="form-control brand-input" placeholder="••••••••" />
            </div>

            <div class="col-12">
              <label class="brand-label">Họ và tên</label>
              <input v-model="form.fullName" required class="form-control brand-input" placeholder="Nguyễn Văn A" />
            </div>

            <div class="col-md-5">
              <label class="brand-label">Số điện thoại</label>
              <input v-model="form.phoneNumber" required class="form-control brand-input" placeholder="098..." />
            </div>

            <div class="col-md-7">
              <label class="brand-label">Địa chỉ</label>
              <input v-model="form.address" required class="form-control brand-input" placeholder="Số nhà, đường, quận..." />
            </div>
          </div>

          <div v-if="error" class="text-danger small fw-bold mt-3">
            <i class="bi bi-exclamation-triangle-fill"></i> {{ error }}
          </div>

          <div class="mt-4">
            <button type="submit" class="btn btn-brand-orange" :disabled="isLoading">
              <span v-if="isLoading" class="spinner-border spinner-border-sm me-2"></span>
              {{ isLoading ? 'ĐANG KHỞI TẠO...' : 'ĐĂNG KÝ TÀI KHOẢN 🚀' }}
            </button>
          </div>
        </form>

        <div class="text-center mt-4">
          <p class="text-muted fw-bold small mb-0">
            Đã có tài khoản?
            <router-link to="/login" class="text-dark fw-bold text-decoration-underline hover-orange">Đăng nhập ngay</router-link>
          </p>
        </div>
      </div>

    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue';
import { useRouter } from 'vue-router';
import axios from 'axios';

const router = useRouter();
const isLoading = ref(false);
const error = ref('');

const form = ref({
  userName: '',
  email: '',
  password: '',
  confirmPassword: '',
  fullName: '',
  phoneNumber: '',
  address: ''
});

const handleRegister = async () => {
  error.value = '';
  
  // Kiểm tra mật khẩu khớp nhau trước khi gửi
  if (form.value.password !== form.value.confirmPassword) {
    error.value = "Mật khẩu nhập lại không khớp!";
    return;
  }

  isLoading.value = true;
  try {
    // Gửi data thẳng xuống Backend C#
    await axios.post('http://localhost:5266/api/Auth/Register', {
      fullName: form.value.fullName,
      email: form.value.email,
      password: form.value.password,
      phoneNumber: form.value.phoneNumber,
      address: form.value.address
    });
    
    alert("Đăng ký thành công! Chào mừng " + form.value.fullName);
    router.push('/login');
  } catch (err) {
    if (err.response && err.response.data && err.response.data.message) {
      error.value = err.response.data.message;
    } else {
      error.value = "Có lỗi đăng ký từ máy chủ, vui lòng thử lại!";
    }
  } finally {
    isLoading.value = false;
  }
};
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Be+Vietnam+Pro:wght@400;600;700;800;900&family=Rowdies:wght@300;400;700&display=swap');

.register-wrapper {
  min-height: 100vh;
  background-color: #FFF5E1;
  background-image: radial-gradient(#FFD0A8 2px, transparent 2px);
  background-size: 30px 30px;
  padding: 40px 20px;
}

.register-card {
  background: white;
  border: 3px solid #1A1A1A;
  border-radius: 28px;
  box-shadow: 12px 12px 0px #1A1A1A;
  overflow: hidden;
  max-width: 1100px;
  width: 100%;
  min-height: 700px;
  display: flex;
}

/* CỘT TRÁI */
.card-left {
  background-color: #FF5E00;
  width: 40%;
  padding: 40px;
  flex-direction: column;
  justify-content: center;
  align-items: center;
  position: relative;
  border-right: 3px solid #1A1A1A;
}

.brand-badge {
  background: #CCFF00;
  color: #1A1A1A;
  border: 2px solid #1A1A1A;
  padding: 8px 20px;
  border-radius: 50px;
  font-family: 'Rowdies', cursive;
  position: absolute;
  top: 30px;
  left: 30px;
  box-shadow: 4px 4px 0px rgba(0,0,0,0.2);
}

.food-hero-img {
  max-width: 320px;
  border-radius: 20px;
  border: 3px solid #1A1A1A;
  transform: rotate(3deg);
  box-shadow: 10px 10px 0px rgba(0,0,0,0.15);
}

.text-stroke-bento {
  font-family: 'Rowdies', cursive;
  font-size: 3rem;
  line-height: 1;
  color: white;
  text-shadow: 3px 3px 0px #1A1A1A;
  text-align: center;
}

.decor-icon { font-size: 7rem; }

/* CỘT PHẢI */
.card-right {
  width: 60%;
  padding: 50px 70px;
  display: flex;
  flex-direction: column;
  justify-content: center;
}

.register-title {
  font-family: 'Rowdies', cursive;
  font-size: 3rem;
  color: #1A1A1A;
  line-height: 1;
}

.brand-label {
  font-weight: 800;
  text-transform: uppercase;
  font-size: 0.8rem;
  margin-bottom: 6px;
  color: #1A1A1A;
  display: block;
}

.brand-input {
  border: 2px solid #e0e0e0;
  border-radius: 12px;
  padding: 12px 15px;
  font-weight: 600;
  background-color: #f8f9fa;
  width: 100%;
}

.brand-input:focus {
  border-color: #1A1A1A;
  background-color: white;
  box-shadow: 4px 4px 0px #eee;
  outline: none;
}

.btn-brand-orange {
  background-color: #1A1A1A;
  color: white;
  font-family: 'Rowdies', cursive;
  font-size: 1.2rem;
  padding: 14px;
  border-radius: 50px;
  border: 2px solid #1A1A1A;
  width: 100%;
}

.btn-brand-orange:hover {
  background-color: #CCFF00;
  color: #1A1A1A;
  transform: translateY(-3px);
}

.hover-orange:hover { color: #FF5E00 !important; }

@media (max-width: 992px) {
  .register-card { flex-direction: column; }
  .card-left { display: none; }
  .card-right { width: 100%; padding: 40px 25px; }
}
</style>