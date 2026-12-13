import { useEffect, useState } from 'react'
import { obtenerHistorial, type AccionHistorial, type Historial } from '../api/clientes'
import { ErrorSinSesion } from '../api/sesion'
import { formatearFecha, formatearFechaHora } from '../lib/formato'

const ACTIVIDAD_RECIENTE = 20

interface Props {
  id: string
  onSesionVencida: () => void
}

// Solapa Historial (HU-10): acciones de seguimiento y auditoría, en solo lectura.
export function HistorialCliente({ id, onSesionVencida }: Props) {
  const [historial, setHistorial] = useState<Historial>()
  const [error, setError] = useState(false)
  const [intento, setIntento] = useState(0)
  const [verTodas, setVerTodas] = useState(false)

  useEffect(() => {
    let vigente = true
    obtenerHistorial(id)
      .then((datos) => {
        if (vigente) setHistorial(datos)
      })
      .catch((causa: unknown) => {
        if (!vigente) return
        if (causa instanceof ErrorSinSesion) onSesionVencida()
        else setError(true)
      })
    return () => {
      vigente = false
    }
  }, [id, intento, onSesionVencida])

  if (error) {
    return (
      <div role="alert">
        <p>No pudimos cargar el historial. Revisá tu conexión.</p>
        <button
          type="button"
          className="boton-portal secundario historial-mas"
          onClick={() => {
            setError(false)
            setIntento((n) => n + 1)
          }}
        >
          Reintentar
        </button>
      </div>
    )
  }
  if (!historial) return <p role="status">Cargando…</p>

  const { acciones, actividad } = historial
  const visibles = verTodas ? actividad : actividad.slice(0, ACTIVIDAD_RECIENTE)

  return (
    <div className="historial">
      <section aria-labelledby="historial-acciones">
        <h3 id="historial-acciones">Acciones</h3>
        {acciones.length > 0 && (
          <ul className="historial-acciones">
            {acciones.map((a) => (
              <FilaAccion key={a.id} accion={a} />
            ))}
          </ul>
        )}
        {!acciones.some((a) => a.fechaRealizada) && (
          <p className="historial-vacio">Todavía no hay acciones realizadas.</p>
        )}
      </section>

      <section aria-labelledby="historial-actividad">
        <h3 id="historial-actividad">Actividad reciente</h3>
        {actividad.length === 0 && <p className="historial-vacio">Todavía no hay actividad.</p>}
        <ul className="historial-actividad">
          {visibles.map((a) => (
            <li key={a.id}>
              <p>
                <strong>{a.autor ?? 'Desde la web'}</strong>: {a.descripcion}
              </p>
              <time dateTime={a.fecha}>{formatearFechaHora(a.fecha)}</time>
            </li>
          ))}
        </ul>
        {visibles.length < actividad.length && (
          <button
            type="button"
            className="boton-portal secundario historial-mas"
            onClick={() => setVerTodas(true)}
          >
            Ver todas ({actividad.length})
          </button>
        )}
      </section>
    </div>
  )
}

function FilaAccion({ accion: a }: { accion: AccionHistorial }) {
  const detalle = [
    a.fechaRealizada &&
      (a.fechaProgramada
        ? `Programada para el ${formatearFecha(a.fechaProgramada)}`
        : 'Sin programar'),
    a.autor && `${a.fechaRealizada ? 'Registrada' : 'Programada'} por ${a.autor}`,
  ].filter(Boolean)
  const fecha = a.fechaRealizada ?? a.fechaProgramada

  return (
    <li className={a.fechaRealizada ? undefined : 'pendiente'}>
      <p>
        <strong>{a.descripcion}</strong>
        <span className="historial-detalle">{detalle.join(' · ')}</span>
      </p>
      <p className="historial-fecha">
        {a.fechaRealizada ? 'Realizada el ' : 'Pendiente para el '}
        {fecha && formatearFecha(fecha)}
      </p>
    </li>
  )
}
