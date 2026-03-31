<template>
  <div class="admin-food-container">
    <div class="d-flex justify-content-between align-items-center mb-4">
      <div>
        <h3 class="fw-bold font-chunk m-0">QUẢN LÝ MÓN ĂN 🍗</h3>
        <p class="text-muted small fw-bold">Danh sách các món ăn hiện có trên hệ thống</p>
      </div>
      <button class="btn btn-dark rounded-pill px-4 fw-bold shadow-sm" @click="openCreateModal">
        <i class="bi bi-plus-lg me-2"></i>THÊM MÓN MỚI
      </button>
    </div>

    <div class="card border-0 shadow-sm rounded-4">
      <div class="table-responsive p-3">
        <table class="table table-hover align-middle">
          <thead class="bg-light">
            <tr class="text-muted small text-uppercase fw-bold">
              <th>Ảnh</th>
              <th>Tên món</th>
              <th>Loại</th>
              <th>Giá bán</th>
              <th>Trạng thái</th>
              <th class="text-center">Thao tác</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="item in foods" :key="item.foodItemId">
              <td>
                <img :src="getImageUrl(item.imageUrl)" 
                     width="55" height="55" 
                     class="rounded-3 border object-fit-cover shadow-sm">
              </td>
              <td>
                <div class="fw-bold text-dark">{{ item.name }}</div>
                <small class="text-muted">ID: #{{ item.foodItemId }}</small>
              </td>
              <td>
                <span v-if="item.category" class="badge bg-light text-dark border rounded-pill px-3">
                  {{ item.category.name }}
                </span>
                <span v-else class="text-muted small italic">Chưa phân loại</span>
              </td>
              <td>
                <span class="text-orange fw-bold">{{ formatPrice(item.price) }}</span>
              </td>
              <td>
                <div class="form-check form-switch">
                  <input class="form-check-input" type="checkbox" :checked="item.isActive" 
                         @change="toggleStatus(item)">
                </div>
              </td>
              <td class="text-center">
                <button class="btn btn-sm btn-outline-primary border-0 me-2" title="Sửa" @click="editItem(item)">
                  <i class="bi bi-pencil-square"></i>
                </button>
                <button class="btn btn-sm btn-outline-danger border-0" title="Xóa" @click="confirmDelete(item)">
                  <i class="bi bi-trash"></i>
                </button>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>

    <div v-if="showModal" class="modal-overlay d-flex align-items-center justify-content-center">
      <div class="modal-card bg-white rounded-4 shadow-lg p-4 w-50 border border-dark">
        <div class="d-flex justify-content-between align-items-center mb-4">
          <h4 class="font-chunk m-0">{{ isEdit ? 'CẬP NHẬT MÓN' : 'THÊM MÓN MỚI' }}</h4>
          <button class="btn-close" @click="closeModal"></button>
        </div>

        <form @submit.prevent="saveFood">
          <div class="row">
            <div class="col-md-6 mb-3">
              <label class="fw-bold small mb-1">Tên món ăn</label>
              <input v-model="currentFood.name" type="text" class="form-control rounded-3" required placeholder="Gà Rán, Burger...">
            </div>
            <div class="col-md-6 mb-3">
              <label class="fw-bold small mb-1">Danh mục</label>
              <select v-model.number="currentFood.categoryId" class="form-select rounded-3 shadow-sm border-2">
                <option disabled value="">--- Chọn danh mục ---</option>
                <option v-for="cat in categories" :key="cat.categoryId" :value="cat.categoryId">
                  {{ cat.name }}
                </option>
              </select>
            </div>
            <div class="col-md-6 mb-3">
              <label class="fw-bold small mb-1">Giá bán (VNĐ)</label>
              <input v-model="currentFood.price" type="number" class="form-control rounded-3" required>
            </div>
            
            <div class="col-12 mb-3">
              <label class="fw-bold small mb-1">Hình ảnh món ăn</label>
              <div class="upload-box border-dashed rounded-4 p-3 text-center position-relative">
                <img v-if="imagePreview" :src="imagePreview" class="img-preview mb-2 rounded-3">
                <div v-else class="text-muted py-3">
                  <i class="bi bi-cloud-arrow-up fs-1"></i>
                  <p class="small mb-0">Nhấn để chọn ảnh từ máy tính</p>
                </div>
                <input type="file" @change="onFileSelected" class="file-input-overlay" accept="image/*">
              </div>
            </div>

            <div class="col-12 mb-3">
              <label class="fw-bold small mb-1">Mô tả món ăn</label>
              <textarea v-model="currentFood.description" class="form-control rounded-3" rows="3"></textarea>
            </div>
          </div>

          <div class="text-end mt-3 gap-2 d-flex justify-content-end">
            <button type="button" class="btn btn-light border rounded-pill px-4" @click="closeModal">Hủy</button>
            <button type="submit" class="btn btn-dark rounded-pill px-4 fw-bold">
              {{ isEdit ? 'CẬP NHẬT NGAY' : 'LƯU MÓN ĂN' }}
            </button>
          </div>
        </form>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import axios from 'axios';

// --- STATE ---
const foods = ref([]);
const categories = ref([]);
const showModal = ref(false);
const isEdit = ref(false);
const isLoading = ref(false);

// Biến bổ sung cho phần Upload
const selectedFile = ref(null);
const imagePreview = ref(null);

const currentFood = ref({
  foodItemId: 0,
  name: '',
  price: 0,
  categoryId: '',
  imageUrl: '',
  description: '',
  isActive: true
});

// --- HELPER ---
const getImageUrl = (url) => {
  if (!url) return '/default-food.png';
  if (url.startsWith('http') || url.startsWith('blob:')) return url;
  if (url.includes('/images/')) return url.startsWith('/') ? `http://localhost:5266${url}` : `http://localhost:5266/${url}`;
  return url.startsWith('/') ? `http://localhost:5266/images${url}` : `http://localhost:5266/images/${url}`;
};

// --- API CALLS ---
const fetchFoods = async () => {
  try {
    const response = await axios.get('http://localhost:5266/api/FoodItems');
    foods.value = response.data;
  } catch (error) {
    console.error("Lỗi lấy danh sách món:", error);
  }
};

const fetchCategories = async () => {
  try {
    const response = await axios.get('http://localhost:5266/api/FoodCategories');
    categories.value = response.data;
  } catch (error) {
    console.error("Lỗi lấy danh mục:", error);
  }
};

// --- LOGIC XỬ LÝ FILE ---
const onFileSelected = (event) => {
  const file = event.target.files[0];
  if (file) {
    selectedFile.value = file;
    // Tạo đường dẫn tạm để Huy xem trước ảnh ngay trên Modal
    imagePreview.value = URL.createObjectURL(file);
  }
};

const formatPrice = (p) => p?.toLocaleString('vi-VN') + '₫';

const openCreateModal = () => {
  isEdit.value = false;
  currentFood.value = { 
    foodItemId: 0, 
    name: '', 
    price: 0, 
    // Lấy ID của danh mục đầu tiên, nếu chưa có thì để mặc định là 1 (kiểu số)
    categoryId: categories.value.length > 0 ? categories.value[0].id : 1, 
    imageUrl: '', 
    description: '', 
    isActive: true 
  };
  imagePreview.value = null;
  selectedFile.value = null;
  showModal.value = true;
};

const editItem = (item) => {
  isEdit.value = true;
  currentFood.value = { ...item };
  imagePreview.value = item.imageUrl ? getImageUrl(item.imageUrl) : null; // Hiển thị ảnh hiện tại từ Database
  selectedFile.value = null;
  showModal.value = true;
};

const closeModal = () => {
  showModal.value = false;
  imagePreview.value = null;
  selectedFile.value = null;
};

const saveFood = async () => {
  // 1. Kiểm tra nhanh dữ liệu đầu vào trước khi chạy xử lý nặng
  const catId = parseInt(currentFood.value.categoryId);
  
  // Nếu CategoryId không hợp lệ (NaN), dừng lại và báo lỗi ngay cho Huy
  if (isNaN(catId) || catId <= 0) {
    console.error("Lỗi: CategoryId đang là NaN hoặc không hợp lệ!", currentFood.value.categoryId);
    alert("Huy ơi, bạn chưa chọn Danh mục hợp lệ cho món ăn kìa! ⚠️");
    return;
  }

  isLoading.value = true;
  try {
    const formData = new FormData();
    
    // 2. Đóng gói dữ liệu vào FormData với Key viết hoa khớp FoodItemDto
    formData.append('Name', currentFood.value.name);
    formData.append('Price', Number(currentFood.value.price)); 
    formData.append('CategoryId', catId); // Đã ép kiểu an toàn ở trên
    formData.append('Description', currentFood.value.description || '');
    formData.append('IsActive', currentFood.value.isActive);
    
    // 3. Xử lý file ảnh gửi từ Vue
    if (selectedFile.value) {
      formData.append('ImageFile', selectedFile.value);
    }

    const config = { headers: { 'Content-Type': 'multipart/form-data' } };

    if (isEdit.value) {
      // Gọi API PUT để cập nhật món có ID tương ứng
      await axios.put(`http://localhost:5266/api/FoodItems/${currentFood.value.foodItemId}`, formData, config);
    } else {
      // Gọi API POST để thêm món mới vào SQL
      await axios.post('http://localhost:5266/api/FoodItems', formData, config);
    }

    await fetchFoods(); // Tải lại bảng để cập nhật ảnh mới
    closeModal();
    alert("Lưu món ăn thành công rồi Huy ơi! 🍗📸");
  } catch (error) {
    // Nếu vẫn lỗi, Huy mở Object trong Console để xem trường nào báo đỏ
    console.log("Chi tiết lỗi từ Backend:", error.response?.data?.errors);
    alert("Vẫn gặp lỗi 400! Huy hãy kiểm tra lại Console (F12) nhé.");
  } finally {
    isLoading.value = false;
  }
};

const confirmDelete = async (item) => {
  if (confirm(`Xóa món "${item.name}"?`)) {
    try {
      await axios.delete(`http://localhost:5266/api/FoodItems/${item.foodItemId}`);
      await fetchFoods();
    } catch (error) {
      alert("Lỗi xóa dữ liệu!");
    }
  }
};

onMounted(() => {
  fetchFoods();
  fetchCategories();
});
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Rowdies:wght@700&family=Be+Vietnam+Pro:wght@400;700&display=swap');

.font-chunk { font-family: 'Rowdies', cursive; }
.text-orange { color: #FF5E00; }

/* Animation trang chính */
.admin-food-container { 
  animation: fadeIn 0.5s ease; 
  font-family: 'Be Vietnam Pro', sans-serif;
}

/* Modal Overlay */
.modal-overlay {
  position: fixed;
  top: 0; left: 0;
  width: 100%; height: 100%;
  background: rgba(0, 0, 0, 0.6);
  backdrop-filter: blur(5px); /* Làm mờ nền như các app hiện đại */
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 9999;
}

/* Modal Card */
.modal-card {
  background: white;
  width: 600px;
  max-width: 90%;
  border: 3px solid #1A1A1A;
  box-shadow: 10px 10px 0px #1A1A1A; /* Shadow kiểu Bento giống Login */
  animation: popIn 0.3s cubic-bezier(0.175, 0.885, 0.32, 1.275);
}

@keyframes popIn {
  from { transform: scale(0.8); opacity: 0; }
  to { transform: scale(1); opacity: 1; }
}

@keyframes fadeIn { 
  from { opacity: 0; transform: translateY(10px); } 
  to { opacity: 1; transform: translateY(0); } 
}

/* Tùy chỉnh input trong modal */
.form-control, .form-select {
  border: 2px solid #eee;
  padding: 10px;
  transition: all 0.2s;
}

.form-control:focus, .form-select:focus {
  border-color: #FF5E00;
  box-shadow: none;
}

.upload-box {
  border: 2px dashed #dee2e6;
  transition: all 0.3s;
  cursor: pointer;
  background-color: #f8f9fa;
}
.upload-box:hover {
  border-color: #FF5E00;
  background-color: #fff5e6;
}
.file-input-overlay {
  position: absolute;
  top: 0; left: 0; width: 100%; height: 100%;
  opacity: 0;
  cursor: pointer;
}
.img-preview {
  max-width: 100%;
  max-height: 150px;
  border: 2px solid #1A1A1A;
}
</style>