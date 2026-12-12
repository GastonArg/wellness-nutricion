import type { Opcion, Transicion } from '../api/clientes'

export const FALTA_PAGO = 'Para pasar a Activo primero marcá Pago recibido.'

export function esActivo(estado: Opcion | undefined): boolean {
  return estado?.descripcion === 'Activo'
}

// Evento del flujo para ese cambio; undefined si es una excepción.
// El servidor aplica la misma regla (4.2) y es el que pide la confirmación.
export function eventoDelCambio(
  transiciones: Transicion[],
  origenId: number,
  destinoId: number,
): string | undefined {
  return transiciones.find(
    (t) => t.origenId === origenId && t.destinoId === destinoId && !t.requiereConfirmacion,
  )?.evento
}
