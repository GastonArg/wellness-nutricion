export class ErrorDemasiadosIntentos extends Error {}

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
