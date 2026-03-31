<template>
  <div class="juicy-wrapper">
    
    <div class="container pt-4 mb-5">
      <div class="bento-card bg-cream p-5 position-relative overflow-hidden text-center">
        <div class="position-relative z-index-2" style="max-width: 800px; margin: 0 auto;">
          <span class="badge bg-white text-dark border border-dark rounded-pill px-3 py-2 font-sans fw-black mb-3 shadow-sm text-uppercase">
            👋 WE ARE HERE FOR YOU
          </span>
          <h1 class="display-3 font-chunk text-dark mb-4 lh-1">
            LIÊN HỆ VỚI <br> <span class="text-orange">HDPL FOOD</span>
          </h1>
          <p class="font-sans text-muted fs-5 mb-0 fw-medium">
            Cần hỗ trợ, góp ý hay chỉ đơn giản là muốn khen đồ ăn ngon? <br>
            Đừng ngần ngại nhắn tin hoặc gọi điện ngay cho tụi mình nhé! 👇
          </p>
        </div>
        
        <div class="circle-decor bg-white opacity-50" style="width: 200px; height: 200px; top: -50px; left: -50px;"></div>
        <div class="circle-decor bg-orange opacity-10" style="width: 300px; height: 300px; bottom: -100px; right: -50px;"></div>
      </div>
    </div>

    <div class="container pb-5">
      <div class="row g-4">
        
        <div class="col-lg-7">
          <div class="bento-card bg-white border-2 border-dark border p-4 p-md-5 h-100 shadow-sm">
            <div class="d-flex align-items-center justify-content-between mb-4">
              <h3 class="font-chunk text-dark m-0">GỬI LỜI NHẮN ✍️</h3>
              <div class="bg-lime rounded-circle p-2 border border-dark shadow-sm">
                <i class="bi bi-send-fill fs-4 text-dark"></i>
              </div>
            </div>
            
            <form @submit.prevent="submitContactForm">
              <div class="row g-4">
                <div class="col-md-6">
                  <label class="font-sans fw-bold mb-2 text-dark">Họ tên</label>
                  <input v-model="formData.name" required type="text" class="form-control bento-input font-sans" placeholder="VD: Chiến Thần Review..." />
                </div>
                <div class="col-md-6">
                  <label class="font-sans fw-bold mb-2 text-dark">Email</label>
                  <input v-model="formData.email" required type="email" class="form-control bento-input font-sans" placeholder="name@example.com" />
                </div>
                <div class="col-12">
                  <label class="font-sans fw-bold mb-2 text-dark">Nội dung</label>
                  <textarea v-model="formData.message" required rows="5" class="form-control bento-input font-sans" placeholder="Bạn muốn nhắn nhủ điều gì?"></textarea>
                </div>
                <div class="col-12 pt-2">
                  <button type="submit" class="btn-pill-orange w-100 py-3 fs-5 shadow-sm">
                    GỬI NGAY 🚀
                  </button>
                </div>
              </div>
            </form>
          </div>
        </div>

        <div class="col-lg-5">
          <div class="d-flex flex-column gap-4 h-100">
            
            <div class="bento-card bg-orange p-4 d-flex align-items-center justify-content-between hover-lift text-white border-2 border-dark border">
              <div>
                <small class="font-sans fw-bold opacity-75 text-uppercase">Hotline 24/7</small>
                <h3 class="font-chunk mb-0 mt-1">0123 456 789</h3>
              </div>
              <div class="bg-white text-orange rounded-circle p-3 shadow-sm" style="width: 60px; height: 60px; display: flex; align-items: center; justify-content: center;">
                <i class="bi bi-telephone-fill fs-3"></i>
              </div>
            </div>

            <div class="bento-card bg-lime p-4 d-flex align-items-center justify-content-between hover-lift text-dark border-2 border-dark border">
              <div>
                <small class="font-sans fw-bold opacity-75 text-uppercase">Email Hỗ trợ</small>
                <h4 class="font-chunk mb-0 mt-1 text-break">support@hdpl.com</h4>
              </div>
              <div class="bg-white text-dark rounded-circle p-3 shadow-sm border border-dark" style="width: 60px; height: 60px; display: flex; align-items: center; justify-content: center;">
                <i class="bi bi-envelope-fill fs-3"></i>
              </div>
            </div>

            <div class="bento-card bg-white p-4 border-2 border-dark border">
              <div class="d-flex align-items-center gap-3 mb-3">
                <i class="bi bi-geo-alt-fill fs-3 text-orange"></i>
                <h5 class="font-chunk m-0 text-dark">TRỤ SỞ CHÍNH</h5>
              </div>
              <p class="font-sans fw-bold text-muted fs-5 mb-0">
                123 Đường FastFood, Quận MVC,<br>TP. Hồ Chí Minh
              </p>
            </div>

            <div class="bento-card bg-dark p-4 text-center border-2 border-dark border mt-auto">
              <h5 class="font-chunk text-white mb-3">KẾT NỐI VỚI TỤI MÌNH</h5>
              <div class="d-flex justify-content-center gap-3">
                <a href="#" class="btn-social bg-white text-dark"><i class="bi bi-facebook"></i></a>
                <a href="#" class="btn-social bg-white text-dark"><i class="bi bi-instagram"></i></a>
                <a href="#" class="btn-social bg-white text-dark"><i class="bi bi-tiktok"></i></a>
              </div>
            </div>

          </div>
        </div>

      </div>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue';

// Khởi tạo state cho Form
const formData = ref({
  name: '',
  email: '',
  message: ''
});

// Hàm xử lý khi nhấn "GỬI NGAY"
const submitContactForm = () => {
  // Demo thông báo thành công
  alert(`Cảm ơn ${formData.value.name}! Lời nhắn của bạn đã được ghi nhận.`);
  
  // Sau khi gửi, có thể gọi API Backend ở đây
  // Xóa trắng form sau khi gửi
  formData.value = {
    name: '',
    email: '',
    message: ''
  };
};
</script>

<style scoped>
/* Đồng bộ Font chữ Thuần Việt */
@import url('https://fonts.googleapis.com/css2?family=Be+Vietnam+Pro:wght@400;500;600;700;900&family=Rowdies:wght@300;400;700&display=swap');
@import url('https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css');

.juicy-wrapper {
  background-color: #FAFAFA;
  font-family: 'Be Vietnam Pro', sans-serif;
}

/* Fonts */
.font-chunk { font-family: 'Rowdies', cursive; letter-spacing: 0.5px; }
.font-sans { font-family: 'Be Vietnam Pro', sans-serif; }
.fw-black { font-weight: 900; }

/* Colors (Sử dụng hex trực tiếp + !important để tránh lỗi CSS scoped) */
.bg-cream { background-color: #FFF5E1 !important; }
.bg-orange { background-color: #FF5E00 !important; }
.bg-lime { background-color: #CCFF00 !important; }
.text-orange { color: #FF5E00 !important; }

/* Cards */
.bento-card { border-radius: 24px; transition: transform 0.3s; }
.hover-lift:hover { transform: translateY(-3px); }

/* Inputs (Custom Style) */
.bento-input {
  border: 2px solid #EEE;
  border-radius: 12px;
  padding: 12px 15px;
  font-weight: 600;
  background-color: #FAFAFA;
  transition: all 0.2s;
}
.bento-input:focus {
  background-color: #fff;
  border-color: #FF5E00;
  box-shadow: 0 0 0 4px rgba(255, 94, 0, 0.1);
  outline: none;
  color: #1A1A1A;
}

/* Buttons */
.btn-pill-orange {
  background: #FF5E00; color: white;
  padding: 12px 30px; border-radius: 50px; border: none;
  font-weight: 800; font-family: 'Be Vietnam Pro', sans-serif;
  transition: 0.2s;
}
.btn-pill-orange:hover { transform: scale(1.02); background-color: #e65500; color: white; }

.btn-social {
  width: 45px; height: 45px; border-radius: 50%;
  display: flex; align-items: center; justify-content: center;
  font-size: 1.2rem; transition: 0.2s;
  border: 2px solid transparent;
  text-decoration: none;
}
.btn-social:hover { transform: scale(1.1); background-color: #CCFF00 !important; }

/* Decor */
.circle-decor { position: absolute; border-radius: 50%; pointer-events: none; }
.z-index-2 { z-index: 2; }
</style>