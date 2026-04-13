<script setup lang="ts">
import { onMounted } from 'vue'
import { RouterLink } from 'vue-router'
import LoadingSpinner from '@/components/shared/LoadingSpinner.vue'
import { useContratosStore } from '@/stores/contratos'
import { formatCurrency, formatDate } from '@/utils/formatters'

const store = useContratosStore()

onMounted(() => {
  store.fetchAll()
})
</script>

<template>
  <section>
    <div class="page-header">
      <div>
        <h2>Contratos</h2>
        <p>Consulta dos contratos existentes</p>
      </div>
      <RouterLink class="btn btn-primary" to="/contratos/novo">Novo contrato</RouterLink>
    </div>

    <p v-if="store.error" class="alert alert-error">{{ store.error }}</p>
    <LoadingSpinner v-if="store.loading" />

    <div v-else class="table-card">
      <table class="data-table">
        <thead>
          <tr>
            <th>ID</th>
            <th>Veículo</th>
            <th>Matrícula</th>
            <th>Cliente</th>
            <th>Início</th>
            <th>Fim</th>
            <th>KM inicial</th>
            <th>Valor total</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="item in store.items" :key="item.id">
            <td>{{ item.id }}</td>
            <td>{{ item.veiculoNome }}</td>
            <td>{{ item.matricula }}</td>
            <td>{{ item.clienteNome }}</td>
            <td>{{ formatDate(item.dataInicio) }}</td>
            <td>{{ formatDate(item.dataFim) }}</td>
            <td>{{ item.quilometragemInicial }}</td>
            <td>{{ formatCurrency(item.valorTotal) }}</td>
          </tr>

          <tr v-if="!store.items.length">
            <td colspan="8" class="empty-row">Sem contratos registados.</td>
          </tr>
        </tbody>
      </table>
    </div>
  </section>
</template>