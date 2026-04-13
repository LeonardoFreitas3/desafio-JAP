import { http } from './http'
import type { Cliente, ClientePayload } from '@/types/cliente'

export const clientesApi = {
  async getAll() {
    const { data } = await http.get<Cliente[]>('/clientes')
    return data
  },

  async getById(id: number) {
    const { data } = await http.get<Cliente>(`/clientes/${id}`)
    return data
  },

  async create(payload: ClientePayload) {
    const { data } = await http.post<Cliente>('/clientes', payload)
    return data
  },

  async update(id: number, payload: ClientePayload) {
    const { data } = await http.put<Cliente>(`/clientes/${id}`, payload)
    return data
  },

  async remove(id: number) {
    await http.delete(`/clientes/${id}`)
  }
}