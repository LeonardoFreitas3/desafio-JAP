export function formatCurrency(value: number): string {
  return new Intl.NumberFormat('pt-PT', {
    style: 'currency',
    currency: 'EUR'
  }).format(value)
}

export function formatDate(value: string): string {
  if (!value) return '-'
  return new Date(value).toLocaleDateString('pt-PT')
}

export function diffDays(start: string, end: string): number {
  const startDate = new Date(start)
  const endDate = new Date(end)

  const ms = endDate.getTime() - startDate.getTime()
  const days = Math.ceil(ms / (1000 * 60 * 60 * 24))

  return days > 0 ? days : 0
}