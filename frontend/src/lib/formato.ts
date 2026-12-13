// yyyy-mm-dd → dd/mm/yyyy, sin pasar por Date para que la zona horaria no corra el día.
export function formatearFecha(fecha: string): string {
  return fecha.split('-').reverse().join('/')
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
