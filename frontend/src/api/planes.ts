// Planes y precios de la landing (backend: PlanesController).

export interface Plan {
  codigo: string
  nombre: string
  subtitulo: string | null
  // Nulo = a definir ("Consultar").
  precio: number | null
  moneda: string | null
  leyenda: string | null
  esDestacado: boolean
  // Plan anterior que ya viene incluido: las prestaciones son solo las que se agregan.
  incluyePlan: string | null
  prestaciones: string[]
}

export async function obtenerPlanes(): Promise<Plan[]> {
  const respuesta = await fetch('/api/planes')
  if (!respuesta.ok) {
    throw new Error(`Error ${respuesta.status} al cargar los planes.`)
  }
  return respuesta.json()
}
