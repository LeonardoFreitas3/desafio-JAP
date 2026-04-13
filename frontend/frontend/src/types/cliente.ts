export interface Cliente {
  id: number
  nomeCompleto: string
  email: string
  telefone: string
  cartaConducao: string
}

export interface ClientePayload {
  nomeCompleto: string
  email: string
  telefone: string
  cartaConducao: string
}