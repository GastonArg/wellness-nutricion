import type { Accion, AccionProgramada, Opcion } from '../api/clientes'
import { describirAccion, formatearFecha } from '../lib/formato'
import { fechaDeHoy } from '../lib/validaciones'
import { alternarMarcada, type DatosAcciones } from './acciones'
import { Campo, Opciones } from '../components/Campo'

interface Props {
  ultima: Accion | null
  // La que está pendiente hoy, antes de guardar.
  programada: AccionProgramada | null
  catalogo: Opcion[]
  datos: DatosAcciones
  errores: Record<string, string | undefined>
  onCambiar: (datos: DatosAcciones) => void
}

// Seguimiento de acciones en la edición: marcar la programada como realizada (HU-09),
// programar la próxima (HU-08) y registrar una hecha sin programar (HU-09).
export function SeguimientoAcciones({
  ultima,
  programada,
  catalogo,
  datos,
  errores,
  onCambiar,
}: Props) {
  // Una acción y su fecha: sin acción elegida, la fecha queda vacía y bloqueada.
  const par = (
    accion: 'proximaAccionId' | 'ultimaAccionId',
    fecha: 'fechaProgramada' | 'fechaUltimaAccion',
    textos: { accion: string; vacio: string; fecha: string },
    lista: Opcion[],
    opciones: { inicial: string; maxima?: string },
  ) => (
    <>
      <Campo id={accion} etiqueta={textos.accion} error={errores[accion]}>
        <select
          id={accion}
          value={datos[accion]}
          aria-invalid={!!errores[accion]}
          aria-describedby={errores[accion] ? `${accion}-error` : undefined}
          onChange={(e) =>
            onCambiar({
              ...datos,
              [accion]: e.target.value,
              [fecha]: e.target.value ? datos[fecha] || opciones.inicial : '',
            })
          }
        >
          <option value="">{textos.vacio}</option>
          <Opciones lista={lista} />
        </select>
      </Campo>
      <Campo id={fecha} etiqueta={textos.fecha} error={errores[fecha]}>
        <input
          type="date"
          id={fecha}
          value={datos[fecha]}
          max={opciones.maxima}
          disabled={!datos[accion]}
          aria-invalid={!!errores[fecha]}
          aria-describedby={errores[fecha] ? `${fecha}-error` : undefined}
          onChange={(e) => onCambiar({ ...datos, [fecha]: e.target.value })}
        />
      </Campo>
    </>
  )

  // Si la programada fue dada de baja del catálogo, igual se puede conservar.
  const programables =
    programada && !datos.marcada && !catalogo.some((a) => a.id === programada.id)
      ? [...catalogo, programada]
      : catalogo

  return (
    <>
      <div className="completo seguimiento-titulo">
        <h3>Seguimiento de acciones</h3>
        <p className="campo-ayuda">
          Última acción: {ultima ? describirAccion(ultima) : 'sin registrar'}
        </p>
      </div>

      {programada && (
        <div className={`completo realizada${datos.marcada ? ' marcada' : ''}`}>
          <p role="status">
            {datos.marcada ? 'Al guardar queda como realizada: ' : '¿Ya se hizo? '}
            <strong>{programada.descripcion}</strong>
            {programada.fecha && `, programada para el ${formatearFecha(programada.fecha)}`}
          </p>
          {datos.marcada && (
            <Campo
              id="fechaRealizada"
              etiqueta="Fecha en que se realizó"
              error={errores.fechaRealizada}
            >
              <input
                type="date"
                id="fechaRealizada"
                value={datos.fechaRealizada}
                max={fechaDeHoy()}
                aria-invalid={!!errores.fechaRealizada}
                aria-describedby={errores.fechaRealizada ? 'fechaRealizada-error' : undefined}
                onChange={(e) => onCambiar({ ...datos, fechaRealizada: e.target.value })}
              />
            </Campo>
          )}
          <button
            type="button"
            id="marcarRealizadaId"
            className={datos.marcada ? 'boton-portal secundario' : 'boton-portal'}
            aria-describedby={errores.marcarRealizadaId ? 'marcarRealizadaId-error' : undefined}
            onClick={() => onCambiar(alternarMarcada(datos, programada))}
          >
            {datos.marcada ? 'Deshacer' : '✓ Marcar como realizada'}
          </button>
          {errores.marcarRealizadaId && (
            <span id="marcarRealizadaId-error" className="campo-error">
              {errores.marcarRealizadaId}
            </span>
          )}
        </div>
      )}

      {par(
        'proximaAccionId',
        'fechaProgramada',
        { accion: 'Próxima acción', vacio: 'Sin programar', fecha: 'Fecha programada' },
        programables,
        { inicial: '' },
      )}
      {par(
        'ultimaAccionId',
        'fechaUltimaAccion',
        {
          accion: 'Registrar acción hecha sin programar',
          vacio: 'Ninguna',
          fecha: 'Fecha en que se hizo',
        },
        catalogo,
        { inicial: fechaDeHoy(), maxima: fechaDeHoy() },
      )}
    </>
  )
}
