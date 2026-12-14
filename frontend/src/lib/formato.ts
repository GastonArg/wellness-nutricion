// yyyy-mm-dd → dd/mm/yyyy, sin pasar por Date para que la zona horaria no corra el día.
export function formatearFecha(fecha: string): string {
  return fecha.split('-').reverse().join('/')
}

const FECHA_HORA = new Intl.DateTimeFormat('es-AR', {
  timeZone: 'America/Argentina/Buenos_Aires',
  day: '2-digit',
  month: '2-digit',
  year: 'numeric',
  hour: '2-digit',
  minute: '2-digit',
  hourCycle: 'h23',
})

// Momento en UTC → "12/12/2026, 19:30", siempre en hora argentina.
export function formatearFechaHora(momento: string): string {
  return FECHA_HORA.format(new Date(momento))
}

// "Mail Semana 1, el 20/09/2026"
export function describirAccion(accion: { descripcion: string; fecha: string | null }): string {
  return accion.fecha
    ? `${accion.descripcion}, el ${formatearFecha(accion.fecha)}`
    : accion.descripcion
}

// Para buscar sin distinguir mayúsculas ni tildes ("maria" encuentra "María").
export function normalizarBusqueda(texto: string): string {
  return texto
    .trim()
    .normalize('NFD')
    .replace(/\p{Diacritic}/gu, '')
    .toLowerCase()
}

// 25000 → "$ 25.000"; con centavos solo si los hay ("$ 25.000,50").
export function formatearPrecio(precio: number): string {
  const decimales = Number.isInteger(precio) ? 0 : 2
  // "always": sin eso, es-AR no pone el punto en números de cuatro cifras.
  const numero = precio.toLocaleString('es-AR', {
    minimumFractionDigits: decimales,
    maximumFractionDigits: decimales,
    useGrouping: 'always',
  })
  return `$ ${numero}`
}
