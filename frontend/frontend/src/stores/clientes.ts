import { defineStore } from 'pinia'
import { ref } from 'vue'
import { clientesApi } from '@/api/clientesApi'
import type { Cliente, ClientePayload } from '@/types/cliente'

export const useClientesStore = defineStore('clientes', () => {
  const items = ref<Cliente[]>([])
  const current = ref<Cliente | null>(null)
  const loading = ref(false)
  const error = ref<string | null>(null)

  async function fetchAll() {
    loading.value = true
    error.value = null
    try {
      items.value = await clientesApi.getAll()
    } catch (e: any) {
      error.value = e?.response?.data || 'Erro ao carregar clientes.'
    } finally {
      loading.value = false
    }
  }

  async function fetchById(id: number) {
    loading.value = true
    error.value = null
    try {
      current.value = await clientesApi.getById(id)
    } catch (e: any) {
      error.value = e?.response?.data || 'Erro ao carregar cliente.'
      current.value = null
    } finally {
      loading.value = false
    }
  }

  async function createCliente(payload: ClientePayload) {
    error.value = null
    try {
      await clientesApi.create(payload)
    } catch (e: any) {
      error.value = e?.response?.data || 'Erro ao criar cliente.'
      throw e
    }
  }

  async function updateCliente(id: number, payload: ClientePayload) {
    error.value = null
    try {
      await clientesApi.update(id, payload)
    } catch (e: any) {
      error.value = e?.response?.data || 'Erro ao atualizar cliente.'
      throw e
    }
  }

  async function deleteCliente(id: number) {
    error.value = null
    try {
      await clientesApi.remove(id)
    } catch (e: any) {
      error.value = e?.response?.data || 'Erro ao remover cliente.'
      throw e
    }
  }

  return {
    items,
    current,
    loading,
    error,
    fetchAll,
    fetchById,
    createCliente,
    updateCliente,
    deleteCliente
  }
})