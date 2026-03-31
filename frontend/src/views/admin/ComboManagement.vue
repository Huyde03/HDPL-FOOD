<template>
  <div class="admin-combo-container">
    <div class="mb-4 d-flex justify-content-between align-items-center">
      <div>
        <h3 class="fw-bold font-chunk m-0">QUẢN LÝ COMBO 🍱</h3>
        <p class="text-muted small fw-bold">Tạo các gói món ăn với giá ưu đãi</p>
      </div>
      <button class="btn btn-dark rounded-pill px-4 fw-bold shadow-sm" @click="openModal">
        <i class="bi bi-plus-lg me-2"></i>TẠO COMBO MỚI
      </button>
    </div>

    <div class="row g-4">
      <div v-if="combos.length === 0" class="col-12 text-center text-muted py-5">
        <p>Chưa có combo nào. Hãy tạo mới!</p>
      </div>
      <div v-for="combo in combos" :key="combo.comboId" class="col-md-6 col-lg-4">
        <div class="card border-dark border-3 rounded-4 overflow-hidden h-100 bento-card shadow">
          <img :src="getImageUrl(combo.imageUrl)" class="card-img-top border-bottom border-3 border-dark object-fit-cover" alt="Combo" style="height: 200px">
          <div class="card-body d-flex flex-column">
            <h5 class="fw-bold font-chunk">{{ combo.name }}</h5>
            <p class="text-muted small mb-3 flex-grow-1">{{ combo.description }}</p>
            <div class="d-flex justify-content-between align-items-center mt-auto">
              <span class="fs-4 fw-bold text-orange">{{ combo.price.toLocaleString() }}₫</span>
              <div class="btn-group">
                <button class="btn btn-sm btn-outline-dark rounded-pill me-2 px-3" @click="editCombo(combo)">Sửa</button>
                <button class="btn btn-sm btn-danger rounded-pill px-3" @click="deleteCombo(combo.comboId)">Xóa</button>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- Modal -->
    <div v-if="showModal" class="modal-overlay d-flex align-items-center justify-content-center">
      <div class="modal-card bg-white rounded-4 shadow-lg p-4 w-50 border border-dark" style="max-height: 90vh; overflow-y: auto;">
        <div class="d-flex justify-content-between align-items-center mb-4">
          <h4 class="font-chunk m-0">{{ isEdit ? 'CẬP NHẬT COMBO' : 'THÊM COMBO' }}</h4>
          <button class="btn-close" @click="closeModal"></button>
        </div>

        <form @submit.prevent="saveCombo">
          <div class="row">
            <div class="col-md-6 mb-3">
              <label class="fw-bold small mb-1">Tên Combo</label>
              <input v-model="currentCombo.name" type="text" class="form-control rounded-3" required>
            </div>
            <div class="col-md-6 mb-3">
              <label class="fw-bold small mb-1">Giá bán (VNĐ)</label>
              <input v-model="currentCombo.price" type="number" class="form-control rounded-3" required>
            </div>
            <div class="col-12 mb-3">
              <label class="fw-bold small mb-1">Mô tả</label>
              <textarea v-model="currentCombo.description" class="form-control rounded-3" rows="2"></textarea>
            </div>
            <div class="col-12 mb-3">
              <label class="fw-bold small mb-1">Hình ảnh Combo</label>
              <div class="upload-box border-dashed rounded-4 p-3 text-center position-relative">
                <img v-if="imagePreview" :src="imagePreview" class="img-preview mb-2 rounded-3">
                <div v-else class="text-muted py-3">
                  <i class="bi bi-cloud-arrow-up fs-1"></i>
                  <p class="small mb-0">Nhấn để chọn ảnh</p>
                </div>
                <input type="file" @change="onFileSelected" class="file-input-overlay" accept="image/*">
              </div>
            </div>
          </div>

          <!-- Quản lý món ăn trong Combo -->
          <div class="mb-3 p-3 bg-light rounded-3 border border-2 border-dark">
            <h6 class="font-chunk mb-3">Món ăn trong Combo</h6>
            
            <div class="d-flex gap-2 mb-3">
              <select v-model="selectedFoodToAdd" class="form-select border-2">
                <option :value="null">-- Chọn món ăn --</option>
                <option v-for="food in availableFoods" :key="food.foodItemId" :value="food.foodItemId">
                  {{ food.name }} - {{ food.price.toLocaleString() }}₫
                </option>
              </select>
              <input v-model.number="quantityToAdd" type="number" class="form-control w-25 border-2" min="1" placeholder="SL">
              <button type="button" class="btn btn-dark" @click="addFoodToCombo">Thêm</button>
            </div>

            <div v-if="comboItems.length === 0" class="text-muted small text-center my-2">Chưa có món nào</div>
            <ul class="list-group list-group-flush border-top pt-2">
              <li v-for="(item, index) in comboItems" :key="index" class="list-group-item bg-transparent d-flex justify-content-between align-items-center px-0">
                <span><span class="fw-bold">x{{ item.quantity }}</span> {{ getFoodName(item.foodItemId) }}</span>
                <button type="button" class="btn btn-sm btn-outline-danger border-0" @click="removeFoodFromCombo(index)"><i class="bi bi-x-lg"></i></button>
              </li>
            </ul>
          </div>

          <div class="text-end mt-3">
            <button type="button" class="btn btn-light border rounded-pill px-4 me-2" @click="closeModal">Hủy</button>
            <button type="submit" class="btn btn-dark rounded-pill px-4 fw-bold" :disabled="isLoading">
              <span v-if="isLoading" class="spinner-border spinner-border-sm me-2"></span>
              {{ isEdit ? 'CẬP NHẬT' : 'LƯU' }}
            </button>
          </div>
        </form>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import api from '../../stores/api';

const combos = ref([]);
const availableFoods = ref([]);
const showModal = ref(false);
const isEdit = ref(false);
const isLoading = ref(false);
const selectedFile = ref(null);
const imagePreview = ref(null);

const selectedFoodToAdd = ref(null);
const quantityToAdd = ref(1);

const currentCombo = ref({ comboId: 0, name: '', price: 0, description: '', isActive: true });
const comboItems = ref([]); // Danh sách các item ({foodItemId, quantity})

const getImageUrl = (url) => {
  if (!url) return '/default-food.png';
  if (url.startsWith('http') || url.startsWith('blob:')) return url;
  if (url.includes('/images/')) return url.startsWith('/') ? `http://localhost:5266${url}` : `http://localhost:5266/${url}`;
  return url.startsWith('/') ? `http://localhost:5266/images${url}` : `http://localhost:5266/images/${url}`;
};

const fetchCombos = async () => {
  try {
    const res = await api.get('/Combos');
    combos.value = res.data;
  } catch (error) { console.error(error); }
};

const fetchFoods = async () => {
  try {
    const res = await api.get('/FoodItems');
    availableFoods.value = res.data;
  } catch (error) { console.error(error); }
};

const getFoodName = (id) => {
  const f = availableFoods.value.find(x => x.foodItemId === id);
  return f ? f.name : `Món #${id}`;
};

const onFileSelected = (event) => {
  const file = event.target.files[0];
  if (file) {
    selectedFile.value = file;
    imagePreview.value = URL.createObjectURL(file);
  }
};

const addFoodToCombo = () => {
  if (selectedFoodToAdd.value && quantityToAdd.value > 0) {
    const existing = comboItems.value.find(x => x.foodItemId === selectedFoodToAdd.value);
    if (existing) {
      existing.quantity += quantityToAdd.value;
    } else {
      comboItems.value.push({ foodItemId: selectedFoodToAdd.value, quantity: quantityToAdd.value });
    }
    selectedFoodToAdd.value = null;
    quantityToAdd.value = 1;
  }
};

const removeFoodFromCombo = (index) => {
  comboItems.value.splice(index, 1);
};

const openModal = () => {
  isEdit.value = false;
  currentCombo.value = { comboId: 0, name: '', price: 0, description: '', isActive: true };
  comboItems.value = [];
  imagePreview.value = null;
  selectedFile.value = null;
  showModal.value = true;
};

const editCombo = async (combo) => {
  isEdit.value = true;
  currentCombo.value = { ...combo };
  imagePreview.value = combo.imageUrl ? getImageUrl(combo.imageUrl) : null;
  selectedFile.value = null;
  
  try {
    const res = await api.get(`/Combos/${combo.comboId}`);
    comboItems.value = res.data.items ? res.data.items.map(x => ({ foodItemId: x.foodItemId, quantity: x.quantity })) : [];
  } catch (e) { console.error(e); }

  showModal.value = true;
};

const closeModal = () => {
  showModal.value = false;
  imagePreview.value = null;
  selectedFile.value = null;
};

const saveCombo = async () => {
  if (comboItems.value.length === 0) {
    alert("Vui lòng thêm ít nhất 1 món ăn vào Combo.");
    return;
  }

  isLoading.value = true;
  try {
    const formData = new FormData();
    formData.append('Name', currentCombo.value.name);
    formData.append('Price', Number(currentCombo.value.price));
    formData.append('Description', currentCombo.value.description || '');
    formData.append('IsActive', currentCombo.value.isActive);
    
    // Gửi danh sách ComboItems dạng JSON string vì Backend (CombosController) đang nhận `ComboItemsJson`
    formData.append('ComboItemsJson', JSON.stringify(comboItems.value));

    if (selectedFile.value) {
      formData.append('ImageFile', selectedFile.value);
    }

    const config = { headers: { 'Content-Type': 'multipart/form-data' } };

    if (isEdit.value) {
      await api.put(`/Combos/${currentCombo.value.comboId}`, formData, config);
    } else {
      await api.post('/Combos', formData, config);
    }
    await fetchCombos();
    closeModal();
  } catch (error) {
    console.error(error);
    alert('Lỗi: ' + (error.response?.data?.message || 'Có lỗi khi lưu Combo'));
  } finally {
    isLoading.value = false;
  }
};

const deleteCombo = async (id) => {
  if (confirm('Xóa combo này?')) {
    try {
      await api.delete(`/Combos/${id}`);
      await fetchCombos();
    } catch (e) {
      console.error(e);
      alert('Không thể xóa combo này!');
    }
  }
};

onMounted(() => {
  fetchCombos();
  fetchFoods();
});
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Rowdies:wght@700&family=Be+Vietnam+Pro:wght@400;700&display=swap');
.font-chunk { font-family: 'Rowdies', cursive; }
.text-orange { color: #FF5E00; }
.admin-combo-container { font-family: 'Be Vietnam Pro', sans-serif; animation: fadeIn 0.5s ease; }
.bento-card { transition: transform 0.2s; }
.bento-card:hover { transform: translateY(-5px); }
.modal-overlay { position: fixed; top: 0; left: 0; width: 100%; height: 100%; background: rgba(0,0,0,0.6); backdrop-filter: blur(5px); z-index: 9999; }
.modal-card { border: 3px solid #1A1A1A; box-shadow: 10px 10px 0px #1A1A1A; animation: popIn 0.3s; }
@keyframes popIn { from { transform: scale(0.8); opacity: 0; } to { transform: scale(1); opacity: 1; } }
@keyframes fadeIn { from { opacity: 0; transform: translateY(10px); } to { opacity: 1; transform: translateY(0); } }
.form-control, .form-select { border: 2px solid #eee; transition: all 0.2s; }
.form-control:focus, .form-select:focus { border-color: #FF5E00; box-shadow: none; }
.upload-box { border: 2px dashed #dee2e6; cursor: pointer; background: #f8f9fa; }
.upload-box:hover { border-color: #FF5E00; background: #fff5e6; }
.file-input-overlay { position: absolute; top: 0; left: 0; width: 100%; height: 100%; opacity: 0; cursor: pointer; }
.img-preview { max-width: 100%; max-height: 150px; border: 2px solid #1A1A1A; }
</style>