import { useState } from 'react'
import { ErrorClienteInexistente, revisarCliente } from '../api/clientes'
import { ErrorSinSesion } from '../api/sesion'
import './NuevoDesdeWeb.css'

// Persona que llegó sola por la web y el equipo todavía no revisó (HU-22).
export function EtiquetaNuevo() {
  return <span className="etiqueta-nuevo">Nuevo desde la web</span>
}

interface Props {
  id: string
  onRevisado: () => void
  onSesionVencida: () => void
}

// En la ficha: la etiqueta y el botón para quitarla sin editar nada.
export function AvisoNuevo({ id, onRevisado, onSesionVencida }: Props) {
  const [enviando, setEnviando] = useState(false)
  const [error, setError] = useState('')

  async function revisar() {
    setEnviando(true)
    setError('')
    try {
      await revisarCliente(id)
      onRevisado()
    } catch (causa) {
      if (causa instanceof ErrorSinSesion) return onSesionVencida()
      setError(
        causa instanceof ErrorClienteInexistente
          ? 'Este cliente ya no existe.'
          : 'No pudimos guardarlo. Revisá tu conexión y probá de nuevo.',
      )
      setEnviando(false)
    }
  }

  return (
    <div className="aviso-nuevo">
      <EtiquetaNuevo />
      <button type="button" className="boton-portal secundario" disabled={enviando} onClick={revisar}>
        {enviando ? 'Guardando…' : 'Marcar como revisado'}
      </button>
      {error && <p role="alert">{error}</p>}
    </div>
  )
}
