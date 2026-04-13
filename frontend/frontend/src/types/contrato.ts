export interface Contrato {
  id: number
  veiculoId: number
  veiculoNome: string
  matricula: string
  clienteId: number
  clienteNome: string
  dataInicio: string
  dataFim: string
  quilometragemInicial: number
  valorTotal: number
}

export interface ContratoCreatePayload {
  veiculoId: number
  clienteId: number
  dataInicio: string
  dataFim: string
  quilometragemInicial: number
}