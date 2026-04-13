export type EstadoVeiculo = 'Disponivel' | 'Alugado'

export interface Veiculo {
  id: number
  marca: string
  modelo: string
  matricula: string
  ano: number
  tipoCombustivel: string
  tarifaDiaria: number
  estado: EstadoVeiculo
}

export interface VeiculoPayload {
  marca: string
  modelo: string
  matricula: string
  ano: number
  tipoCombustivel: string
  tarifaDiaria: number
  estado: EstadoVeiculo
}