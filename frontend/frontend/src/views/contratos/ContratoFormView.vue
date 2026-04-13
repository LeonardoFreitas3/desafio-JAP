<script setup lang="ts">
import { computed, onMounted, reactive, ref } from 'vue'
import { useRouter } from 'vue-router'
import { useClientesStore } from '@/stores/clientes'
import { useContratosStore } from '@/stores/contratos'
import { useVeiculosStore } from '@/stores/veiculos'
import { diffDays, formatCurrency } from '@/utils/formatters'

const router = useRouter()
const contratosStore = useContratosStore()
const veiculosStore = useVeiculosStore()
const clientesStore = useClientesStore()

const form = reactive({
  veiculoId: 0,
  clienteId: 0,
  dataInicio: '',
  dataFim: '',
  quilometragemInicial: 0
})

const localError = ref('')
const saving = ref(false)

onMounted(async () => {
  await Promise.all([
    veiculosStore.fetchAll(),
    clientesStore.fetchAll()
  ])
})

const selectedVeiculo = computed(() =>
  veiculosStore.items.find(v => v.id === Number(form.veiculoId))
)

const estimatedValue = computed(() => {
  if (!selectedVeiculo.value || !form.dataInicio || !form.dataFim) return 0
  const days = diffDays(form.dataInicio, form.dataFim)
  return days * Number(selectedVeiculo.value.tarifaDiaria)
})

function validateForm() {
  if (!form.veiculoId) return 'Seleciona um veículo.'
  if (!form.clienteId) return 'Seleciona um cliente.'
  if (!form.dataInicio) return 'A data de início é obrigatória.'
  if (!form.dataFim) return 'A data de fim é obrigatória.'
  if (new Date(form.dataFim) <= new Date(form.dataInicio)) {
    return 'A data de fim tem de ser posterior à data de início.'
  }
  if (form.quilometragemInicial < 0) {
    return 'A quilometragem inicial não pode ser negativa.'
  }
  return ''
}

async function submitForm() {
  localError.value = validateForm()
  if (localError.value) return

  saving.value = true
  try {
    await contratosStore.createContrato({
      veiculoId: Number(form.veiculoId),
      clienteId: Number(form.clienteId),
      dataInicio: form.dataInicio,
      dataFim: form.dataFim,
      quilometragemInicial: Number(form.quilometragemInicial)
    })

    router.push('/contratos')
  } catch {
    // erro tratado na store
  } finally {
    saving.value = false
  }
}
</script>

<template>
  <section>
    <div class="page-header">
      <div>
        <h2>Novo contrato</h2>
        <p>Criação de contrato de aluguer</p>
      </div>
    </div>

    <form class="form-card" @submit.prevent="submitForm">
      <p v-if="localError" class="alert alert-error">{{ localError }}</p>
      <p v-if="contratosStore.error" class="alert alert-error">{{ contratosStore.error }}</p>

      <div class="form-grid">
        <div class="form-field">
          <label>Veículo</label>
          <select v-model.number="form.veiculoId">
            <option :value="0">Seleciona</option>
            <option v-for="item in veiculosStore.items" :key="item.id" :value="item.id">
              {{ item.marca }} {{ item.modelo }} - {{ item.matricula }}
            </option>
          </select>
        </div>

        <div class="form-field">
          <label>Cliente</label>
          <select v-model.number="form.clienteId">
            <option :value="0">Seleciona</option>
            <option v-for="item in clientesStore.items" :key="item.id" :value="item.id">
              {{ item.nomeCompleto }}
            </option>
          </select>
        </div>

        <div class="form-field">
          <label>Data de início</label>
          <input v-model="form.dataInicio" type="date" />
        </div>

        <div class="form-field">
          <label>Data de fim</label>
          <input v-model="form.dataFim" type="date" />
        </div>

        <div class="form-field">
          <label>Quilometragem inicial</label>
          <input v-model.number="form.quilometragemInicial" type="number" min="0" />
        </div>
      </div>

      <div class="summary-box">
        <p><strong>Estimativa do valor:</strong> {{ formatCurrency(estimatedValue) }}</p>
      </div>

      <div class="form-actions">
        <button type="button" class="btn btn-secondary" @click="$router.push('/contratos')">Cancelar</button>
        <button type="submit" class="btn btn-primary" :disabled="saving">
          {{ saving ? 'A guardar...' : 'Guardar' }}
        </button>
      </div>
    </form>
  </section>
</template>
