<template>
  <div class="admin-order-container">
    <div class="mb-4">
      <h3 class="fw-bold font-chunk m-0">QUẢN LÝ ĐƠN HÀNG 📦</h3>
      <p class="text-muted small fw-bold">Theo dõi và xử lý đơn hàng từ khách hàng</p>
    </div>

    <div class="card border-0 shadow-sm rounded-4">
      <div class="table-responsive p-3">
        <table class="table table-hover align-middle">
          <thead class="bg-light">
            <tr class="text-muted small text-uppercase fw-bold">
              <th>Mã Đơn</th>
              <th>Khách hàng</th>
              <th>Ngày đặt</th>
              <th>Tổng tiền</th>
              <th>Trạng thái</th>
              <th class="text-center">Thao tác</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="order in orders" :key="order.orderId">
              <td class="fw-bold">#{{ order.orderId }}</td>
              <td>
                <div class="fw-bold">{{ order.fullName }}</div>
                <small class="text-muted">{{ order.phoneNumber }}</small>
              </td>
              <td class="small">{{ new Date(order.orderDate).toLocaleString() }}</td>
              <td class="text-orange fw-bold">{{ formatPrice(order.totalAmount) }}</td>
              <td>
                <span :class="['badge rounded-pill px-3', 
                  order.status === 'Pending' ? 'bg-warning text-dark' : 
                  order.status === 'Preparing' ? 'bg-info text-dark' :
                  order.status === 'Shipping' ? 'bg-primary' : 
                  order.status === 'Completed' ? 'bg-success' : 'bg-danger']">
                  {{ order.status }}
                </span>
              </td>
              <td class="text-center">
                <button class="btn btn-sm btn-light border rounded-3 me-2" @click="viewDetails(order)">
                  <i class="bi bi-eye"></i>
                </button>
                <select class="form-select form-select-sm d-inline-block w-auto rounded-3" 
                        @change="updateStatus(order.orderId, $event.target.value)">
                  <option value="Pending">Chờ duyệt</option>
                  <option value="Preparing">Đang chuẩn bị</option>
                  <option value="Shipping">Đang giao</option>
                  <option value="Completed">Hoàn thành</option>
                  <option v-if="['Manager', 'Admin'].includes(authStore.user?.role)" value="Cancelled">Hủy đơn</option>
                </select>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>

    <div v-if="showDetailModal" class="modal-overlay d-flex align-items-center justify-content-center">
      <div class="modal-card bg-white rounded-4 shadow-lg p-4 w-50 border border-dark">
        <div class="d-flex justify-content-between align-items-center mb-3">
          <h4 class="font-chunk m-0">CHI TIẾT ĐƠN #{{ selectedOrder.orderId }}</h4>
          <button class="btn-close" @click="showDetailModal = false"></button>
        </div>
        <div class="order-info mb-3">
          <p><strong>Địa chỉ giao:</strong> {{ selectedOrder.shippingAddress }}</p>
          <hr>
          <!-- Sử dụng items từ API GetDetails thay vì orderDetails của GetAll -->
          <div v-for="item in selectedOrder.items" :key="item.id" class="mb-3">
            <div class="d-flex justify-content-between mb-1">
              <span class="fw-bold">{{ item.foodName }} x {{ item.quantity }}</span>
              <span class="fw-bold">{{ formatPrice(item.price * item.quantity) }}</span>
            </div>
            
            <!-- HIỂN THỊ MÓN TRONG COMBO (Dành cho nhà Bếp) -->
            <ul v-if="item.comboItems && item.comboItems.length > 0" class="text-muted small mb-0 ps-4 list-unstyled border-start border-2 border-warning">
              <li v-for="comboItem in item.comboItems" :key="comboItem.foodName" class="py-1">
                <i class="bi bi-arrow-return-right me-1 text-warning"></i> 
                Cần làm: <span class="fw-bold text-dark">{{ comboItem.quantity * item.quantity }}x</span> {{ comboItem.foodName }}
              </li>
            </ul>
          </div>
          <hr>
          <div class="d-flex justify-content-between fw-bold fs-5 text-orange">
            <span>TỔNG CỘNG:</span>
            <span>{{ formatPrice(selectedOrder.totalAmount) }}</span>
          </div>
        </div>
        <div class="text-end">
          <button class="btn btn-dark rounded-pill px-4" @click="showDetailModal = false">Đóng</button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import axios from 'axios';
import { useAuthStore } from '../../stores/auth';

const authStore = useAuthStore();

const orders = ref([]);
const isLoading = ref(false);
const showDetailModal = ref(false);
const selectedOrder = ref(null);

// Lấy danh sách đơn hàng từ Backend cổng 5266
const fetchOrders = async () => {
  isLoading.value = true;
  try {
    const response = await axios.get('http://localhost:5266/api/Orders');
    orders.value = response.data;
  } catch (error) {
    console.error("Lỗi tải đơn hàng:", error);
  } finally {
    isLoading.value = false;
  }
};

// Cập nhật trạng thái đơn hàng (Ví dụ: Chờ xác nhận -> Đang giao)
const updateStatus = async (orderId, newStatus) => {
  const order = orders.value.find(o => o.orderId === orderId);
  if (!order) return;

  // Validate State Machine Frontend
  if (authStore.user?.role !== 'Manager' && authStore.user?.role !== 'Admin') {
    const validTransitions = {
      'Pending': ['Preparing'],
      'Preparing': ['Shipping'],
      'Shipping': ['Completed'],
      'Completed': [],
      'Cancelled': []
    };
    
    if (!validTransitions[order.status]?.includes(newStatus)) {
      alert(`Nhân viên không được phép chuyển trạng thái từ '${order.status}' sang '${newStatus}'!`);
      await fetchOrders(); // Reset the select dropdown
      return;
    }
  }

  try {
    await axios.put(`http://localhost:5266/api/Orders/${orderId}/status`, { status: newStatus });
    await fetchOrders(); // Tải lại danh sách
    alert("Đã cập nhật trạng thái đơn hàng! 🚚");
  } catch (error) {
    alert(error.response?.data?.message || "Lỗi khi cập nhật trạng thái!");
    await fetchOrders(); // Reset UI state
  }
};

const viewDetails = async (order) => {
  try {
    const res = await axios.get(`http://localhost:5266/api/Orders/${order.orderId}`);
    selectedOrder.value = res.data;
    showDetailModal.value = true;
  } catch (error) {
    if (error.response?.status === 401) {
        alert("Phiên đăng nhập hết hạn. Vui lòng đăng nhập lại!");
    } else {
        console.error("Lỗi khi xem chi tiết", error);
        alert("Không thể tải chi tiết đơn hàng.");
    }
  }
};

const formatPrice = (p) => p?.toLocaleString('vi-VN') + '₫';

onMounted(() => {
  fetchOrders();
});
</script>