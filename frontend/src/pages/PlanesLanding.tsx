import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { obtenerPlanes, type Plan } from '../api/planes'
import { formatearPrecio } from '../lib/formato'

// Tarjetas de "Planes y precios" (HU-13). Se piden al abrir la página y no al compilar, para
// que un cambio de precio en el catálogo se vea enseguida.
export function PlanesLanding() {
  const [planes, setPlanes] = useState<Plan[] | null>(null)
  const [error, setError] = useState(false)
  const [intento, setIntento] = useState(0)

  useEffect(() => {
    let vigente = true
    obtenerPlanes()
      .then((p) => vigente && setPlanes(p))
      .catch(() => vigente && setError(true))
    return () => {
      vigente = false
    }
  }, [intento])

  function reintentar() {
    setError(false)
    setIntento((i) => i + 1)
  }

  if (error) {
    return (
      <div className="planes-aviso" role="alert">
        <p>No pudimos cargar los planes. Revisá tu conexión e intentá de nuevo.</p>
        <button type="button" className="boton-principal" onClick={reintentar}>
          Reintentar
        </button>
      </div>
    )
  }

  if (!planes) {
    return (
      <div className="planes-aviso">
        <p className="planes-cargando" role="status">
          Cargando los planes…
        </p>
        <noscript>Para ver los planes y precios, activá JavaScript en tu navegador.</noscript>
      </div>
    )
  }

  if (planes.length === 0) {
    return (
      <div className="planes-aviso">
        <p>En este momento no hay planes disponibles.</p>
      </div>
    )
  }

  return (
    <ul className="planes">
      {planes.map((p) => (
        <li key={p.codigo} className={p.esDestacado ? 'plan destacado' : 'plan'}>
          {p.esDestacado && (
            <p className="plan-insignia">
              <span aria-hidden="true">⭐ </span>Más elegido
            </p>
          )}
          <h3>{p.nombre}</h3>
          {p.subtitulo && <p className="plan-subtitulo">{p.subtitulo}</p>}
          <p className="plan-precio">
            {p.precio === null ? (
              'Consultar'
            ) : (
              <>
                {formatearPrecio(p.precio)} {p.moneda && <small>{p.moneda}</small>}
              </>
            )}
          </p>
          {p.leyenda && <p className="plan-leyenda">{p.leyenda}</p>}
          <ul>
            {p.incluyePlan && <li>Todo lo del plan {p.incluyePlan}</li>}
            {p.prestaciones.map((prestacion) => (
              <li key={prestacion}>{prestacion}</li>
            ))}
          </ul>
          <Link to={`/elegir-plan?plan=${encodeURIComponent(p.codigo)}`} className="plan-boton">
            Elegir {p.nombre}
          </Link>
        </li>
      ))}
    </ul>
  )
}
