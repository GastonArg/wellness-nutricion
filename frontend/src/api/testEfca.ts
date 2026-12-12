// Llamadas a la API del test EFCA (backend: TestEfcaController).

export interface Pregunta {
  id: number
  orden: number
  texto: string
}

export interface Objetivo {
  id: number
  descripcion: string
}

export interface TextoConsentimiento {
  id: number
  version: string
  titulo: string
  contenido: string
}

export interface FormularioTest {
  preguntas: Pregunta[]
  objetivos: Objetivo[]
  consentimiento: TextoConsentimiento
}

export type Nivel = 'bajo' | 'medio' | 'alto'

export interface ResultadoTest {
  token: string
  email: string
  predominante: {
    codigo: string
    nombre: string
    icono: string | null
    nivel: Nivel
    descripcion: string
  }
  fenotipos: {
    codigo: string
    nombre: string
    puntaje: number
    puntajeMax: number
    nivel: Nivel
    esPredominante: boolean
  }[]
}

export interface EnvioTest {
  idEnvio: string
  respuestas: { preguntaId: number; valor: number }[]
  nombre: string
  email: string
  codigoArea: string
  numeroTelefono: string
  fechaNacimiento: string | null
  objetivoId: number | null
  textoConsentimientoId: number
  aceptaConsentimiento: boolean
}

// Error de validación del servidor: mensajes por campo (claves en camelCase).
export class ErrorValidacion extends Error {
  readonly errores: Record<string, string[]>

  constructor(errores: Record<string, string[]>) {
    super('Hay datos para corregir.')
    this.errores = Object.fromEntries(
      Object.entries(errores).map(([campo, mensajes]) => [
        campo.charAt(0).toLowerCase() + campo.slice(1),
        mensajes,
      ]),
    )
  }
}

export class ErrorNoEncontrado extends Error {}

export class ErrorDemasiadosIntentos extends Error {}

export async function obtenerFormulario(): Promise<FormularioTest> {
  const respuesta = await fetch('/api/test-efca/formulario')
  if (!respuesta.ok) {
    throw new Error(`Error ${respuesta.status} al cargar el test.`)
  }
  return respuesta.json()
}

export async function enviarTest(envio: EnvioTest): Promise<ResultadoTest> {
  const respuesta = await fetch('/api/test-efca', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(envio),
  })

  if (respuesta.status === 400) {
    const problema = await respuesta.json()
    throw new ErrorValidacion(problema.errors ?? {})
  }
  if (respuesta.status === 429) {
    throw new ErrorDemasiadosIntentos('Demasiados intentos.')
  }
  if (!respuesta.ok) {
    throw new Error(`Error ${respuesta.status} al guardar el test.`)
  }
  return respuesta.json()
}

export async function obtenerResultado(token: string): Promise<ResultadoTest> {
  const respuesta = await fetch(`/api/test-efca/resultado/${encodeURIComponent(token)}`)
  if (respuesta.status === 404) {
    throw new ErrorNoEncontrado('El enlace no es válido o venció.')
  }
  if (!respuesta.ok) {
    throw new Error(`Error ${respuesta.status} al cargar el resultado.`)
  }
  return respuesta.json()
}
