// Ingreso y sesión de las administradoras (backend: SesionController, HU-02).

export interface Sesion {
  nombre: string
  nombreCompleto: string | null
  matricula: string | null
  minutosInactividad: number
}

// No hay sesión o venció: hay que volver a ingresar.
export class ErrorSinSesion extends Error {}

// Google validó la cuenta pero no puede entrar, o no se pudo validar. Trae un texto para mostrar.
export class ErrorIngreso extends Error {}

export async function obtenerGoogleClientId(): Promise<string> {
  const respuesta = await fetch('/api/sesion/configuracion')
  if (!respuesta.ok) {
    throw new Error(`Error ${respuesta.status} al preparar el ingreso.`)
  }
  return (await respuesta.json()).googleClientId
}

export async function obtenerSesion(): Promise<Sesion> {
  const respuesta = await fetch('/api/sesion')
  if (respuesta.status === 401) {
    throw new ErrorSinSesion('La sesión no está iniciada.')
  }
  if (!respuesta.ok) {
    throw new Error(`Error ${respuesta.status} al cargar la sesión.`)
  }
  return respuesta.json()
}

export async function ingresarConGoogle(credencial: string): Promise<Sesion> {
  const respuesta = await fetch('/api/sesion/google', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ credencial }),
  })

  if (respuesta.status === 401 || respuesta.status === 403) {
    throw new ErrorIngreso((await respuesta.json()).mensaje)
  }
  if (respuesta.status === 429) {
    throw new ErrorIngreso('Hubo demasiados intentos. Esperá unos minutos y probá de nuevo.')
  }
  if (!respuesta.ok) {
    throw new Error(`Error ${respuesta.status} al ingresar.`)
  }
  return respuesta.json()
}

export async function cerrarSesion(): Promise<void> {
  const respuesta = await fetch('/api/sesion', { method: 'DELETE' })
  if (!respuesta.ok) {
    throw new Error(`Error ${respuesta.status} al cerrar la sesión.`)
  }
}
