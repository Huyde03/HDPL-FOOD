import { createRouter, createWebHistory } from 'vue-router';
import { useAuthStore } from '../stores/auth';

// 1. LAYOUTS (Vỏ bọc cho các trang)
import MainLayout from '../layouts/MainLayout.vue';   // Chứa Header bento d3dc60.jpg
import AdminLayout from '../layouts/AdminLayout.vue'; // Chứa Sidebar 41e53d.png

const routes = [
    // --- CỤM 1: GIAO DIỆN NGƯỜI DÙNG (MainLayout) ---
    {
        path: '/',
        component: MainLayout,
        children: [
            { path: '', name: 'home', component: () => import('../views/HomeView.vue') },
            { path: 'login', name: 'login', component: () => import('../views/LoginView.vue') },
            { path: 'register', name: 'register', component: () => import('../views/RegisterView.vue') },
            { path: 'profile', name: 'profile', component: () => import('../views/ProfileView.vue') },
            { path: 'cart', name: 'cart', component: () => import('../views/CartView.vue') },
            { path: 'about', name: 'about', component: () => import('../views/AboutView.vue') },
            { path: 'contact', name: 'contact', component: () => import('../views/ContactView.vue') },
            { path: 'food', name: 'menu', component: () => import('../views/MenuView.vue') },
            { path: 'food/:id', name: 'food-detail', component: () => import('../views/FoodDetailView.vue') },
            { path: 'combo', name: 'combo', component: () => import('../views/ComboView.vue') },
            { path: 'combo/:id', name: 'combo-detail', component: () => import('../views/ComboDetailView.vue') },
            { path: 'checkout', name: 'checkout', component: () => import('../views/CheckoutView.vue') },
            { path: 'track/:code?', name: 'order-tracking', component: () => import('../views/OrderTrackingView.vue') },
            { path: 'history', name: 'history', component: () => import('../views/OrderHistoryView.vue') },
        ]
    },

    // --- CỤM 2: GIAO DIỆN ADMIN (AdminLayout) ---
    {
        path: '/admin',
        component: AdminLayout,
        meta: { requiresAuth: true, requiresAdmin: true }, // Bảo vệ khu vực Admin
        children: [
            { path: 'dashboard', name: 'admin-dashboard', component: () => import('../views/admin/DashboardView.vue') },
            { path: 'orders', name: 'admin-orders', component: () => import('../views/admin/OrderManagement.vue') },
            { path: 'foods', name: 'admin-foods', component: () => import('../views/admin/FoodManagement.vue') },
            { path: 'categories', name: 'admin-categories', component: () => import('../views/admin/CategoryManagement.vue') },
            { path: 'combos', name: 'admin-combos', component: () => import('../views/admin/ComboManagement.vue') },
            { path: 'vouchers', name: 'admin-vouchers', component: () => import('../views/admin/VoucherManagement.vue') },
            { path: 'users', name: 'admin-users', component: () => import('../views/admin/UserManagement.vue') },
            { path: 'history', name: 'admin-history', component: () => import('../views/admin/SystemHistory.vue') },
        ]
    },

    // TRANG LỖI 404
    {
        path: '/:pathMatch(.*)*',
        component: () => import('../views/NotFoundView.vue')
    }
];

const router = createRouter({
    history: createWebHistory(import.meta.env.BASE_URL),
    routes,
    scrollBehavior() { return { top: 0 }; }
});

// --- GUARD: KIỂM TRA QUYỀN ADMIN ---
router.beforeEach((to, from, next) => {
    const authStore = useAuthStore();

    // Nếu trang yêu cầu quyền Admin
    if (to.meta.requiresAdmin) {
        const allowedRoles = ['Manager', 'Admin', 'Accountant', 'Kitchen'];
        if (allowedRoles.includes(authStore.user?.role)) {
            next(); // Cho phép vào
        } else {
            alert("Bạn không có quyền truy cập vùng Admin!");
            next({ name: 'home' }); // Đá về trang chủ
        }
    } else {
        next();
    }
});

export default router;