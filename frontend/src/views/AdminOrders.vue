<template>
  <div class="container mt-4">
    <div class="d-flex justify-content-between align-items-center mb-4">
      <h2 class="text-primary fw-bold">Quản Lý Đơn Hàng</h2>
      <button @click="fetchOrders" class="btn btn-outline-primary btn-sm">Làm mới</button>
    </div>

    <div v-if="loading" class="text-center mt-5">
      <div class="spinner-border text-primary" role="status"></div>
    </div>

    <div v-else class="table-responsive shadow-sm rounded">
      <table class="table table-hover align-middle bg-white">
        <thead class="table-dark">
          <tr>
            <th>Mã ĐH</th>
            <th>Ngày Đặt</th>
            <th>Khách Hàng</th>
            <th>Tổng Tiền</th>
            <th>Trạng Thái</th>
            <th>Thao Tác</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="order in orders" :key="order.orderId">
            <td class="fw-bold">#{{ order.orderId }}</td>
            <td>{{ new Date(order.orderDate).toLocaleString() }}</td>
            <td>
              <div class="small fw-bold">{{ order.phoneNumber }}</div>
              <div class="small text-muted">{{ order.shippingAddress }}</div>
            </td>
            <td class="text-danger fw-bold">{{ order.totalAmount.toLocaleString() }}đ</td>
            <td>
              <span :class="getStatusBadge(order.status)">{{ order.status }}</span>
            </td>
            <td>
              <select 
                class="form-select form-select-sm w-auto" 
                @change="updateStatus(order.orderId, $event.target.value)"
              >
                <option value="" disabled selected>Cập nhật...</option>
                <option value="Pending">Pending</option>
                <option value="Processing">Processing</option>
                <option value="Shipped">Shipped</option>
                <option value="Delivered">Delivered</option>
                <option value="Cancelled">Cancelled</option>
              </select>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import api from '../stores/api'; // Đường dẫn tới file axios của bạn

const orders = ref([]);
const loading = ref(true);

const fetchOrders = async () => {
  loading.value = true;
  try {
    // Gọi API lấy toàn bộ đơn hàng (Admin)
    const res = await api.get('/Orders'); 
    orders.value = res.data;
  } catch (err) {
    console.error("Lỗi lấy đơn hàng:", err);
  } finally {
    loading.value = false;
  }
};

const updateStatus = async (orderId, newStatus) => {
  try {
    // Gọi API cập nhật trạng thái đơn hàng
    await api.put(`/Orders/${orderId}/Status`, { status: newStatus });
    alert(`Đã cập nhật đơn hàng #${orderId} sang ${newStatus}`);
    fetchOrders(); // Tải lại danh sách
  } catch (err) {
    alert("Không thể cập nhật trạng thái.");
  }
};

const getStatusBadge = (status) => {
  const base = "badge ";
  if (status === 'Pending') return base + "bg-warning text-dark";
  if (status === 'Delivered') return base + "bg-success";
  if (status === 'Cancelled') return base + "bg-danger";
  return base + "bg-info";
};

onMounted(fetchOrders);
</script>