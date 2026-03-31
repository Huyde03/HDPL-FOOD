<template>
  <div class="admin-voucher-container">
    <div class="d-flex justify-content-between align-items-center mb-4">
      <div>
        <h3 class="fw-bold font-chunk m-0">QUẢN LÝ VOUCHER 🎟️</h3>
        <p class="text-muted small fw-bold">Thêm, sửa, xóa mã giảm giá hệ thống</p>
      </div>
      <button class="btn btn-orange hw-bold px-4 rounded-pill shadow-sm text-white fw-bold" @click="openModal()">
        <i class="bi bi-plus-circle me-2"></i> Thêm Voucher
      </button>
    </div>

    <div class="card border-0 shadow-sm rounded-4">
      <div v-if="isLoading" class="p-5 text-center text-muted">
        <div class="spinner-border text-orange mb-3" role="status"></div>
        <div class="fw-bold fs-5">Đang tải dữ liệu...</div>
      </div>

      <div v-else-if="vouchers.length === 0" class="p-5 text-center text-muted fw-bold">
        Chưa có Voucher nào trong hệ thống.
      </div>

      <div v-else class="table-responsive p-3">
        <table class="table table-hover align-middle">
          <thead class="bg-light">
            <tr class="text-muted small text-uppercase fw-bold">
              <th>ID</th>
              <th>Mã Code</th>
              <th>Loại & Mức Giảm</th>
              <th>Đơn Tối Thiểu</th>
              <th>Lượt Dùng</th>
              <th>Hạn Sử Dụng</th>
              <th>Trạng Thái</th>
              <th class="text-center">Thao tác</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="item in vouchers" :key="item.voucherId">
              <td class="small fw-bold">#{{ item.voucherId }}</td>
              <td><span class="badge bg-dark fw-bold px-2 py-2">{{ item.code }}</span></td>
              <td>
                <div class="fw-bold text-orange">
                  {{ item.discountType === 'Fixed' ? formatPrice(item.discountValue) : item.discountValue + '%' }}
                </div>
                <small class="text-muted">{{ item.discountType }}</small>
              </td>
              <td class="fw-bold">{{ formatPrice(item.minOrderAmount) }}</td>
              <td>
                <div class="badge bg-white text-dark border">{{ item.usedCount }} / {{ item.maxUses }}</div>
              </td>
              <td>
                <div :class="{'text-danger fw-bold': new Date(item.expiryDate) < new Date(), 'fw-bold': true}">
                  {{ new Date(item.expiryDate).toLocaleDateString('vi-VN') }}
                </div>
              </td>
              <td>
                <div class="form-check form-switch d-inline-block">
                  <input class="form-check-input" type="checkbox" :checked="item.isActive" disabled>
                </div>
                <span :class="item.isActive ? 'text-success small fw-bold ms-1' : 'text-danger small fw-bold ms-1'">
                  {{ item.isActive ? 'Hoạt động' : 'Tạm khóa' }}
                </span>
              </td>
              <td class="text-center">
                <button class="btn btn-sm btn-outline-primary border-0 me-1" @click="openModal(item)">
                  <i class="bi bi-pencil-square"></i>
                </button>
                <button class="btn btn-sm btn-outline-danger border-0" @click="confirmDelete(item.voucherId)">
                  <i class="bi bi-trash-fill"></i>
                </button>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>

    <!-- Modal Form -->
    <div class="modal fade" id="voucherModal" tabindex="-1" aria-hidden="true">
      <div class="modal-dialog modal-dialog-centered">
        <div class="modal-content rounded-4 border-0 shadow">
          <div class="modal-header border-bottom-0 pb-0">
            <h5 class="modal-title fw-bold font-chunk">{{ isEdit ? 'Cập Nhật Voucher' : 'Thêm Voucher Mới' }}</h5>
            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
          </div>
          <div class="modal-body p-4">
            <form @submit.prevent="saveVoucher">
              <div class="mb-3">
                <label class="form-label small fw-bold text-muted">Mã Code (in hoa)</label>
                <input type="text" class="form-control fw-bold" v-model="formData.code" required style="text-transform: uppercase" placeholder="VD: GIAM50K">
              </div>

              <div class="row">
                <div class="col-6 mb-3">
                  <label class="form-label small fw-bold text-muted">Loại giảm giá</label>
                  <select class="form-select fw-bold" v-model="formData.discountType">
                    <option value="Fixed">VND (Cố định)</option>
                    <option value="Percent">% (Phần trăm)</option>
                  </select>
                </div>
                <div class="col-6 mb-3">
                  <label class="form-label small fw-bold text-muted">Mức giảm</label>
                  <input type="number" class="form-control" v-model="formData.discountValue" required min="1">
                </div>
              </div>

              <div class="mb-3">
                <label class="form-label small fw-bold text-muted">Đơn hàng tối thiểu (VNĐ)</label>
                <input type="number" class="form-control" v-model="formData.minOrderAmount" required min="0">
              </div>

              <div class="row">
                <div class="col-6 mb-3">
                  <label class="form-label small fw-bold text-muted">Số lượt áp dụng tối đa</label>
                  <input type="number" class="form-control" v-model="formData.maxUses" required min="1">
                </div>
                <div class="col-6 mb-3">
                  <label class="form-label small fw-bold text-muted">Ngày hết hạn</label>
                  <input type="date" class="form-control" v-model="formData.expiryDate" required>
                </div>
              </div>

              <div class="mb-3">
                <label class="form-label small fw-bold text-muted">Người dùng cụ thể (Tùy chọn)</label>
                <input type="text" class="form-control" v-model="formData.userId" placeholder="Nhập User Id nếu muốn tặng riêng...">
              </div>

              <div class="form-check form-switch mb-4">
                <input class="form-check-input" type="checkbox" id="isActive" v-model="formData.isActive">
                <label class="form-check-label fw-bold text-success" for="isActive">Kích hoạt mã chạy ngay</label>
              </div>

              <button type="submit" class="btn btn-orange w-100 fw-bold py-2 rounded-3 text-white" :disabled="isSaving">
                <span v-if="isSaving" class="spinner-border spinner-border-sm me-2"></span>
                {{ isEdit ? 'LƯU THAY ĐỔI' : 'TẠO MỚI' }}
              </button>
            </form>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import axios from 'axios';
import * as bootstrap from 'bootstrap';

const vouchers = ref([]);
const isLoading = ref(false);
const isSaving = ref(false);
const isEdit = ref(false);

const formData = ref({
  voucherId: 0,
  code: '',
  userId: null,
  discountType: 'Fixed',
  discountValue: 0,
  minOrderAmount: 0,
  expiryDate: '',
  isActive: true,
  maxUses: 100,
  usedCount: 0
});

let modalInstance = null;

const formatPrice = (price) => {
  return price.toLocaleString('vi-VN', { style: 'currency', currency: 'VND' });
};

const fetchVouchers = async () => {
  isLoading.value = true;
  try {
    const response = await axios.get('http://localhost:5266/api/Voucher');
    vouchers.value = response.data;
  } catch (error) {
    console.error("Lỗi tải danh sách voucher:", error);
  } finally {
    isLoading.value = false;
  }
};

const openModal = (item = null) => {
  if (item) {
    isEdit.value = true;
    formData.value = { 
      ...item, 
      userId: item.userId || '',
      expiryDate: item.expiryDate.split('T')[0] 
    };
  } else {
    isEdit.value = false;
    formData.value = {
      voucherId: 0,
      code: '',
      userId: '',
      discountType: 'Fixed',
      discountValue: 0,
      minOrderAmount: 0,
      expiryDate: new Date().toISOString().split('T')[0],
      isActive: true,
      maxUses: 100,
      usedCount: 0
    };
  }
  
  if (!modalInstance) {
    modalInstance = new bootstrap.Modal(document.getElementById('voucherModal'));
  }
  modalInstance.show();
};

const saveVoucher = async () => {
  isSaving.value = true;
  try {
    // Treat empty userId as null
    if (formData.value.userId === '') {
      formData.value.userId = null;
    }
    
    if (isEdit.value) {
      await axios.put(`http://localhost:5266/api/Voucher/${formData.value.voucherId}`, formData.value);
    } else {
      await axios.post('http://localhost:5266/api/Voucher', formData.value);
    }
    
    modalInstance.hide();
    fetchVouchers(); // Refresh list
  } catch (error) {
    console.error("Lỗi lưu voucher:", error);
    alert(error.response?.data?.message || 'Có lỗi xảy ra khi lưu voucher');
  } finally {
    isSaving.value = false;
  }
};

const confirmDelete = async (id) => {
  if (confirm("Chắc chắn muốn xóa khuyến mãi này? Mã đã gửi cho khách hàng có thể bị vô hiệu hóa.")) {
    try {
      await axios.delete(`http://localhost:5266/api/Voucher/${id}`);
      fetchVouchers();
    } catch (error) {
      console.error("Lỗi xóa voucher:", error);
      alert('Không thể xóa voucher!');
    }
  }
};

onMounted(() => {
  fetchVouchers();
});
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Be+Vietnam+Pro:wght@400;700;900&family=Rowdies:wght@700&display=swap');

.font-chunk { font-family: 'Rowdies', cursive; }
.text-orange { color: #FF5E00 !important; }
.bg-orange { background-color: #FF5E00 !important; }
.btn-orange { background-color: #FF5E00; border: none; }
.btn-orange:hover { background-color: #e05300; }

.admin-voucher-container { animation: fadeIn 0.4s ease; font-family: 'Be Vietnam Pro', sans-serif;}
@keyframes fadeIn { from { opacity: 0; transform: translateY(10px); } to { opacity: 1; transform: translateY(0); } }
</style>
