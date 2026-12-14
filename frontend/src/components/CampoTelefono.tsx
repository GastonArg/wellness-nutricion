import type { Ref } from 'react'
import './CampoTelefono.css'

interface Props {
  codigoArea: string
  numero: string
  error?: string
  refCodigoArea?: Ref<HTMLInputElement>
  onCambiar: (campo: 'codigoArea' | 'numeroTelefono', valor: string) => void
}

// Teléfono en dos campos con el +54 fijo (regla 4.8). Se usa en todas las altas.
export function CampoTelefono({ codigoArea, numero, error, refCodigoArea, onCambiar }: Props) {
  const comunes = {
    size: 1,
    type: 'tel',
    inputMode: 'numeric',
    maxLength: 20,
    'aria-invalid': !!error,
    'aria-describedby': error ? 'telefono-error' : undefined,
  } as const

  return (
    <fieldset className="campo campo-telefono">
      <legend>WhatsApp / Teléfono *</legend>
      <div className="telefono-partes">
        <span className="telefono-prefijo">+54</span>
        <div>
          <label htmlFor="codigoArea">Código de área (sin 0)</label>
          <input
            {...comunes}
            id="codigoArea"
            ref={refCodigoArea}
            autoComplete="tel-area-code"
            placeholder="342"
            value={codigoArea}
            onChange={(e) => onCambiar('codigoArea', e.target.value)}
          />
        </div>
        <div>
          <label htmlFor="numeroTelefono">Número (sin 15)</label>
          <input
            {...comunes}
            id="numeroTelefono"
            autoComplete="tel-local"
            placeholder="8999567"
            value={numero}
            onChange={(e) => onCambiar('numeroTelefono', e.target.value)}
          />
        </div>
      </div>
      {error && (
        <span id="telefono-error" className="campo-error">
          {error}
        </span>
      )}
    </fieldset>
  )
}
