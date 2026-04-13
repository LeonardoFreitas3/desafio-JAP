import { defineStore } from 'pinia'
import { ref } from 'vue'
import { contratosApi } from '@/api/contratosApi'
import type { Contrato, ContratoCreatePayload } from '@/types/contrato'

export const useContratosStore = defineStore('contratos', () => {
  const items = ref<Contrato[]>([])
  const loading = ref(false)
  const error = ref<string | null>(null)

  async function fetchAll() {
    loading.value = true
    error.value = null
    try {
      items.value = await contratosApi.getAll()
    } catch (e: any) {
      error.value = e?.response?.data || 'Erro ao carregar contratos.'
    } finally {
      loading.value = false
    }
  }

  async function createContrato(payload: ContratoCreatePayload) {
    error.value = null
    try {
      await contratosApi.create(payload)
    } catch (e: any) {
      error.value = e?.response?.data || 'Erro ao criar contrato.'
      throw e
    }
  }

  return {
    items,
    loading,
    error,
    fetchAll,
    createContrato
  }
})