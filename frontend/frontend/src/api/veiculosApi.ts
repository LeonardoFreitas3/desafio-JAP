import { http } from './http'
import type { Veiculo, VeiculoPayload } from '@/types/veiculo'

export const veiculosApi = {
  async getAll() {
    const { data } = await http.get<Veiculo[]>('/veiculos')
    return data
  },

  async getById(id: number) {
    const { data } = await http.get<Veiculo>(`/veiculos/${id}`)
    return data
  },

  async create(payload: VeiculoPayload) {
    const { data } = await http.post<Veiculo>('/veiculos', payload)
    return data
  },

  async update(id: number, payload: VeiculoPayload) {
    const { data } = await http.put<Veiculo>(`/veiculos/${id}`, payload)
    return data
  },

  async remove(id: number) {
    await http.delete(`/veiculos/${id}`)
  }
}