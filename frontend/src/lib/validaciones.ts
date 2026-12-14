export const EMAIL_VALIDO = /^[^\s@]+@[^\s@]+\.[^\s@]+$/

// Fecha local en formato yyyy-mm-dd (el de los campos de fecha).
function aFechaIso(fecha: Date): string {
  const mm = String(fecha.getMonth() + 1).padStart(2, '0')
  const dd = String(fecha.getDate()).padStart(2, '0')
  return `${fecha.getFullYear()}-${mm}-${dd}`
}

export function fechaDeHoy(): string {
  return aFechaIso(new Date())
}

// Fecha máxima de nacimiento para tener 18 años hoy.
export function fechaMaximaNacimiento(): string {
  const hoy = new Date()
  return aFechaIso(new Date(hoy.getFullYear() - 18, hoy.getMonth(), hoy.getDate()))
}
