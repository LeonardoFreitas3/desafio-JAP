export function isEmailValid(email: string): boolean {
  return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)
}

export function isPhoneValid(phone: string): boolean {
  return /^[0-9+()\-\s]{9,20}$/.test(phone)
}

export function isLicenseValid(value: string): boolean {
  return value.trim().length >= 5
}

export function isMatriculaValid(value: string): boolean {
  return value.trim().length >= 6
}

export function isYearValid(year: number): boolean {
  const currentYear = new Date().getFullYear()
  return year >= 1980 && year <= currentYear + 1
}

export function isPositiveNumber(value: number): boolean {
  return Number.isFinite(value) && value > 0
}