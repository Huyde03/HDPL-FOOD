import { createApp } from 'vue'
import { createPinia } from 'pinia'
import router from './router'
import App from './App.vue'
import 'bootstrap/dist/css/bootstrap.min.css' // Đảm bảo đã cài bootstrap
import axios from 'axios'

// Set token into axios default so that refresh page doesn't break API calls
const token = localStorage.getItem('token')
if (token) {
    axios.defaults.headers.common['Authorization'] = `Bearer ${token}`
}

const app = createApp(App)
app.use(createPinia()) // Kích hoạt giỏ hàng
app.use(router)        // Kích hoạt chuyển trang
app.mount('#app')