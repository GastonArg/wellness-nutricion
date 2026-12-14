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
  nuevoDesdeWeb: boolean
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
  transiciones: Transicion[]
  acciones: Opcion[]
}

// Cambio de estado previsto en el flujo del programa.
export interface Transicion {
  origenId: number
  destinoId: number
  evento: string
  requiereConfirmacion: boolean
}

export interface PanelClientes {
  indicadores: { total: number; activos: number; inscriptos: number; pagoPendiente: number }
  catalogos: Catalogos
  clientes: ClienteFila[]
}

export async function obtenerPanel(): Promise<PanelClientes> {
  const respuesta = await fetch('/api/clientes')
  await verificar(respuesta)
  return respuesta.json()
}

// Datos que se cargan igual en el alta y en la edición.
export interface DatosCliente {
  nombre: string
  email: string
  codigoArea: string
  numeroTelefono: string
  fenotipoId: number | null
  planId: number | null
  fechaInscripcion: string | null
  fechaNacimiento: string | null
  objetivoId: number | null
  observacion: string
}

export type AltaCliente = DatosCliente & { estadoId: number }

// forzar: guardar aunque otra persona lo haya modificado desde que se abrió.
export type EdicionCliente = DatosCliente & {
  pagoRecibido: boolean
  fechaPago: string | null
  estadoId: number
  // La que queda pendiente después de guardar.
  proximaAccionId: number | null
  fechaProgramada: string | null
  // La que estaba programada, si se hizo. Sin fecha, la del día.
  marcarRealizadaId: number | null
  fechaRealizada: string | null
  // Una que se hizo sin programarla.
  ultimaAccionId: number | null
  fechaUltimaAccion: string | null
  version: string
  forzar: boolean
  confirmarEstado: boolean
}

export type AccionProgramada = Opcion & { fecha: string | null }

export interface ClienteDetalle {
  id: string
  nombre: string
  email: string
  telefono: string
  fenotipo: Opcion | null
  plan: Opcion | null
  objetivo: Opcion | null
  estadoId: number
  estado: string
  estadoVisible: EstadoVisible
  pagoRecibido: boolean
  fechaPago: string | null
  fechaInscripcion: string
  fechaNacimiento: string | null
  observacion: string | null
  origen: 'test_efca' | 'manual'
  ultimaAccion: Accion | null
  proximaAccion: AccionProgramada | null
  version: string
  nuevoDesdeWeb: boolean // llegó por la web y el equipo todavía no la revisó
}

// Autor nulo: no lo hizo una administradora (por ejemplo, la persona repitió el test).
export interface Cambio {
  autor: string | null
  descripcion: string
}

// Acciones (primero la pendiente) y auditoría, de lo más nuevo a lo más viejo.
export interface Historial {
  acciones: AccionHistorial[]
  actividad: Actividad[]
}

export interface AccionHistorial {
  id: string
  descripcion: string
  fechaRealizada: string | null // nula: es la pendiente
  fechaProgramada: string | null
  autor: string | null
}

export interface Actividad extends Cambio {
  id: string
  fecha: string // fecha y hora, UTC
}

// Ya hay un cliente con ese correo.
export interface ClienteExistente {
  id: string
  nombre: string
  eliminado: boolean
}

export class ErrorCorreoExistente extends Error {
  readonly cliente: ClienteExistente

  constructor(cliente: ClienteExistente) {
    super('Ya existe un cliente con ese correo.')
    this.cliente = cliente
  }
}

// Alguien modificó al cliente desde que se abrió la ficha.
export class ErrorClienteModificado extends Error {
  readonly cambios: Cambio[]

  constructor(cambios: Cambio[]) {
    super('El cliente cambió mientras estaba abierto.')
    this.cambios = cambios
  }
}

// El cambio de estado es una excepción: hay que confirmarlo.
export class ErrorConfirmarEstado extends Error {}

export class ErrorClienteInexistente extends Error {}

export async function obtenerCliente(id: string): Promise<ClienteDetalle> {
  const respuesta = await fetch(`/api/clientes/${id}`)
  await verificar(respuesta)
  return respuesta.json()
}

export async function obtenerHistorial(id: string): Promise<Historial> {
  const respuesta = await fetch(`/api/clientes/${id}/historial`)
  await verificar(respuesta)
  return respuesta.json()
}

export async function crearCliente(alta: AltaCliente): Promise<void> {
  await verificar(await enviar('/api/clientes', 'POST', alta))
}

export async function editarCliente(id: string, edicion: EdicionCliente): Promise<void> {
  await verificar(await enviar(`/api/clientes/${id}`, 'PUT', edicion))
}

// Quita la etiqueta "Nuevo desde la web" sin editar (HU-22).
export async function revisarCliente(id: string): Promise<void> {
  await verificar(await fetch(`/api/clientes/${id}/revisado`, { method: 'POST' }))
}

// Baja lógica: deja de verse, pero se conservan sus datos y su historial.
export async function eliminarCliente(id: string): Promise<void> {
  await verificar(await fetch(`/api/clientes/${id}`, { method: 'DELETE' }))
}

export async function restaurarCliente(id: string): Promise<void> {
  await verificar(await fetch(`/api/clientes/${id}/restaurar`, { method: 'POST' }))
}

function enviar(ruta: string, method: string, cuerpo: unknown): Promise<Response> {
  return fetch(ruta, {
    method,
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(cuerpo),
  })
}

async function verificar(respuesta: Response): Promise<void> {
  if (respuesta.ok) return
  switch (respuesta.status) {
    case 400:
      throw new ErrorValidacion((await respuesta.json()).errors ?? {})
    case 401:
      throw new ErrorSinSesion('La sesión venció.')
    case 404:
      throw new ErrorClienteInexistente('El cliente no existe.')
    case 409:
      throw new ErrorCorreoExistente(await respuesta.json())
    case 412:
      throw new ErrorClienteModificado((await respuesta.json()).cambios)
    case 428:
      throw new ErrorConfirmarEstado((await respuesta.json()).mensaje)
    default:
      throw new Error(`Error ${respuesta.status} al consultar clientes.`)
  }
}
