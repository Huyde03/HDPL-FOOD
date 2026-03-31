<template>
  <div class="juicy-wrapper">
    
    <div class="container pt-4 mb-5">
      <div class="bento-card bg-cream p-5 position-relative overflow-hidden">
        <div class="row align-items-center position-relative z-index-2">
          <div class="col-lg-7">
            <span class="badge bg-white text-dark border border-dark rounded-pill px-3 py-2 font-sans fw-black mb-3 shadow-sm">
              👋 HELLO WORLD
            </span>
            <h1 class="display-3 font-chunk text-dark mb-4 lh-1">
              KHÔNG CHỈ LÀ ĐỒ ĂN <br>
              LÀ <span class="text-orange">PHONG CÁCH SỐNG</span>
            </h1>
            <p class="font-sans text-muted fs-5 mb-4 fw-medium" style="max-width: 90%;">
              Xuất phát từ những đêm cày code xuyên màn đêm với cái bụng đói meo. 
              HDPLFood ra đời để tiếp thêm "Mana" cho các chiến thần chạy deadline. 
              Nạp năng lượng - Chiến mọi dự án! 🚀
            </p>
            
            <div class="d-flex gap-3">
              <router-link to="/" class="btn-pill-orange">
                XEM MENU NGAY
              </router-link>
            </div>
          </div>
          
          <div class="col-lg-5 d-none d-lg-block position-relative">
            <img src="https://images.unsplash.com/photo-1555939594-58d7cb561ad1?auto=format&fit=crop&w=800&q=80" 
                 class="img-fluid hero-img hover-float" alt="Team Eating">
            
            <div class="position-absolute top-0 end-0 m-2 rotate-n3">
              <div class="bg-lime border-2 border-dark text-dark font-chunk shadow-sm p-3 rounded-circle text-center" style="width: 100px; height: 100px; display: flex; flex-direction: column; justify-content: center;">
                <span class="d-block fs-3">100%</span>
                <span class="d-block fs-6 font-sans fw-bold">TƯƠI</span>
              </div>
            </div>
          </div>
        </div>
        
        <div class="circle-decor bg-white opacity-50" style="width: 300px; height: 300px; bottom: -50px; right: -50px;"></div>
      </div>
    </div>

    <div class="container mb-5">
      <div class="row g-4">
        <div class="col-lg-6">
          <div class="bento-card bg-white border-2 border-dark border p-4 h-100 shadow-sm">
            <h3 class="font-chunk text-dark mb-3">SỨ MỆNH 🎯</h3>
            <p class="font-sans text-muted fs-5">
              Chúng mình tin rằng đồ ăn ngon là liều thuốc chữa lành tâm hồn tốt nhất. 
              Sứ mệnh của HDPLFood là mang đến những bữa ăn nóng hổi, vệ sinh và "ngập tràn topping" đến tận tay bạn trong thời gian ngắn nhất.
            </p>
            <div class="mt-4 p-3 bg-light rounded-4 border border-light">
              <div class="d-flex align-items-center gap-3 mb-2">
                <i class="bi bi-check-circle-fill text-success fs-4"></i>
                <span class="font-sans fw-bold text-dark">Nguyên liệu tươi sạch mỗi ngày</span>
              </div>
              <div class="d-flex align-items-center gap-3 mb-2">
                <i class="bi bi-check-circle-fill text-success fs-4"></i>
                <span class="font-sans fw-bold text-dark">Công thức độc quyền gây nghiện</span>
              </div>
              <div class="d-flex align-items-center gap-3">
                <i class="bi bi-check-circle-fill text-success fs-4"></i>
                <span class="font-sans fw-bold text-dark">Giao hàng tốc độ ánh sáng</span>
              </div>
            </div>
          </div>
        </div>

        <div class="col-lg-6">
          <div class="row g-4 h-100">
            <div class="col-md-6">
              <div class="bento-card bg-orange text-white p-4 h-100 text-center d-flex flex-column justify-content-center hover-lift">
                <i class="bi bi-emoji-heart-eyes-fill display-4 mb-2"></i>
                <h2 class="font-chunk display-4 mb-0">50K+</h2>
                <p class="font-sans fw-bold opacity-75">Khách hàng Happy</p>
              </div>
            </div>
            <div class="col-md-6">
              <div class="bento-card bg-lime text-dark p-4 h-100 text-center d-flex flex-column justify-content-center hover-lift">
                <i class="bi bi-lightning-charge-fill display-4 mb-2"></i>
                <h2 class="font-chunk display-4 mb-0">30p</h2>
                <p class="font-sans fw-bold opacity-75">Thời gian giao TB</p>
              </div>
            </div>
            <div class="col-12">
              <div class="bento-card bg-dark text-white p-4 d-flex align-items-center justify-content-between">
                <div>
                  <h4 class="font-chunk m-0">Đánh giá 5.0 ⭐</h4>
                  <small class="font-sans text-white-50">Trên mọi nền tảng</small>
                </div>
                <div class="d-flex">
                  <i class="bi bi-star-fill text-warning fs-3 me-1"></i>
                  <i class="bi bi-star-fill text-warning fs-3 me-1"></i>
                  <i class="bi bi-star-fill text-warning fs-3 me-1"></i>
                  <i class="bi bi-star-fill text-warning fs-3 me-1"></i>
                  <i class="bi bi-star-fill text-warning fs-3"></i>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <div class="container pb-5">
      <div class="bento-card bg-light p-5 text-center position-relative overflow-hidden border-2 border-dark border">
        <div class="position-relative z-index-2">
          <h2 class="font-chunk text-dark mb-3">CẦN HỖ TRỢ HOẶC ĐẶT TIỆC? 🤙</h2>
          <p class="font-sans text-muted mb-4">Đội ngũ CSKH của chúng mình luôn trực chiến 24/7 để lắng nghe bạn.</p>
          
          <div class="d-flex justify-content-center gap-3 flex-wrap">
            <a href="mailto:support@hdplfood.com" class="btn-pill-white border-2 border-dark text-dark">
              <i class="bi bi-envelope-fill me-2"></i> GỬI EMAIL
            </a>
            <a href="tel:0123456789" class="btn-pill-orange">
              <i class="bi bi-telephone-fill me-2"></i> GỌI HOTLINE
            </a>
          </div>
        </div>
        
        <div class="circle-decor bg-orange opacity-10" style="width: 200px; height: 200px; top: -50px; left: -50px;"></div>
        <div class="circle-decor bg-lime opacity-25" style="width: 150px; height: 150px; bottom: -30px; right: -30px;"></div>
      </div>
    </div>

  </div>
</template>

<script setup>
// Không cần logic phức tạp cho trang giới thiệu tĩnh này
</script>

<style scoped>
/* Import Fonts: Kanit cho tiêu đề (theo css gốc) và Outfit cho văn bản */
@import url('https://fonts.googleapis.com/css2?family=Kanit:wght@900&family=Outfit:wght@400;500;700;800;900&display=swap');
@import url('https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css');

.juicy-wrapper {
  background-color: #FAFAFA;
  font-family: 'Outfit', sans-serif;
}

/* Fonts */
.font-chunk { font-family: 'Kanit', sans-serif; font-weight: 900; letter-spacing: -0.5px; }
.font-sans { font-family: 'Outfit', sans-serif; }
.fw-black { font-weight: 900; }

/* Trực tiếp sử dụng mã màu thay vì biến :root để tránh lỗi tàng hình */
.bg-cream { background-color: #FFF5E1 !important; }
.bg-orange { background-color: #FF5E00 !important; }
.bg-lime { background-color: #CCFF00 !important; }
.text-orange { color: #FF5E00 !important; }

/* Cards */
.bento-card { border-radius: 24px; transition: transform 0.3s; }
.hover-lift:hover { transform: translateY(-5px); }

/* Buttons */
.btn-pill-orange {
  background: #FF5E00; color: white;
  padding: 12px 30px; border-radius: 50px;
  font-weight: 800; text-decoration: none; font-family: 'Outfit', sans-serif;
  display: inline-block; transition: 0.2s; box-shadow: 0 5px 15px rgba(255, 94, 0, 0.3);
}
.btn-pill-orange:hover { transform: scale(1.05); color: white; }

.btn-pill-white {
  background: white; color: #1A1A1A;
  padding: 12px 30px; border-radius: 50px;
  font-weight: 800; text-decoration: none; font-family: 'Outfit', sans-serif;
  display: inline-block; transition: 0.2s; box-shadow: 0 5px 10px rgba(0,0,0,0.1);
}
.btn-pill-white:hover { transform: scale(1.05); background-color: #f8f9fa; color: #1A1A1A; }

/* Images & Decor */
.hero-img { 
  height: 350px; 
  width: 350px; 
  object-fit: cover; 
  border-radius: 50%; 
  border: 4px solid #000; 
  filter: drop-shadow(0 20px 30px rgba(0,0,0,0.15));
  transition: transform 0.3s;
  background-color: #fff; 
}
.hover-float:hover { transform: translateY(-10px) rotate(3deg); }

.circle-decor { position: absolute; border-radius: 50%; pointer-events: none; }
.rotate-n3 { transform: rotate(-3deg); }
.z-index-2 { z-index: 2; }
</style>