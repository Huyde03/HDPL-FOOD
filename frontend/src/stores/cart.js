import { defineStore } from 'pinia';
import { ref, computed } from 'vue';

export const useCartStore = defineStore('cart', () => {
    // Khởi tạo từ localStorage nếu có
    const items = ref(JSON.parse(localStorage.getItem('cart')) || []);

    // ĐỔI TÊN TỪ totalPrice THÀNH totalAmount ĐỂ KHỚP VỚI GIAO DIỆN
    const totalAmount = computed(() => {
        return items.value.reduce((total, item) => {
            // Ép kiểu về số và dùng || 0 để phòng hờ dữ liệu lỗi
            const price = Number(item.price) || 0;
            const qty = Number(item.quantity) || 0;
            return total + (price * qty);
        }, 0);
    });

    const totalItems = computed(() => {
        return items.value.reduce((total, item) => total + (Number(item.quantity) || 0), 0);
    });

    function addToCart(product) {
        // Kiểm tra xem món ăn hoặc combo đã có trong giỏ chưa
        const existingItem = items.value.find(i =>
            (product.id && i.id === product.id) ||
            (product.foodItemId && i.foodItemId === product.foodItemId) ||
            (product.comboId && i.comboId === product.comboId)
        );

        if (existingItem) {
            existingItem.quantity++;
        } else {
            // Đảm bảo lưu đúng trường 'price' từ API
            items.value.push({ ...product, quantity: 1 });
        }
        saveToLocal();
    }

    // HÀM XÓA GIỎ HÀNG (Dùng sau khi đặt hàng thành công)
    function clearCart() {
        items.value = [];
        localStorage.removeItem('cart');
    }

    function updateQuantity(index, delta) {
        const item = items.value[index];
        if (item) {
            item.quantity += delta;
            if (item.quantity < 1) item.quantity = 1;
            saveToLocal();
        }
    }

    function removeItem(index) {
        items.value.splice(index, 1);
        saveToLocal();
    }

    function saveToLocal() {
        localStorage.setItem('cart', JSON.stringify(items.value));
    }

    // Nhớ return totalAmount thay vì totalPrice nhé Huy!
    return { items, totalAmount, totalItems, addToCart, updateQuantity, removeItem, clearCart };
});