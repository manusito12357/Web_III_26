<script setup>
import { computed } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { headerMiddleware } from './services/api';

const route = useRoute();
const router = useRouter();

const estaLogueado = computed(() => route.path !== '/login' && !!localStorage.getItem('token'));
const nombreUsuario = computed(() => {
  try {
    return JSON.parse(localStorage.getItem('usuario') || '{}').nombre || 'Usuario';
  } catch {
    return 'Usuario';
  }
});

function cerrarSesion() {
  localStorage.removeItem('token');
  localStorage.removeItem('usuario');
  router.push('/login');
}
</script>

<template>
  <header v-if="estaLogueado" class="navbar">
    <div class="row">
      <strong>Inventario & Órdenes</strong>
      <router-link to="/productos">Productos</router-link>
      <router-link to="/ordenes">Órdenes</router-link>
    </div>
    <div class="row">
      <span v-if="headerMiddleware" class="badge badge-info">{{ headerMiddleware }}</span>
      <span>Hola, {{ nombreUsuario }}</span>
      <button class="btn btn-sm btn-danger" @click="cerrarSesion">Salir</button>
    </div>
  </header>

  <main class="container">
    <router-view />
  </main>
</template>