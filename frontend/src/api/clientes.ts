import { ErrorSinSesion } from './sesion'

// Clientes en el Portal (backend: ClientesController).

export interface Accion {
  descripcion: string
  fecha: string | null // yyyy-mm-dd
}

export type EstadoVisible =
  | 'Pago pendiente'
  | 'Pago realizado'
  | 'Programa en proceso'
  | 'Programa finalizado'

export interface ClienteFila {
  id: string
  nombre: string
  fenotipo: string | null
  email: string
  telefono: string
  plan: string | null
  estadoId: number
  estadoVisible: EstadoVisible
  ultimaAccion: Accion | null
  proximaAccion: Accion | null
}

export interface PanelClientes {
  indicadores: { total: number; activos: number; inscriptos: number; pagoPendiente: number }
  estados: { id: number; descripcion: string }[]
  clientes: ClienteFila[]
}

export async function obtenerPanel(): Promise<PanelClientes> {
  const respuesta = await fetch('/api/clientes')
  if (respuesta.status === 401) {
    throw new ErrorSinSesion('La sesión venció.')
  }
  if (!respuesta.ok) {
    throw new Error(`Error ${respuesta.status} al cargar los clientes.`)
  }
  return respuesta.json()
}
