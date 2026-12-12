import { ErrorValidacion } from './errores'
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

export interface Opcion {
  id: number
  descripcion: string
}

export interface Catalogos {
  estados: Opcion[]
  planes: Opcion[]
  fenotipos: Opcion[]
  objetivos: Opcion[]
}

export interface PanelClientes {
  indicadores: { total: number; activos: number; inscriptos: number; pagoPendiente: number }
  catalogos: Catalogos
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

export interface AltaCliente {
  nombre: string
  email: string
  codigoArea: string
  numeroTelefono: string
  fenotipoId: number | null
  planId: number | null
  estadoId: number
  fechaInscripcion: string | null
  fechaNacimiento: string | null
  objetivoId: number | null
  observacion: string
}

// Ya hay un cliente con ese correo.
export class ErrorCorreoExistente extends Error {
  readonly cliente: { id: string; nombre: string }

  constructor(cliente: { id: string; nombre: string }) {
    super('Ya existe un cliente con ese correo.')
    this.cliente = cliente
  }
}

export async function crearCliente(alta: AltaCliente): Promise<{ id: string }> {
  const respuesta = await fetch('/api/clientes', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(alta),
  })

  if (respuesta.status === 400) {
    throw new ErrorValidacion((await respuesta.json()).errors ?? {})
  }
  if (respuesta.status === 401) {
    throw new ErrorSinSesion('La sesión venció.')
  }
  if (respuesta.status === 409) {
    throw new ErrorCorreoExistente(await respuesta.json())
  }
  if (!respuesta.ok) {
    throw new Error(`Error ${respuesta.status} al guardar el cliente.`)
  }
  return respuesta.json()
}
