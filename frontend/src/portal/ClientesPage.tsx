import { useCallback, useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { obtenerPanel, type EstadoVisible, type PanelClientes } from '../api/clientes'
import { ErrorSinSesion } from '../api/sesion'
import { formatearFecha, normalizarBusqueda } from '../lib/formato'
import { enlaceWhatsApp, formatearTelefono } from '../lib/telefono'
import { AltaClienteDialogo } from './AltaClienteDialogo'
import { FichaClienteDialogo, type ModoFicha } from './FichaClienteDialogo'
import { FlujoEstadosDialogo } from './FlujoEstadosDialogo'
import { MenuCliente } from './MenuCliente'
import { EtiquetaNuevo } from './NuevoDesdeWeb'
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
  const [dandoAlta, setDandoAlta] = useState(false)
  const [ficha, setFicha] = useState<{ id: string; modo: ModoFicha }>()
  const [viendoFlujo, setViendoFlujo] = useState(false)
  const [aviso, setAviso] = useState('')

  const alVencer = useCallback(
    () => navegar('/ingreso', { replace: true, state: { vencio: true } }),
    [navegar],
  )

  function abrirFicha(id: string, modo: ModoFicha) {
    setAviso('')
    setFicha({ id, modo })
  }

  function recargar() {
    setError(false)
    setIntento((n) => n + 1)
  }

  // Se recarga la grilla porque pudo ser un cliente recién restaurado.
  function verExistente(id: string) {
    abrirFicha(id, 'ver')
    recargar()
  }

  useEffect(() => {
    let vigente = true
    obtenerPanel()
      .then((datos) => {
        if (vigente) setPanel(datos)
      })
      .catch((causa: unknown) => {
        if (!vigente) return
        if (causa instanceof ErrorSinSesion) {
          alVencer()
        } else {
          setError(true)
        }
      })
    return () => {
      vigente = false
    }
  }, [alVencer, intento])

  const avisoError = error && (
    <div className="clientes-error" role="alert">
      <p>No pudimos cargar los clientes. Revisá tu conexión.</p>
      <button type="button" className="boton-portal" onClick={recargar}>
        Reintentar
      </button>
    </div>
  )

  if (!panel) {
    return (
      <>
        <h1>Clientes</h1>
        {avisoError || (
          <p className="clientes-cargando" role="status">
            Cargando…
          </p>
        )}
      </>
    )
  }

  const { indicadores, catalogos } = panel
  const buscado = normalizarBusqueda(busqueda)
  const visibles = panel.clientes.filter(
    (c) =>
      (!estadoId || c.estadoId === Number(estadoId)) &&
      normalizarBusqueda(c.nombre).includes(buscado),
  )

  return (
    <>
      <div className="clientes-titulo">
        <h1>Clientes</h1>
        <div className="clientes-acciones">
          <button
            type="button"
            className="boton-portal secundario"
            onClick={() => setViendoFlujo(true)}
          >
            Ver flujo de estados
          </button>
          <button
            type="button"
            className="boton-portal"
            onClick={() => {
              setAviso('')
              setDandoAlta(true)
            }}
          >
            + Agregar persona
          </button>
        </div>
      </div>
      <p className="clientes-aviso" role="status">
        {aviso}
      </p>
      {avisoError}

      {viendoFlujo && (
        <FlujoEstadosDialogo catalogos={catalogos} onCerrar={() => setViendoFlujo(false)} />
      )}

      {dandoAlta && (
        <AltaClienteDialogo
          catalogos={catalogos}
          onCerrar={() => setDandoAlta(false)}
          onSesionVencida={alVencer}
          onGuardado={(nombre) => {
            // Sin filtros, para que la persona recién agregada se vea en la grilla.
            setBusqueda('')
            setEstadoId('')
            setDandoAlta(false)
            setAviso(`Agregaste a ${nombre}.`)
            recargar()
          }}
          onVerExistente={(id) => {
            setDandoAlta(false)
            verExistente(id)
          }}
        />
      )}

      {ficha && (
        <FichaClienteDialogo
          key={ficha.id}
          id={ficha.id}
          modoInicial={ficha.modo}
          catalogos={catalogos}
          onCerrar={() => setFicha(undefined)}
          onSesionVencida={alVencer}
          onVerExistente={verExistente}
          onRevisado={recargar}
          onGuardado={(nombre) => {
            setFicha(undefined)
            setAviso(`Guardaste los datos de ${nombre}.`)
            recargar()
          }}
          onEliminado={(nombre) => {
            setFicha(undefined)
            setAviso(`Eliminaste a ${nombre}.`)
            recargar()
          }}
        />
      )}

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
          {catalogos.estados.map((e) => (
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
                  {c.nuevoDesdeWeb && <EtiquetaNuevo />}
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
                  <MenuCliente id={c.id} nombre={c.nombre} onAbrir={(modo) => abrirFicha(c.id, modo)} />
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
