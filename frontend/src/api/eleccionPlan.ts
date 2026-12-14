import { ErrorValidacion } from './errores'

// Elección de plan con el enlace personal (backend: EleccionPlanController).

export interface EleccionPlan {
  planCodigo: string | null
  planNombre: string | null
  pagoRecibido: boolean
}

export class ErrorEnlaceInvalido extends Error {}

export class ErrorYaPago extends Error {}

const ruta = (token: string) => `/api/eleccion-plan/${encodeURIComponent(token)}`

export async function obtenerEleccion(token: string): Promise<EleccionPlan> {
  return leer(await fetch(ruta(token)))
}

export async function elegirPlan(token: string, plan: string): Promise<EleccionPlan> {
  return leer(
    await fetch(ruta(token), {
      method: 'PUT',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ plan }),
    }),
  )
}

async function leer(respuesta: Response): Promise<EleccionPlan> {
  if (respuesta.status === 404) throw new ErrorEnlaceInvalido('El enlace no es válido o venció.')
  if (respuesta.status === 409) throw new ErrorYaPago('El pago ya está registrado.')
  if (respuesta.status === 400) {
    const problema = await respuesta.json()
    throw new ErrorValidacion(problema.errors ?? {})
  }
  if (!respuesta.ok) throw new Error(`Error ${respuesta.status} en la elección de plan.`)
  return respuesta.json()
}
