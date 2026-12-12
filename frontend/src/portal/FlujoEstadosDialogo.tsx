import type { Catalogos } from '../api/clientes'
import { DialogoPortal } from './DialogoPortal'

interface Props {
  catalogos: Catalogos
  onCerrar: () => void
}

// "Ver flujo de estados" (HU-07): los cambios esperados y el evento de cada uno.
export function FlujoEstadosDialogo({ catalogos, onCerrar }: Props) {
  const nombre = (id: number) => catalogos.estados.find((e) => e.id === id)?.descripcion

  return (
    <DialogoPortal titulo="Flujo de estados del programa" onCerrar={onCerrar}>
      <div className="dialogo-cuerpo">
        <ul className="flujo">
          {catalogos.transiciones.map((t) => (
            <li key={`${t.origenId}-${t.destinoId}`}>
              <strong>
                {nombre(t.origenId)} → {nombre(t.destinoId)}
              </strong>
              <span>
                {t.evento}
                {t.requiereConfirmacion && '. Pide confirmación.'}
              </span>
            </li>
          ))}
        </ul>
        <p className="flujo-nota">
          No se puede pasar a Activo sin marcar antes “Pago recibido”. Cualquier otro cambio, como
          reabrir un Finalizado, es una excepción: pide confirmación y queda registrado.
        </p>
      </div>
      <div className="dialogo-pie dialogo-botones">
        <button type="button" className="boton-portal secundario" onClick={onCerrar}>
          Cerrar
        </button>
      </div>
    </DialogoPortal>
  )
}
