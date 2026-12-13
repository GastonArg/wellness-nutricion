import type { AccionProgramada, EdicionCliente } from '../api/clientes'
import { fechaDeHoy } from '../lib/validaciones'

// Acciones de seguimiento como las maneja el formulario: vacío = sin dato.
export interface DatosAcciones {
  proximaAccionId: string
  fechaProgramada: string
  // La acción que estaba programada ya se hizo.
  marcada: boolean
  fechaRealizada: string
  // Acción hecha sin programar.
  ultimaAccionId: string
  fechaUltimaAccion: string
}

export function accionesIniciales(programada: AccionProgramada | null): DatosAcciones {
  return {
    ...proximaDe(programada),
    marcada: false,
    fechaRealizada: '',
    ultimaAccionId: '',
    fechaUltimaAccion: '',
  }
}

// Al marcarla se libera la próxima, salvo que ya se haya elegido otra. Al deshacer, vuelve.
export function alternarMarcada(datos: DatosAcciones, programada: AccionProgramada): DatosAcciones {
  const original = proximaDe(programada)
  if (datos.marcada) {
    return {
      ...datos,
      marcada: false,
      fechaRealizada: '',
      ...(datos.proximaAccionId ? {} : original),
    }
  }
  const sinTocar =
    datos.proximaAccionId === original.proximaAccionId &&
    datos.fechaProgramada === original.fechaProgramada
  return {
    ...datos,
    marcada: true,
    fechaRealizada: fechaDeHoy(),
    ...(sinTocar ? proximaDe(null) : {}),
  }
}

export const SIN_ERRORES_DE_ACCIONES = {
  proximaAccionId: undefined,
  fechaProgramada: undefined,
  marcarRealizadaId: undefined,
  fechaRealizada: undefined,
  ultimaAccionId: undefined,
  fechaUltimaAccion: undefined,
}

export function validarAcciones(datos: DatosAcciones): Record<string, string> {
  const errores: Record<string, string> = {}
  const futura = 'La fecha en que se realizó no puede ser futura.'
  if (datos.marcada && datos.fechaRealizada > fechaDeHoy()) errores.fechaRealizada = futura
  if (datos.proximaAccionId && !datos.fechaProgramada) {
    errores.fechaProgramada = 'Ingresá la fecha programada.'
  }
  if (datos.fechaUltimaAccion > fechaDeHoy()) errores.fechaUltimaAccion = futura
  return errores
}

export function aSolicitud(
  datos: DatosAcciones,
  programada: AccionProgramada | null,
): Pick<
  EdicionCliente,
  | 'proximaAccionId'
  | 'fechaProgramada'
  | 'marcarRealizadaId'
  | 'fechaRealizada'
  | 'ultimaAccionId'
  | 'fechaUltimaAccion'
> {
  return {
    proximaAccionId: datos.proximaAccionId ? Number(datos.proximaAccionId) : null,
    fechaProgramada: datos.fechaProgramada || null,
    marcarRealizadaId: datos.marcada && programada ? programada.id : null,
    fechaRealizada: datos.fechaRealizada || null,
    ultimaAccionId: datos.ultimaAccionId ? Number(datos.ultimaAccionId) : null,
    fechaUltimaAccion: datos.fechaUltimaAccion || null,
  }
}

function proximaDe(programada: AccionProgramada | null) {
  return {
    proximaAccionId: String(programada?.id ?? ''),
    fechaProgramada: programada?.fecha ?? '',
  }
}
