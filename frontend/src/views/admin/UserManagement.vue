<template>
  <div class="admin-user-container">
    <div class="mb-4">
      <h3 class="fw-bold font-chunk m-0">QUẢN LÝ NGƯỜI DÙNG 👥</h3>
      <p class="text-muted small fw-bold">Quản lý tài khoản khách hàng và phân quyền hệ thống</p>
    </div>

    <div class="card border-0 shadow-sm rounded-4">
      <div class="table-responsive p-3">
        <table class="table table-hover align-middle">
          <thead class="bg-light">
            <tr class="text-muted small text-uppercase fw-bold">
              <th>ID</th>
              <th>Họ tên & Email</th>
              <th>Tên đăng nhập</th>
              <th>Quyền hạn</th>
              <th>Trạng thái</th>
              <th class="text-center">Thao tác</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="user in users" :key="user.id">
              <td>#{{ user.id }}</td>
              <td>
                <div class="fw-bold">{{ user.fullName }}</div>
                <small class="text-muted">{{ user.email }}</small>
              </td>
              <td><span class="badge bg-light text-dark border">{{ user.userName }}</span></td>
              <td>
                <select class="form-select form-select-sm w-auto rounded-3 fw-bold" 
                        :value="user.role"
                        @change="changeRole(user.id, $event.target.value)">
                  <option value="Admin">Admin</option>
                  <option value="Manager">Manager</option>
                  <option value="Accountant">Accountant</option>
                  <option value="Kitchen">Kitchen</option>
                  <option value="Customer">Customer</option>
                </select>
              </td>
              <td>
                <div class="form-check form-switch">
                  <input class="form-check-input" type="checkbox" :checked="user.isActive" 
                         @change="toggleUserStatus(user)">
                  <span :class="user.isActive ? 'text-success' : 'text-danger'" class="small fw-bold">
                    {{ user.isActive ? 'Hoạt động' : 'Bị khóa' }}
                  </span>
                </div>
              </td>
              <td class="text-center">
                <button class="btn btn-sm btn-outline-danger border-0" title="Xóa vĩnh viễn" 
                        @click="confirmDelete(user.id)">
                  <i class="bi bi-trash-fill"></i>
                </button>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>
  </div>
</template>

<style scoped>
.font-chunk { font-family: 'Rowdies', cursive; }
.admin-user-container { animation: fadeIn 0.5s ease; }
@keyframes fadeIn { from { opacity: 0; } to { opacity: 1; } }
</style>

<script setup>
import { ref, onMounted } from 'vue';
import axios from 'axios';

const users = ref([]);
const isLoading = ref(false);

// Lấy danh sách người dùng từ Backend cổng 5266
const fetchUsers = async () => {
  isLoading.value = true;
  try {
    const response = await axios.get('http://localhost:5266/api/User');
    users.value = response.data;
  } catch (error) {
    console.error("Lỗi tải danh sách người dùng:", error);
  } finally {
    isLoading.value = false;
  }
};

// Hàm thay đổi quyền hạn (Admin/Customer)
const changeRole = async (userId, newRole) => {
  try {
    // UserController uses the full EditUserViewModel on /api/User/{id} for updates
    const userRes = await axios.get(`http://localhost:5266/api/User/${userId}`);
    const editData = userRes.data;
    editData.role = newRole;
    
    await axios.put(`http://localhost:5266/api/User/${userId}`, editData);
    alert(`Đã cập nhật quyền ${newRole} thành công!`);
    fetchUsers();
  } catch (error) {
    console.error(error);
    alert(error.response?.data?.message || "Lỗi khi phân quyền!");
  }
};

// Hàm khóa/mở khóa tài khoản
const toggleUserStatus = async (user) => {
  try {
    const newStatus = !user.isActive;
    
    const userRes = await axios.get(`http://localhost:5266/api/User/${user.id}`);
    const editData = userRes.data;
    editData.isActive = newStatus;
    
    await axios.put(`http://localhost:5266/api/User/${user.id}`, editData);
    user.isActive = newStatus;
  } catch (error) {
    console.error(error);
    alert("Lỗi khi thay đổi trạng thái tài khoản!");
  }
};

// Hàm xóa người dùng
const confirmDelete = async (userId) => {
  if (confirm("Chắc chắn muốn xóa vĩnh viễn người dùng này?")) {
    try {
      await axios.delete(`http://localhost:5266/api/User/${userId}`);
      alert("Đã xóa thành công!");
      fetchUsers();
    } catch (error) {
      console.error(error);
      alert(error.response?.data?.message || "Lỗi khi xóa người dùng!");
    }
  }
};

onMounted(() => {
  fetchUsers();
});
</script>