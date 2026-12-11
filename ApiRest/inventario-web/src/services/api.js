import axios from 'axios';
import { ref } from 'vue';

export const headerMiddleware = ref('');

const api = axios.create({
  baseURL: 'https://localhost:7079/api'
});

api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});
api.interceptors.response.use(
  (response) => {
    const header = response.headers['x-procesado-por'];
    if (header) headerMiddleware.value = header;
    return response;
  },
  (error) => {
    if (error.response?.status === 401) {
      localStorage.removeItem('token');
      localStorage.removeItem('usuario');
      if (window.location.pathname !== '/login') {
        window.location.href = '/login';
      }
    }
    return Promise.reject(error);
  }
);

export default api;