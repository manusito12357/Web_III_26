<script setup>
import { ref, onMounted } from 'vue';
import api from '../services/api';

const productos = ref([]);
const editandoId = ref(null);
const mensaje = ref('');
const error = ref('');

const form = ref({
  nombre: '',
  descripcion: '',
  precio: 0,
  stock: 0,
  activo: true
});

async function cargarProductos() {
  try {
    const { data } = await api.get('/Productos');
    productos.value = data;
  } catch (err) {
    error.value = 'No se pudieron cargar los productos.';
  }
}

function limpiarForm() {
  editandoId.value = null;
  form.value = { nombre: '', descripcion: '', precio: 0, stock: 0, activo: true };
}

function seleccionarParaEditar(p) {
  editandoId.value = p.id;
  form.value = {
    nombre: p.nombre,
    descripcion: p.descripcion,
    precio: p.precio,
    stock: p.stock,
    activo: p.activo
  };
}

async function guardar() {
  error.value = '';
  mensaje.value = '';
  try {
    if (editandoId.value) {
      await api.put(`/Productos/${editandoId.value}`, form.value);
      mensaje.value = 'Producto actualizado.';
    } else {
      await api.post('/Productos', form.value);
      mensaje.value = 'Producto creado.';
    }
    limpiarForm();
    await cargarProductos();
  } catch (err) {
    error.value = err.response?.data?.mensaje || 'Revisa los datos (precio > 0 y stock >= 0).';
  }
}

async function eliminar(id) {
  if (!confirm('¿Eliminar o desactivar este producto?')) return;
  error.value = '';
  mensaje.value = '';
  try {
    await api.delete(`/Productos/${id}`);
    mensaje.value = 'Producto eliminado/desactivado.';
    await cargarProductos();
  } catch {
    error.value = 'Error al eliminar el producto.';
  }
}

onMounted(cargarProductos);
</script>

<template>
  <div class="grid-2">
    <!-- Formulario -->
    <div class="card">
      <h3>{{ editandoId ? 'Editar Producto' : 'Nuevo Producto' }}</h3>
      <form @submit.prevent="guardar" class="form-col">
        <label>
          Nombre
          <input v-model="form.nombre" type="text" required />
        </label>
        <label>
          Descripción
          <input v-model="form.descripcion" type="text" />
        </label>
        <div class="row">
          <label class="flex-1">
            Precio ($)
            <input v-model.number="form.precio" type="number" step="0.01" min="0.01" required />
          </label>
          <label class="flex-1">
            Stock
            <input v-model.number="form.stock" type="number" min="0" required />
          </label>
        </div>
        <label class="check-row">
          <input v-model="form.activo" type="checkbox" />
          Producto activo
        </label>

        <p v-if="error" class="alerta error">{{ error }}</p>
        <p v-if="mensaje" class="alerta ok">{{ mensaje }}</p>

        <div class="row">
          <button type="submit" class="btn btn-primary flex-1">
            {{ editandoId ? 'Actualizar' : 'Guardar' }}
          </button>
          <button v-if="editandoId" type="button" class="btn btn-sec" @click="limpiarForm">
            Cancelar
          </button>
        </div>
      </form>
    </div>

    <!-- Tabla -->
    <div class="card">
      <h3>Catálogo e Inventario</h3>
      <table>
        <thead>
          <tr>
            <th>Producto</th>
            <th>Precio</th>
            <th>Stock</th>
            <th>Estado</th>
            <th>Acciones</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="p in productos" :key="p.id">
            <td>
              <strong>{{ p.nombre }}</strong>
              <div class="subtexto">{{ p.descripcion }}</div>
            </td>
            <td>${{ p.precio.toFixed(2) }}</td>
            <td>
              <span :class="['badge', p.stock <= 5 ? 'badge-warn' : 'badge-ok']">
                {{ p.stock }} u.
              </span>
            </td>
            <td>{{ p.activo ? 'Activo' : 'Inactivo' }}</td>
            <td class="row">
              <button class="btn btn-sm btn-sec" @click="seleccionarParaEditar(p)">Editar</button>
              <button class="btn btn-sm btn-danger" @click="eliminar(p.id)">Eliminar</button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>