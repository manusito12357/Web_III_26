<script setup>
import { ref, computed, onMounted } from 'vue';
import api from '../services/api';

const productos = ref([]);
const ordenes = ref([]);
const carrito = ref([]);
const mensaje = ref('');
const error = ref('');
const procesando = ref(false);

const productosDisponibles = computed(() =>
  productos.value.filter((p) => p.activo && p.stock > 0)
);

// Cálculo en tiempo real del total
const totalCarrito = computed(() =>
  carrito.value.reduce((acc, item) => acc + item.precio * item.cantidad, 0)
);

async function cargarTodo() {
  const [resProd, resOrd] = await Promise.all([
    api.get('/Productos'),
    api.get('/Ordenes')
  ]);
  productos.value = resProd.data;
  ordenes.value = resOrd.data;
}

function agregarAlCarrito(prod) {
  error.value = '';
  const existente = carrito.value.find((i) => i.productoId === prod.id);
  if (existente) {
    if (existente.cantidad < prod.stock) {
      existente.cantidad++;
    } else {
      error.value = `No hay más stock disponible de ${prod.nombre}.`;
    }
  } else {
    carrito.value.push({
      productoId: prod.id,
      nombre: prod.nombre,
      precio: prod.precio,
      stockMax: prod.stock,
      cantidad: 1
    });
  }
}

function quitarDelCarrito(productoId) {
  carrito.value = carrito.value.filter((i) => i.productoId !== productoId);
}

async function procesarOrden() {
  if (carrito.value.length === 0) return;
  error.value = '';
  mensaje.value = '';
  procesando.value = true;

  try {
    const payload = {
      items: carrito.value.map((i) => ({
        productoId: i.productoId,
        cantidad: i.cantidad
      }))
    };
    const { data } = await api.post('/Ordenes', payload);
    mensaje.value = `Orden #${data.id} procesada por $${data.total.toFixed(2)}`;
    carrito.value = [];
    await cargarTodo();
  } catch (err) {
    error.value = err.response?.data?.mensaje || 'Error al procesar la orden.';
  } finally {
    procesando.value = false;
  }
}

onMounted(cargarTodo);
</script>

<template>
  <div class="grid-2">
    <!-- Selección de productos -->
    <div class="card">
      <h3>1. Seleccionar Productos</h3>
      <table>
        <thead>
          <tr>
            <th>Producto</th>
            <th>Precio</th>
            <th>Stock</th>
            <th></th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="p in productosDisponibles" :key="p.id">
            <td>{{ p.nombre }}</td>
            <td>${{ p.precio.toFixed(2) }}</td>
            <td>{{ p.stock }}</td>
            <td>
              <button class="btn btn-sm btn-primary" @click="agregarAlCarrito(p)">+ Agregar</button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <!-- Carrito con cálculo en tiempo real -->
    <div class="card">
      <h3>2. Orden Actual (Tiempo Real)</h3>
      <p v-if="carrito.length === 0" class="subtexto">Agrega productos desde la izquierda.</p>

      <table v-else>
        <thead>
          <tr>
            <th>Producto</th>
            <th>Cant.</th>
            <th>Subtotal</th>
            <th></th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="item in carrito" :key="item.productoId">
            <td>{{ item.nombre }}</td>
            <td>
              <input
                v-model.number="item.cantidad"
                type="number"
                min="1"
                :max="item.stockMax"
                class="input-cant"
              />
            </td>
            <td>${{ (item.precio * item.cantidad).toFixed(2) }}</td>
            <td>
              <button class="btn btn-sm btn-danger" @click="quitarDelCarrito(item.productoId)">X</button>
            </td>
          </tr>
        </tbody>
      </table>

      <div class="total-box">
        <span>Total calculado:</span>
        <strong>${{ totalCarrito.toFixed(2) }}</strong>
      </div>

      <p v-if="error" class="alerta error">{{ error }}</p>
      <p v-if="mensaje" class="alerta ok">{{ mensaje }}</p>

      <button
        class="btn btn-primary w-full"
        :disabled="carrito.length === 0 || procesando"
        @click="procesarOrden"
      >
        {{ procesando ? 'Procesando...' : 'Confirmar Orden de Compra' }}
      </button>
    </div>
  </div>

  <!-- Historial -->
  <div class="card" style="margin-top: 1rem;">
    <h3>Historial de Órdenes</h3>
    <p v-if="ordenes.length === 0" class="subtexto">Aún no hay órdenes registradas.</p>
    <div v-for="o in ordenes" :key="o.id" class="orden-item">
      <div class="row space-between">
        <strong>Orden #{{ o.id }} — {{ o.usuarioNombre }}</strong>
        <span>{{ new Date(o.fecha).toLocaleString() }} | <strong>Total: ${{ o.total.toFixed(2) }}</strong></span>
      </div>
      <ul>
        <li v-for="d in o.detalles" :key="d.productoId">
          {{ d.productoNombre }} × {{ d.cantidad }} (${{ d.precioUnitario.toFixed(2) }}) = ${{ d.subtotal.toFixed(2) }}
        </li>
      </ul>
    </div>
  </div>
</template>