import { createRouter, createWebHistory } from 'vue-router';
import LoginView from '../views/LoginView.vue';
import ProductosView from '../views/ProductosView.vue';
import OrdenesView from '../views/OrdenesView.vue';

const routes = [
  { path: '/', redirect: '/productos' },
  { path: '/login', component: LoginView, meta: { publica: true } },
  { path: '/productos', component: ProductosView },
  { path: '/ordenes', component: OrdenesView }
];

const router = createRouter({
  history: createWebHistory(),
  routes
});

router.beforeEach((to) => {
  const token = localStorage.getItem('token');
  if (!to.meta.publica && !token) {
    return '/login';
  }
  if (to.path === '/login' && token) {
    return '/productos';
  }
});

export default router;