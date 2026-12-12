import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { obtenerPanel, type EstadoVisible, type PanelClientes } from '../api/clientes'
import { ErrorSinSesion } from '../api/sesion'
import { formatearFecha, normalizarBusqueda } from '../lib/formato'
import { enlaceWhatsApp, formatearTelefono } from '../lib/telefono'
import { MenuCliente } from './MenuCliente'
import './ClientesPage.css'

const COLOR_ESTADO: Record<EstadoVisible, string> = {
  'Pago pendiente': 'pendiente',
  'Pago realizado': 'realizado',
  'Programa en proceso': 'proceso',
  'Programa finalizado': 'finalizado',
}

// Panel de clientes: indicadores, búsqueda, filtro y grilla (HU-03).
export function ClientesPage() {
  const navegar = useNavigate()
  const [panel, setPanel] = useState<PanelClientes>()
  const [error, setError] = useState(false)
  const [intento, setIntento] = useState(0)
  const [busqueda, setBusqueda] = useState('')
  const [estadoId, setEstadoId] = useState('')

  useEffect(() => {
    let vigente = true
    obtenerPanel()
      .then((datos) => {
        if (vigente) setPanel(datos)
      })
      .catch((causa: unknown) => {
        if (!vigente) return
        if (causa instanceof ErrorSinSesion) {
          navegar('/ingreso', { replace: true, state: { vencio: true } })
        } else {
          setError(true)
        }
      })
    return () => {
      vigente = false
    }
  }, [navegar, intento])

  if (!panel) {
    return (
      <>
        <h1>Clientes</h1>
        {error ? (
          <div className="clientes-error" role="alert">
            <p>No pudimos cargar los clientes. Revisá tu conexión.</p>
            <button
              type="button"
              onClick={() => {
                setError(false)
                setIntento((n) => n + 1)
              }}
            >
              Reintentar
            </button>
          </div>
        ) : (
          <p className="clientes-cargando" role="status">
            Cargando…
          </p>
        )}
      </>
    )
  }

  const { indicadores, estados } = panel
  const buscado = normalizarBusqueda(busqueda)
  const visibles = panel.clientes.filter(
    (c) =>
      (!estadoId || c.estadoId === Number(estadoId)) &&
      normalizarBusqueda(c.nombre).includes(buscado),
  )

  return (
    <>
      <h1>Clientes</h1>

      <dl className="indicadores">
        <Indicador nombre="Total registrados" valor={indicadores.total} />
        <Indicador nombre="Programa activo" valor={indicadores.activos} />
        <Indicador nombre="Inscriptos (sin iniciar)" valor={indicadores.inscriptos} />
        <Indicador nombre="Pago pendiente" valor={indicadores.pagoPendiente} />
      </dl>

      <div className="clientes-filtros">
        <input
          type="search"
          aria-label="Buscar por nombre"
          placeholder="Buscar por nombre…"
          value={busqueda}
          onChange={(e) => setBusqueda(e.target.value)}
        />
        <select
          aria-label="Filtrar por estado"
          value={estadoId}
          onChange={(e) => setEstadoId(e.target.value)}
        >
          <option value="">Todos los estados</option>
          {estados.map((e) => (
            <option key={e.id} value={e.id}>
              {e.descripcion}
            </option>
          ))}
        </select>
      </div>

      <div className="clientes-marco">
        <table className="clientes-tabla">
          <thead>
            <tr>
              <th scope="col">Cliente</th>
              <th scope="col">Email</th>
              <th scope="col">Tel</th>
              <th scope="col">Plan</th>
              <th scope="col">Estado</th>
              <th scope="col">Última acción</th>
              <th scope="col">Próxima acción</th>
              <th scope="col">Fecha Programada</th>
              <th scope="col">
                <span className="visualmente-oculto">Acciones</span>
              </th>
            </tr>
          </thead>
          <tbody>
            {visibles.length === 0 && (
              <tr className="clientes-vacio">
                <td colSpan={9}>No hay clientes para mostrar</td>
              </tr>
            )}
            {visibles.map((c) => (
              <tr key={c.id}>
                <td className="celda-cliente">
                  <strong>{c.nombre}</strong>
                  <small>{c.fenotipo ?? 'Sin evaluar'}</small>
                </td>
                <td data-columna="Email" className="celda-email">
                  {c.email}
                </td>
                <td data-columna="Tel" className="celda-corta">
                  <a
                    href={enlaceWhatsApp(c.telefono)}
                    target="_blank"
                    rel="noopener noreferrer"
                    title="Abrir en WhatsApp"
                  >
                    {formatearTelefono(c.telefono)}
                  </a>
                </td>
                <td data-columna="Plan" className="celda-corta">
                  {c.plan ?? 'Sin definir'}
                </td>
                <td data-columna="Estado">
                  <span className={`estado estado-${COLOR_ESTADO[c.estadoVisible]}`}>
                    {c.estadoVisible}
                  </span>
                </td>
                <td data-columna="Última acción">
                  {c.ultimaAccion ? (
                    <span>
                      {c.ultimaAccion.descripcion}
                      {c.ultimaAccion.fecha && <small>{formatearFecha(c.ultimaAccion.fecha)}</small>}
                    </span>
                  ) : (
                    'Sin registrar'
                  )}
                </td>
                <td data-columna="Próxima acción">{c.proximaAccion?.descripcion ?? 'Sin programar'}</td>
                <td data-columna="Fecha Programada" className="celda-corta">
                  {c.proximaAccion?.fecha ? formatearFecha(c.proximaAccion.fecha) : '—'}
                </td>
                <td className="celda-menu">
                  <MenuCliente id={c.id} nombre={c.nombre} />
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </>
  )
}

function Indicador({ nombre, valor }: { nombre: string; valor: number }) {
  return (
    <div>
      <dt>{nombre}</dt>
      <dd>{valor}</dd>
    </div>
  )
}
