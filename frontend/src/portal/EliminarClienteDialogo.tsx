import { useState } from 'react'
import { eliminarCliente, ErrorClienteInexistente } from '../api/clientes'
import { ErrorSinSesion } from '../api/sesion'
import { DialogoPortal } from './DialogoPortal'

interface Props {
  id: string
  nombre: string
  onCancelar: () => void
  onEliminado: () => void
  onSesionVencida: () => void
}

// Confirmación para eliminar a un cliente (HU-11).
export function EliminarClienteDialogo({
  id,
  nombre,
  onCancelar,
  onEliminado,
  onSesionVencida,
}: Props) {
  const [eliminando, setEliminando] = useState(false)
  const [error, setError] = useState(false)

  async function eliminar() {
    setEliminando(true)
    setError(false)
    try {
      await eliminarCliente(id)
      onEliminado()
    } catch (causa) {
      if (causa instanceof ErrorSinSesion) onSesionVencida()
      // Ya lo eliminó otra persona: el resultado es el mismo.
      else if (causa instanceof ErrorClienteInexistente) onEliminado()
      else {
        setError(true)
        setEliminando(false)
      }
    }
  }

  return (
    <DialogoPortal titulo={`¿Eliminar a ${nombre}?`} onCerrar={onCancelar}>
      <div className="dialogo-cuerpo">
        <p>
          Deja de aparecer en la lista de clientes. Sus datos y su historial se conservan: si volvés
          a cargar su correo, lo podés restaurar.
        </p>
      </div>
      <div className="dialogo-pie">
        {error && (
          <p className="dialogo-mensaje" role="alert">
            No pudimos eliminar. Revisá tu conexión y probá de nuevo.
          </p>
        )}
        <div className="dialogo-botones">
          <button
            type="button"
            className="boton-portal secundario"
            onClick={onCancelar}
            disabled={eliminando}
          >
            Cancelar
          </button>
          <button
            type="button"
            className="boton-portal peligro"
            onClick={() => void eliminar()}
            disabled={eliminando}
          >
            {eliminando ? 'Eliminando…' : 'Eliminar'}
          </button>
        </div>
      </div>
    </DialogoPortal>
  )
}
