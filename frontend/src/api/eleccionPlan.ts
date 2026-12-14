import { ErrorDemasiadosIntentos, ErrorValidacion } from './errores'

// Elección de plan (backend: EleccionPlanController).

export interface EleccionPlan {
  planCodigo: string | null
  planNombre: string | null
  pagoRecibido: boolean
  contacto: Contacto | null
}

// Canales del equipo, según la configuración del servidor.
export interface Contacto {
  whatsApp: string | null
  correo: string | null
}

export interface PlanConfirmado {
  plan: string
  // Nulo = el equipo informa el monto.
  precio: number | null
  moneda: string | null
  // Nulo si no hay precio o si falta configurar los datos bancarios.
  pago: { alias: string | null; cbu: string | null; titular: string; banco: string | null } | null
  contacto: Contacto | null
}

export interface DatosContacto {
  nombre: string
  email: string
  codigoArea: string
  numeroTelefono: string
}

export class ErrorEnlaceInvalido extends Error {}

export class ErrorYaPago extends Error {
  readonly contacto: Contacto | null

  constructor(contacto: Contacto | null) {
    super('El pago ya está registrado.')
    this.contacto = contacto
  }
}

const RUTA = '/api/eleccion-plan'
const conToken = (token: string) => `${RUTA}/${encodeURIComponent(token)}`

// Con el enlace personal, después del test (HU-18).
export async function obtenerEleccion(token: string): Promise<EleccionPlan> {
  return (await pedir(conToken(token))).json()
}

export async function elegirPlan(token: string, plan: string): Promise<PlanConfirmado> {
  return (await pedir(conToken(token), 'PUT', { plan })).json()
}

// Sin haber hecho el test, con los datos de contacto (HU-19).
export async function elegirPlanSinTest(
  plan: string,
  datos: DatosContacto,
): Promise<PlanConfirmado> {
  return (await pedir(RUTA, 'POST', { plan, ...datos })).json()
}

async function pedir(ruta: string, method = 'GET', cuerpo?: object): Promise<Response> {
  const respuesta = await fetch(ruta, {
    method,
    headers: cuerpo && { 'Content-Type': 'application/json' },
    body: cuerpo && JSON.stringify(cuerpo),
  })

  if (respuesta.status === 404) throw new ErrorEnlaceInvalido('El enlace no es válido o venció.')
  if (respuesta.status === 409) throw new ErrorYaPago((await respuesta.json()).contacto)
  if (respuesta.status === 429) throw new ErrorDemasiadosIntentos('Demasiados intentos.')
  if (respuesta.status === 400) {
    const problema = await respuesta.json()
    throw new ErrorValidacion(problema.errors ?? {})
  }
  if (!respuesta.ok) throw new Error(`Error ${respuesta.status} en la elección de plan.`)
  return respuesta
}
