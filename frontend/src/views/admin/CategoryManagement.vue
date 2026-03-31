<template>
  <div class="admin-category-container">
    <div class="d-flex justify-content-between align-items-center mb-4">
      <div>
        <h3 class="fw-bold font-chunk m-0">DANH MỤC MÓN ĂN 📁</h3>
        <p class="text-muted small fw-bold">Phân loại món ăn để khách hàng dễ tìm kiếm</p>
      </div>
      <button class="btn btn-dark rounded-pill px-4 fw-bold" @click="openModal">
        <i class="bi bi-plus-lg me-2"></i>THÊM DANH MỤC
      </button>
    </div>

    <div class="card border-0 shadow-sm rounded-4">
      <div class="table-responsive p-3">
        <table class="table table-hover align-middle">
          <thead class="bg-light text-muted small text-uppercase fw-bold">
            <tr>
              <th>ID</th>
              <th>Tên danh mục</th>
              <th>Mô tả</th>
              <th class="text-center">Thao tác</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="cat in categories" :key="cat.categoryId">
              <td class="fw-bold">#{{ cat.categoryId }}</td>
              <td class="fw-bold text-dark">{{ cat.name }}</td>
              <td class="text-muted small">{{ cat.description || 'Không có mô tả' }}</td>
              <td class="text-center">
                <button class="btn btn-sm btn-outline-primary border-0 me-2" @click="editCategory(cat)">
                  <i class="bi bi-pencil-square"></i>
                </button>
                <button class="btn btn-sm btn-outline-danger border-0" @click="deleteCategory(cat.categoryId)">
                  <i class="bi bi-trash"></i>
                </button>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>
  </div>
    <div v-if="showModal" class="modal-overlay d-flex align-items-center justify-content-center">
      <div class="modal-card bg-white rounded-4 shadow-lg p-4 w-50 border border-dark">
        <div class="d-flex justify-content-between align-items-center mb-4">
          <h4 class="font-chunk m-0">{{ isEdit ? 'CẬP NHẬT DANH MỤC' : 'THÊM MỚI' }}</h4>
          <button class="btn-close" @click="closeModal"></button>
        </div>
        <form @submit.prevent="saveCategory">
          <div class="mb-3">
            <label class="fw-bold small mb-1">Tên danh mục</label>
            <input v-model="currentCategory.name" type="text" class="form-control rounded-3" required />
          </div>
          <div class="mb-3">
            <label class="fw-bold small mb-1">Mô tả</label>
            <textarea v-model="currentCategory.description" class="form-control rounded-3" rows="3"></textarea>
          </div>
          <div class="text-end mt-4">
            <button type="button" class="btn btn-light border rounded-pill px-4 me-2" @click="closeModal">Hủy</button>
            <button type="submit" class="btn btn-dark rounded-pill px-4 fw-bold" :disabled="isLoading">
              <span v-if="isLoading" class="spinner-border spinner-border-sm me-2"></span>
              {{ isEdit ? 'CẬP NHẬT' : 'LƯU' }}
            </button>
          </div>
        </form>
      </div>
    </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import api from '../../stores/api';

const categories = ref([]);
const showModal = ref(false);
const isEdit = ref(false);
const isLoading = ref(false);
const currentCategory = ref({ categoryId: 0, name: '', description: '' });

const fetchCategories = async () => {
  try {
    const res = await api.get('/FoodCategories');
    categories.value = res.data;
  } catch (error) {
    console.error('Error fetching categories:', error);
  }
};

const openModal = () => {
  isEdit.value = false;
  currentCategory.value = { categoryId: 0, name: '', description: '' };
  showModal.value = true;
};

const editCategory = (cat) => {
  isEdit.value = true;
  currentCategory.value = { ...cat };
  showModal.value = true;
};

const closeModal = () => {
  showModal.value = false;
};

const saveCategory = async () => {
  isLoading.value = true;
  try {
    if (isEdit.value) {
      await api.put(`/FoodCategories/${currentCategory.value.categoryId}`, currentCategory.value);
    } else {
      await api.post('/FoodCategories', currentCategory.value);
    }
    await fetchCategories();
    closeModal();
  } catch (error) {
    console.error('Error saving category:', error);
    alert('Lỗi: ' + (error.response?.data?.message || error.message));
  } finally {
    isLoading.value = false;
  }
};

const deleteCategory = async (id) => {
  if (confirm('Bạn có chắc chắn muốn xóa danh mục này?')) {
    try {
      await api.delete(`/FoodCategories/${id}`);
      await fetchCategories();
    } catch (error) {
      console.error('Error deleting category:', error);
      alert('Không thể xóa danh mục đang có chứa món ăn!');
    }
  }
};

onMounted(fetchCategories);
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Rowdies:wght@700&family=Be+Vietnam+Pro:wght@400;700&display=swap');
.font-chunk { font-family: 'Rowdies', cursive; }
.admin-category-container { font-family: 'Be Vietnam Pro', sans-serif; animation: fadeIn 0.5s ease; }

.modal-overlay {
  position: fixed; top: 0; left: 0; width: 100%; height: 100%;
  background: rgba(0, 0, 0, 0.6); backdrop-filter: blur(5px);
  z-index: 9999;
}
.modal-card {
  border: 3px solid #1A1A1A; box-shadow: 10px 10px 0px #1A1A1A;
  animation: popIn 0.3s cubic-bezier(0.175, 0.885, 0.32, 1.275);
}
@keyframes popIn { from { transform: scale(0.8); opacity: 0; } to { transform: scale(1); opacity: 1; } }
@keyframes fadeIn { from { opacity: 0; transform: translateY(10px); } to { opacity: 1; transform: translateY(0); } }
.form-control { border: 2px solid #eee; padding: 10px; transition: all 0.2s; }
.form-control:focus { border-color: #FF5E00; box-shadow: none; }
</style>