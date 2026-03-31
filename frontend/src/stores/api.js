import axios from 'axios';

const api = axios.create({
    baseURL: 'http://localhost:5266/api',
    headers: { 'Content-Type': 'application/json' }
});

// Gắn Token vào Header để gọi các API yêu cầu đăng nhập
api.interceptors.request.use(config => {
    const token = localStorage.getItem('access_token');
    if (token) config.headers.Authorization = `Bearer ${token}`;
    return config;
});

export default api;