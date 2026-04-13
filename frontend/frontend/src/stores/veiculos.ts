import { defineStore } from 'pinia'
import { ref } from 'vue'
import { veiculosApi } from '@/api/veiculosApi'
import type { Veiculo, VeiculoPayload } from '@/types/veiculo'

export const useVeiculosStore = defineStore('veiculos', () => {
  const items = ref<Veiculo[]>([])
  const current = ref<Veiculo | null>(null)
  const loading = ref(false)
  const error = ref<string | null>(null)

  async function fetchAll() {
    loading.value = true
    error.value = null
    try {
      items.value = await veiculosApi.getAll()
    } catch (e: any) {
      error.value = e?.response?.data || 'Erro ao carregar veículos.'
    } finally {
      loading.value = false
    }
  }

  async function fetchById(id: number) {
    loading.value = true
    error.value = null
    try {
      current.value = await veiculosApi.getById(id)
    } catch (e: any) {
      error.value = e?.response?.data || 'Erro ao carregar veículo.'
      current.value = null
    } finally {
      loading.value = false
    }
  }

  async function createVeiculo(payload: VeiculoPayload) {
    error.value = null
    try {
      await veiculosApi.create(payload)
    } catch (e: any) {
      error.value = e?.response?.data || 'Erro ao criar veículo.'
      throw e
    }
  }

  async function updateVeiculo(id: number, payload: VeiculoPayload) {
    error.value = null
    try {
      await veiculosApi.update(id, payload)
    } catch (e: any) {
      error.value = e?.response?.data || 'Erro ao atualizar veículo.'
      throw e
    }
  }

  async function deleteVeiculo(id: number) {
    error.value = null
    try {
      await veiculosApi.remove(id)
    } catch (e: any) {
      error.value = e?.response?.data || 'Erro ao remover veículo.'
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
    createVeiculo,
    updateVeiculo,
    deleteVeiculo
  }
})