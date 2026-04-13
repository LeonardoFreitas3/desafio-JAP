import { http } from './http'
import type { Contrato, ContratoCreatePayload } from '@/types/contrato'

export const contratosApi = {
  async getAll() {
    const { data } = await http.get<Contrato[]>('/contratos')
    return data
  },

  async getById(id: number) {
    const { data } = await http.get<Contrato>(`/contratos/${id}`)
    return data
  },

  async create(payload: ContratoCreatePayload) {
    const { data } = await http.post<Contrato>('/contratos', payload)
    return data
  }
}