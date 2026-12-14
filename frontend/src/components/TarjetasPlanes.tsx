import type { ReactNode } from 'react'
import type { Plan } from '../api/planes'
import type { Catalogo } from '../lib/usePlanes'
import { Precio } from './Precio'
import './TarjetasPlanes.css'

interface Props {
  catalogo: Catalogo
  elegido?: string
  // El botón o enlace de cada tarjeta (con la clase "plan-boton").
  accion: (plan: Plan) => ReactNode
}

// Planes del catálogo, en la landing (HU-13) y en la elección de plan (HU-18).
export function TarjetasPlanes({ catalogo, elegido, accion }: Props) {
  const { planes, error, recargar } = catalogo

  if (error) {
    return (
      <div className="planes-aviso" role="alert">
        <p>No pudimos cargar los planes. Revisá tu conexión e intentá de nuevo.</p>
        <button type="button" className="boton-principal" onClick={recargar}>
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
        <li
          key={p.codigo}
          className={['plan', p.esDestacado && 'destacado', p.codigo === elegido && 'elegido']
            .filter(Boolean)
            .join(' ')}
        >
          {p.esDestacado && (
            <p className="plan-insignia">
              <span aria-hidden="true">⭐ </span>Más elegido
            </p>
          )}
          <h3 className="plan-nombre">{p.nombre}</h3>
          {p.subtitulo && <p className="plan-subtitulo">{p.subtitulo}</p>}
          <p className="plan-precio">
            <Precio precio={p.precio} moneda={p.moneda} />
          </p>
          {p.leyenda && <p className="plan-leyenda">{p.leyenda}</p>}
          <ul>
            {p.incluyePlan && <li>Todo lo del plan {p.incluyePlan}</li>}
            {p.prestaciones.map((prestacion) => (
              <li key={prestacion}>{prestacion}</li>
            ))}
          </ul>
          {accion(p)}
        </li>
      ))}
    </ul>
  )
}
