import { isPossiblePhoneNumber, parsePhoneNumberFromString } from 'libphonenumber-js'

// Formato del teléfono (modelo V5.0, regla 4.8). Mismas reglas que el servidor
// (backend/Services/Telefono.cs), que es el que decide.

export const TELEFONO_VACIO = 'Ingresá el WhatsApp o teléfono.'
export const TELEFONO_INVALIDO = 'Revisá el código de área y el número (sin 0 ni 15)'

const DIGITOS = 10

// Devuelve el mensaje de error, o undefined si el teléfono es válido.
export function validarTelefono(codigoArea: string, numero: string): string | undefined {
  if (!codigoArea.trim() && !numero.trim()) return TELEFONO_VACIO

  const area = codigoArea.replace(/[\s\-.()]/g, '').replace(/^0/, '')
  let local = numero.replace(/[\s\-.()]/g, '')
  if (area.length + local.length === DIGITOS + 2 && local.startsWith('15')) {
    local = local.slice(2)
  }

  const valido =
    /^[0-9]+$/.test(area + local) &&
    area.length >= 2 &&
    area.length <= 4 &&
    area.length + local.length === DIGITOS &&
    isPossiblePhoneNumber(`+549${area}${local}`)

  return valido ? undefined : TELEFONO_INVALIDO
}

// +5493428999567 → "342 899-9567" (la librería devuelve "0342 15-899-9567").
export function formatearTelefono(e164: string): string {
  const nacional = parsePhoneNumberFromString(e164)?.formatNational()
  return nacional?.replace(/^0(\d+) 15-/, '$1 ') ?? e164
}

export function enlaceWhatsApp(e164: string): string {
  return `https://wa.me/${e164.replace('+', '')}`
}

// Inverso de la carga en dos campos: +5493428999567 → 342 y 8999567 (regla 4.8).
export function separarTelefono(e164: string): { codigoArea: string; numeroTelefono: string } {
  const [codigoArea, resto = ''] = formatearTelefono(e164).split(' ')
  return { codigoArea, numeroTelefono: resto.replace(/\D/g, '') }
}
