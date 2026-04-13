<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import LoadingSpinner from '@/components/shared/LoadingSpinner.vue'
import ConfirmDialog from '@/components/shared/ConfirmDialog.vue'
import { useClientesStore } from '@/stores/clientes'

const store = useClientesStore()
const clienteToDelete = ref<number | null>(null)

onMounted(() => {
  store.fetchAll()
})

function askDelete(id: number) {
  clienteToDelete.value = id
}

function closeDialog() {
  clienteToDelete.value = null
}

async function confirmDelete() {
  if (clienteToDelete.value == null) return
  await store.deleteCliente(clienteToDelete.value)
  await store.fetchAll()
  closeDialog()
}
</script>

<template>
  <section>
    <div class="page-header">
      <div>
        <h2>Clientes</h2>
        <p>Consulta e gestão de clientes</p>
      </div>
      <RouterLink class="btn btn-primary" to="/clientes/novo">Novo cliente</RouterLink>
    </div>

    <p v-if="store.error" class="alert alert-error">{{ store.error }}</p>
    <LoadingSpinner v-if="store.loading" />

    <div v-else class="table-card">
      <table class="data-table">
        <thead>
          <tr>
            <th>Nome</th>
            <th>Email</th>
            <th>Telefone</th>
            <th>Carta de condução</th>
            <th>Ações</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="item in store.items" :key="item.id">
            <td>{{ item.nomeCompleto }}</td>
            <td>{{ item.email }}</td>
            <td>{{ item.telefone }}</td>
            <td>{{ item.cartaConducao }}</td>
            <td class="actions-cell">
              <RouterLink class="btn btn-secondary" :to="`/clientes/${item.id}/editar`">Editar</RouterLink>
              <button class="btn btn-danger" @click="askDelete(item.id)">Remover</button>
            </td>
          </tr>

          <tr v-if="!store.items.length">
            <td colspan="5" class="empty-row">Sem clientes registados.</td>
          </tr>
        </tbody>
      </table>
    </div>

    <ConfirmDialog
      v-if="clienteToDelete !== null"
      message="Tens a certeza que queres remover este cliente?"
      @cancel="closeDialog"
      @confirm="confirmDelete"
    />
  </section>
</template>