<script setup>
import { ref } from 'vue';
import { useRouter } from 'vue-router';
import api from '../services/api';

const router = useRouter();
const esRegistro = ref(false);
const nombre = ref('');
const email = ref('admin@demo.com');
const password = ref('123456');
const error = ref('');
const cargando = ref(false);

async function enviar() {
  error.value = '';
  cargando.value = true;
  try {
    const endpoint = esRegistro.value ? '/Auth/register' : '/Auth/login';
    const payload = esRegistro.value
      ? { nombre: nombre.value, email: email.value, password: password.value }
      : { email: email.value, password: password.value };

    const { data } = await api.post(endpoint, payload);
    localStorage.setItem('token', data.token);
    localStorage.setItem('usuario', JSON.stringify({
      nombre: data.nombre,
      email: data.email,
      rol: data.rol
    }));
    router.push('/productos');
  } catch (err) {
    error.value = err.response?.data?.mensaje || err.response?.data?.title || 'Error al autenticar.';
  } finally {
    cargando.value = false;
  }
}
</script>

<template>
  <div class="card login-box">
    <h2>{{ esRegistro ? 'Crear Cuenta' : 'Iniciar Sesión' }}</h2>
    <p class="subtexto">Demo: admin@demo.com / 123456</p>

    <form @submit.prevent="enviar" class="form-col">
      <label v-if="esRegistro">
        Nombre
        <input v-model="nombre" type="text" required placeholder="Tu nombre" />
      </label>

      <label>
        Correo electrónico
        <input v-model="email" type="email" required placeholder="correo@ejemplo.com" />
      </label>

      <label>
        Contraseña
        <input v-model="password" type="password" required minlength="6" />
      </label>

      <p v-if="error" class="alerta error">{{ error }}</p>

      <button type="submit" class="btn btn-primary" :disabled="cargando">
        {{ cargando ? 'Cargando...' : (esRegistro ? 'Registrarse' : 'Entrar') }}
      </button>
    </form>

    <button class="btn-link" @click="esRegistro = !esRegistro; error = ''">
      {{ esRegistro ? '¿Ya tienes cuenta? Inicia sesión' : '¿No tienes cuenta? Regístrate' }}
    </button>
  </div>
</template>