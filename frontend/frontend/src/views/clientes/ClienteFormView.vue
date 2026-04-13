<script setup lang="ts">
import { computed, onMounted, reactive, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useClientesStore } from '@/stores/clientes'
import { isEmailValid, isLicenseValid, isPhoneValid } from '@/utils/validators'

const route = useRoute()
const router = useRouter()
const store = useClientesStore()

const isEditMode = computed(() => Boolean(route.params.id))
const id = computed(() => Number(route.params.id))

const form = reactive({
  nomeCompleto: '',
  email: '',
  telefone: '',
  cartaConducao: ''
})

const localError = ref('')
const saving = ref(false)

function validateForm() {
  if (!form.nomeCompleto.trim()) return 'O nome completo é obrigatório.'
  if (!isEmailValid(form.email)) return 'O email é inválido.'
  if (!isPhoneValid(form.telefone)) return 'O telefone é inválido.'
  if (!isLicenseValid(form.cartaConducao)) return 'A carta de condução é inválida.'
  return ''
}

onMounted(async () => {
  if (!isEditMode.value) return

  await store.fetchById(id.value)
  if (!store.current) return

  form.nomeCompleto = store.current.nomeCompleto
  form.email = store.current.email
  form.telefone = store.current.telefone
  form.cartaConducao = store.current.cartaConducao
})

async function submitForm() {
  localError.value = validateForm()
  if (localError.value) return

  saving.value = true
  try {
    if (isEditMode.value) {
      await store.updateCliente(id.value, { ...form })
    } else {
      await store.createCliente({ ...form })
    }

    router.push('/clientes')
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
        <h2>{{ isEditMode ? 'Editar cliente' : 'Novo cliente' }}</h2>
        <p>Preenche os dados do cliente</p>
      </div>
    </div>

    <form class="form-card" @submit.prevent="submitForm">
      <p v-if="localError" class="alert alert-error">{{ localError }}</p>
      <p v-if="store.error" class="alert alert-error">{{ store.error }}</p>

      <div class="form-grid">
        <div class="form-field full-width">
          <label>Nome completo</label>
          <input v-model="form.nomeCompleto" type="text" />
        </div>

        <div class="form-field">
          <label>Email</label>
          <input v-model="form.email" type="email" />
        </div>

        <div class="form-field">
          <label>Telefone</label>
          <input v-model="form.telefone" type="text" />
        </div>

        <div class="form-field">
          <label>Carta de condução</label>
          <input v-model="form.cartaConducao" type="text" />
        </div>
      </div>

      <div class="form-actions">
        <button type="button" class="btn btn-secondary" @click="$router.push('/clientes')">Cancelar</button>
        <button type="submit" class="btn btn-primary" :disabled="saving">
          {{ saving ? 'A guardar...' : 'Guardar' }}
        </button>
      </div>
    </form>
  </section>
</template>
