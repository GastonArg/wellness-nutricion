// yyyy-mm-dd → dd/mm/yyyy, sin pasar por Date para que la zona horaria no corra el día.
export function formatearFecha(fecha: string): string {
  return fecha.split('-').reverse().join('/')
}

// Para buscar sin distinguir mayúsculas ni tildes ("maria" encuentra "María").
export function normalizarBusqueda(texto: string): string {
  return texto
    .trim()
    .normalize('NFD')
    .replace(/\p{Diacritic}/gu, '')
    .toLowerCase()
}
