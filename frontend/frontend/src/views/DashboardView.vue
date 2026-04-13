<script setup lang="ts">
import { computed, onMounted } from 'vue'
import { useVeiculosStore } from '@/stores/veiculos'
import { useClientesStore } from '@/stores/clientes'
import { useContratosStore } from '@/stores/contratos'
import { formatCurrency } from '@/utils/formatters'

const veiculosStore = useVeiculosStore()
const clientesStore = useClientesStore()
const contratosStore = useContratosStore()

onMounted(async () => {
  await Promise.all([
    veiculosStore.fetchAll(),
    clientesStore.fetchAll(),
    contratosStore.fetchAll()
  ])
})

const totalVeiculos = computed(() => veiculosStore.items.length)
const totalClientes = computed(() => clientesStore.items.length)
const totalContratos = computed(() => contratosStore.items.length)
const totalFaturado = computed(() =>
  contratosStore.items.reduce((acc, item) => acc + item.valorTotal, 0)
)
</script>

<template>
  <section>
    <div class="page-header">
      <div>
        <h2>Dashboard</h2>
        <p>Resumo geral da operação</p>
      </div>
    </div>

    <div class="cards-grid">
      <article class="card stat-card">
        <span>Total de veículos</span>
        <strong>{{ totalVeiculos }}</strong>
      </article>

      <article class="card stat-card">
        <span>Total de clientes</span>
        <strong>{{ totalClientes }}</strong>
      </article>

      <article class="card stat-card">
        <span>Total de contratos</span>
        <strong>{{ totalContratos }}</strong>
      </article>

      <article class="card stat-card">
        <span>Total faturado</span>
        <strong>{{ formatCurrency(totalFaturado) }}</strong>
      </article>
    </div>
  </section>
</template>