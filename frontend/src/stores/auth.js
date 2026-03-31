import { defineStore } from 'pinia';
import { ref, computed } from 'vue';
import axios from 'axios'; // Đảm bảo đã cài axios

export const useAuthStore = defineStore('auth', () => {
    // 1. Khởi tạo an toàn: Chỉ lấy từ Storage nếu dữ liệu hợp lệ
    const getUserFromStorage = () => {
        try {
            const storedUser = localStorage.getItem('user');
            return storedUser ? JSON.parse(storedUser) : null;
        } catch (e) {
            localStorage.removeItem('user');
            return null;
        }
    };

    const user = ref(getUserFromStorage());
    const token = ref(localStorage.getItem('token') || null);

    const isLoggedIn = computed(() => !!user.value);

    // 2. Hàm đăng nhập (Nhận dữ liệu từ Backend 5266)
    function login(userData, userToken) {
        user.value = userData;
        token.value = userToken;
        localStorage.setItem('user', JSON.stringify(userData));
        localStorage.setItem('token', userToken);
        
        // Cấu hình axios dùng chung để các lần gọi sau không bị lỗi cổng cũ
        axios.defaults.headers.common['Authorization'] = `Bearer ${userToken}`;
    }

    // 3. Hàm đăng xuất: Xóa sạch dấu vết để không bị kẹt role Admin
    function logout() {
        user.value = null;
        token.value = null;
        localStorage.removeItem('user');
        localStorage.removeItem('token');
        localStorage.clear(); // Xóa sạch toàn bộ rác localStorage
        
        delete axios.defaults.headers.common['Authorization'];
        
        // Đẩy về trang chủ và load lại để xóa cache component lỗi
        window.location.href = '/login';
    }

    return { user, token, isLoggedIn, login, logout };
});