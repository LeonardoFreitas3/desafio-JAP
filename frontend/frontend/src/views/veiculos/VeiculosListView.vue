<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import LoadingSpinner from '@/components/shared/LoadingSpinner.vue'
import ConfirmDialog from '@/components/shared/ConfirmDialog.vue'
import { useVeiculosStore } from '@/stores/veiculos'
import { formatCurrency } from '@/utils/formatters'

const store = useVeiculosStore()
const veiculoToDelete = ref<number | null>(null)

onMounted(() => {
  store.fetchAll()
})

function askDelete(id: number) {
  veiculoToDelete.value = id
}

function closeDialog() {
  veiculoToDelete.value = null
}

async function confirmDelete() {
  if (veiculoToDelete.value == null) return
  await store.deleteVeiculo(veiculoToDelete.value)
  await store.fetchAll()
  closeDialog()
}
</script>

<template>
  <section>
    <div class="page-header">
      <div>
        <h2>Veículos</h2>
        <p>Consulta e gestão da frota</p>
      </div>
      <RouterLink class="btn btn-primary" to="/veiculos/novo">Novo veículo</RouterLink>
    </div>

    <p v-if="store.error" class="alert alert-error">{{ store.error }}</p>
    <LoadingSpinner v-if="store.loading" />

    <div v-else class="table-card">
      <table class="data-table">
        <thead>
          <tr>
            <th>Marca</th>
            <th>Modelo</th>
            <th>Matrícula</th>
            <th>Ano</th>
            <th>Combustível</th>
            <th>Tarifa diária</th>
            <th>Estado</th>
            <th>Ações</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="item in store.items" :key="item.id">
            <td>{{ item.marca }}</td>
            <td>{{ item.modelo }}</td>
            <td>{{ item.matricula }}</td>
            <td>{{ item.ano }}</td>
            <td>{{ item.tipoCombustivel }}</td>
            <td>{{ formatCurrency(item.tarifaDiaria) }}</td>
            <td>
              <span :class="['badge', item.estado === 'Disponivel' ? 'badge-success' : 'badge-warning']">
                {{ item.estado }}
              </span>
            </td>
            <td class="actions-cell">
              <RouterLink class="btn btn-secondary" :to="`/veiculos/${item.id}/editar`">Editar</RouterLink>
              <button class="btn btn-danger" @click="askDelete(item.id)">Remover</button>
            </td>
          </tr>

          <tr v-if="!store.items.length">
            <td colspan="8" class="empty-row">Sem veículos registados.</td>
          </tr>
        </tbody>
      </table>
    </div>

    <ConfirmDialog
      v-if="veiculoToDelete !== null"
      message="Tens a certeza que queres remover este veículo?"
      @cancel="closeDialog"
      @confirm="confirmDelete"
    />
  </section>
</template>