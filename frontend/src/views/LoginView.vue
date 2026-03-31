    <template>
  <div class="login-wrapper d-flex align-items-center justify-content-center">
    <div class="login-card">
      
      <div class="card-left d-none d-lg-flex">
        <div class="brand-badge">
          <i class="bi bi-egg-fried"></i> HDPL FOOD
        </div>

        <img src="https://images.unsplash.com/photo-1513104890138-7c749659a591?auto=format&fit=crop&w=600&q=80" 
             alt="Food" class="img-fluid mb-4 food-hero-img" />

        <h1 class="text-stroke-bento">BỮA NGON<br>TRỌN VỊ</h1>
        <p class="text-white text-center fw-bold px-4 mt-3 opacity-90">
          Đặt món ngay để nhận ưu đãi hấp dẫn mỗi ngày.
        </p>
        
        <i class="bi bi-flower1 position-absolute bottom-0 end-0 m-2 text-dark opacity-10 decor-icon"></i>
      </div>

      <div class="card-right">
        <h2 class="login-title">XIN CHÀO! 👋</h2>
        <p class="login-subtitle">Nhập thông tin để bắt đầu đặt hàng</p>

        <div v-if="successMessage" class="alert alert-success border-2 border-dark rounded-4 fw-bold text-center mb-4">
          {{ successMessage }}
        </div>

        <form @submit.prevent="handleLogin">
          <div class="mb-4">
            <label class="brand-label">Email đăng nhập</label>
            <div class="position-relative">
              <i class="bi bi-person-fill input-icon"></i>
              <input v-model="loginData.email" type="email" required class="form-control brand-input" placeholder="Email" />
            </div>
          </div>

          <div class="mb-3">
            <div class="d-flex justify-content-between">
              <label class="brand-label">Mật khẩu</label>
              <a href="#" class="small text-decoration-none text-muted fw-bold hover-orange">Quên mật khẩu?</a>
            </div>

            <div class="position-relative">
              <i class="bi bi-lock-fill input-icon"></i>
              <input v-model="loginData.password" :type="showPassword ? 'text' : 'password'" 
                     class="form-control brand-input" placeholder="••••••••" />
              
              <span class="position-absolute top-50 end-0 translate-middle-y me-3 cursor-pointer text-muted" 
                    @click="showPassword = !showPassword" style="cursor: pointer;">
                <i :class="showPassword ? 'bi bi-eye-fill text-orange' : 'bi bi-eye-slash-fill'"></i>
              </span>
            </div>
          </div>

          <button type="submit" class="btn btn-brand-orange mt-3" :disabled="isLoading">
            <span v-if="isLoading" class="spinner-border spinner-border-sm me-2"></span>
            {{ isLoading ? 'ĐANG XỬ LÝ...' : 'ĐĂNG NHẬP NGAY 🚀' }}
          </button>
        </form>

        <div class="text-center mt-5 position-relative">
          <hr class="border-secondary opacity-25">
          <span class="position-absolute top-50 start-50 translate-middle bg-white px-3 text-muted small fw-bold">Hoặc tiếp tục với</span>
        </div>

        <div class="d-flex justify-content-center gap-3 mt-4">
          <a href="#" class="social-btn-circle text-danger border-danger">
            <i class="bi bi-google"></i>
          </a>
          <a href="#" class="social-btn-circle text-primary border-primary">
            <i class="bi bi-facebook"></i>
          </a>
        </div>

        <div class="text-center mt-4 pt-2">
          <p class="text-muted fw-bold small mb-0">
            Chưa có tài khoản? 
            <router-link to="/register" class="text-dark fw-bold text-decoration-underline">Đăng ký ngay</router-link>
          </p>
        </div>
      </div>

    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue';
import { useRouter } from 'vue-router';
// 1. PHẢI IMPORT AUTH STORE
import { useAuthStore } from '../stores/auth'; 
import axios from 'axios';

const router = useRouter();
const authStore = useAuthStore(); // 2. KHỞI TẠO STORE

// --- BỔ SUNG CÁC BIẾN CÒN THIẾU Ở ĐÂY ---
const isLoading = ref(false); 
const showPassword = ref(false);
const successMessage = ref('');
// ----------------------------------------

const loginData = ref({ email: '', password: '' });

const handleLogin = async () => {
  try {
    const response = await axios.post('http://localhost:5266/api/Auth/Login', loginData.value);
    
    // Lấy đúng cấu trúc user và token từ Backend trả về
    const { user, token } = response.data;

    // Lưu vào Pinia Store
    authStore.login(user, token);

    // LOGIC QUYẾT ĐỊNH ROLE NẰM Ở ĐÂY:
    if (user.role === 'Admin') {
      router.push('/admin/dashboard');
    } else {
      router.push('/');
    }
  } catch (error) {
    alert("Đăng nhập thất bại!");
  }
};
</script>
<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Be+Vietnam+Pro:wght@400;600;700;800;900&family=Rowdies:wght@300;400;700&display=swap');

.login-wrapper {
  min-height: 100vh;
  background-color: #FFF5E1;
  background-image: radial-gradient(#FFD0A8 2px, transparent 2px);
  background-size: 30px 30px;
  padding: 40px 20px;
}

.login-card {
  background: white;
  border: 3px solid #1A1A1A;
  border-radius: 28px;
  box-shadow: 12px 12px 0px #1A1A1A;
  overflow: hidden;
  max-width: 1100px;
  width: 100%;
  min-height: 650px;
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
  font-weight: 700;
  position: absolute;
  top: 30px;
  left: 30px;
  box-shadow: 4px 4px 0px rgba(0,0,0,0.2);
}

.food-hero-img {
  max-width: 300px;
  border-radius: 20px;
  border: 3px solid #1A1A1A;
  transform: rotate(-5deg);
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

.decor-icon { font-size: 8rem; }

/* CỘT PHẢI */
.card-right {
  width: 60%;
  padding: 50px 70px;
  display: flex;
  flex-direction: column;
  justify-content: center;
}

.login-title {
  font-family: 'Rowdies', cursive;
  font-size: 3.5rem;
  color: #1A1A1A;
  line-height: 1;
}

.brand-label {
  font-weight: 800;
  text-transform: uppercase;
  font-size: 0.85rem;
  margin-bottom: 8px;
  color: #1A1A1A;
  display: block;
  font-family: 'Be Vietnam Pro', sans-serif;
}

.brand-input {
  border: 2px solid #e0e0e0;
  border-radius: 12px;
  padding: 14px 15px 14px 50px;
  font-weight: 600;
  background-color: #f8f9fa;
  width: 100%;
}

.input-icon {
  position: absolute;
  top: 50%;
  left: 18px;
  transform: translateY(-50%);
  color: #1A1A1A;
  font-size: 1.2rem;
  z-index: 2;
}

.btn-brand-orange {
  background-color: #1A1A1A;
  color: white;
  font-family: 'Rowdies', cursive;
  font-size: 1.2rem;
  padding: 16px;
  border-radius: 50px;
  border: 2px solid #1A1A1A;
  width: 100%;
}

.btn-brand-orange:hover {
  background-color: #CCFF00;
  color: #1A1A1A;
  transform: translateY(-3px);
}

.social-btn-circle {
  width: 55px; height: 55px;
  border-radius: 50%;
  border: 2px solid #1A1A1A;
  display: flex; align-items: center; justify-content: center;
  font-size: 1.5rem;
  background: white;
  text-decoration: none;
}

.text-orange { color: #FF5E00 !important; }

@media (max-width: 992px) {
  .login-card { flex-direction: column; max-width: 500px; }
  .card-left { display: none; }
  .card-right { width: 100%; padding: 40px 25px; }
}
</style>