<script setup lang="ts">
import { computed, onMounted, reactive, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useVeiculosStore } from '@/stores/veiculos'
import { isMatriculaValid, isPositiveNumber, isYearValid } from '@/utils/validators'
import type { EstadoVeiculo } from '@/types/veiculo'

const route = useRoute()
const router = useRouter()
const store = useVeiculosStore()

const isEditMode = computed(() => Boolean(route.params.id))
const id = computed(() => Number(route.params.id))

const form = reactive({
  marca: '',
  modelo: '',
  matricula: '',
  ano: new Date().getFullYear(),
  tipoCombustivel: '',
  tarifaDiaria: 0,
  estado: 'Disponivel' as EstadoVeiculo
})

const localError = ref('')
const saving = ref(false)

function validateForm() {
  if (!form.marca.trim()) return 'A marca é obrigatória.'
  if (!form.modelo.trim()) return 'O modelo é obrigatório.'
  if (!isMatriculaValid(form.matricula)) return 'A matrícula é inválida.'
  if (!isYearValid(Number(form.ano))) return 'O ano é inválido.'
  if (!form.tipoCombustivel.trim()) return 'O tipo de combustível é obrigatório.'
  if (!isPositiveNumber(Number(form.tarifaDiaria))) return 'A tarifa diária tem de ser superior a zero.'
  return ''
}

onMounted(async () => {
  if (!isEditMode.value) return

  await store.fetchById(id.value)
  if (!store.current) return

  form.marca = store.current.marca
  form.modelo = store.current.modelo
  form.matricula = store.current.matricula
  form.ano = store.current.ano
  form.tipoCombustivel = store.current.tipoCombustivel
  form.tarifaDiaria = store.current.tarifaDiaria
  form.estado = store.current.estado
})

async function submitForm() {
  localError.value = validateForm()
  if (localError.value) return

  saving.value = true
  try {
    if (isEditMode.value) {
      await store.updateVeiculo(id.value, { ...form })
    } else {
      await store.createVeiculo({ ...form })
    }

    router.push('/veiculos')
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
        <h2>{{ isEditMode ? 'Editar veículo' : 'Novo veículo' }}</h2>
        <p>Preenche os dados do veículo</p>
      </div>
    </div>

    <form class="form-card" @submit.prevent="submitForm">
      <p v-if="localError" class="alert alert-error">{{ localError }}</p>
      <p v-if="store.error" class="alert alert-error">{{ store.error }}</p>

      <div class="form-grid">
        <div class="form-field">
          <label>Marca</label>
          <input v-model="form.marca" type="text" />
        </div>

        <div class="form-field">
          <label>Modelo</label>
          <input v-model="form.modelo" type="text" />
        </div>

        <div class="form-field">
          <label>Matrícula</label>
          <input v-model="form.matricula" type="text" />
        </div>

        <div class="form-field">
          <label>Ano</label>
          <input v-model.number="form.ano" type="number" />
        </div>

        <div class="form-field">
          <label>Tipo de combustível</label>
          <select v-model="form.tipoCombustivel">
            <option value="">Seleciona</option>
            <option value="Gasolina">Gasolina</option>
            <option value="Diesel">Diesel</option>
            <option value="Híbrido">Híbrido</option>
            <option value="Elétrico">Elétrico</option>
          </select>
        </div>

        <div class="form-field">
          <label>Tarifa diária</label>
          <input v-model.number="form.tarifaDiaria" type="number" step="0.01" />
        </div>

        <div class="form-field">
          <label>Estado</label>
          <select v-model="form.estado">
            <option value="Disponivel">Disponível</option>
            <option value="Alugado">Alugado</option>
          </select>
        </div>
      </div>

      <div class="form-actions">
        <button type="button" class="btn btn-secondary" @click="$router.push('/veiculos')">Cancelar</button>
        <button type="submit" class="btn btn-primary" :disabled="saving">
          {{ saving ? 'A guardar...' : 'Guardar' }}
        </button>
      </div>
    </form>
  </section>
</template>
