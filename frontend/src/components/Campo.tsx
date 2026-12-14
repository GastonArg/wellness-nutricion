import type { ReactNode } from 'react'
import type { Opcion } from '../api/clientes'

export function Opciones({ lista }: { lista: Opcion[] }) {
  return lista.map((o) => (
    <option key={o.id} value={o.id}>
      {o.descripcion}
    </option>
  ))
}

interface CampoProps {
  id: string
  etiqueta: string
  error?: string
  completo?: boolean
  children: ReactNode
}

export function Campo({ id, etiqueta, error, completo, children }: CampoProps) {
  return (
    <div className={completo ? 'campo completo' : 'campo'}>
      <label htmlFor={id}>{etiqueta}</label>
      {children}
      {error && (
        <span id={`${id}-error`} className="campo-error">
          {error}
        </span>
      )}
    </div>
  )
}
