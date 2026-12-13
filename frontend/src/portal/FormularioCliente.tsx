import { useEffect, useState, type FormEvent, type ReactNode } from 'react'
import {
  ErrorClienteModificado,
  ErrorConfirmarEstado,
  ErrorCorreoExistente,
  type Cambio,
  type Catalogos,
  type DatosCliente,
  type Opcion,
  type Transicion,
} from '../api/clientes'
import { ErrorValidacion } from '../api/errores'
import { ErrorSinSesion } from '../api/sesion'
import { CampoTelefono } from '../components/CampoTelefono'
import { esActivo, eventoDelCambio, FALTA_PAGO } from '../lib/estados'
import { validarTelefono } from '../lib/telefono'
import { EMAIL_VALIDO, fechaDeHoy, fechaMaximaNacimiento } from '../lib/validaciones'

// Los campos como los maneja el formulario: todo texto, vacío = sin dato.
export interface DatosFormulario {
  nombre: string
  email: string
  codigoArea: string
  numeroTelefono: string
  fenotipoId: string
  planId: string
  fechaInscripcion: string
  fechaNacimiento: string
  objetivoId: string
  observacion: string
}

export interface Pago {
  recibido: boolean
  fecha: string
}

// Acción de seguimiento pendiente. Vacío = sin programar.
export interface ProximaAccion {
  accionId: string
  fecha: string
}

// Lo que se maneja solo al editar: pago (HU-06), estado (HU-07) y próxima acción (HU-08).
interface Seguimiento {
  pago: Pago
  estadoId: number
  estados: Opcion[]
  transiciones: Transicion[]
  proxima: ProximaAccion
  acciones: Opcion[]
}

export interface OpcionesGuardado {
  pago: Pago
  estadoId: number
  proxima: ProximaAccion
  // Guardar aunque otra persona lo haya modificado mientras tanto.
  forzar: boolean
  // Aceptó un cambio de estado fuera del flujo.
  confirmarEstado: boolean
}

interface Props {
  inicial: DatosFormulario
  catalogos: Pick<Catalogos, 'planes' | 'fenotipos' | 'objetivos'>
  // Campo propio del alta (estado inicial), entre Plan y Fecha de inscripción.
  campoEstado?: ReactNode
  seguimiento?: Seguimiento
  onEnviar: (datos: DatosCliente, opciones: OpcionesGuardado) => Promise<void>
  onCancelar: () => void
  onVerExistente: (id: string) => void
  onRecargar?: () => void
  onSesionVencida: () => void
}

type Errores = Record<string, string | undefined>

// Formulario compartido por el alta (HU-04) y la edición (HU-05).
export function FormularioCliente({
  inicial,
  catalogos,
  campoEstado,
  seguimiento,
  onEnviar,
  onCancelar,
  onVerExistente,
  onRecargar,
  onSesionVencida,
}: Props) {
  const [datos, setDatos] = useState(inicial)
  const [pago, setPago] = useState<Pago>(seguimiento?.pago ?? { recibido: false, fecha: '' })
  const [estadoId, setEstadoId] = useState(seguimiento?.estadoId ?? 0)
  const [proxima, setProxima] = useState<ProximaAccion>(
    seguimiento?.proxima ?? { accionId: '', fecha: '' },
  )
  const [errores, setErrores] = useState<Errores>({})
  const [mensaje, setMensaje] = useState('')
  const [existente, setExistente] = useState<{ id: string; nombre: string }>()
  const [cambiosAjenos, setCambiosAjenos] = useState<Cambio[]>()
  const [confirmarSinPago, setConfirmarSinPago] = useState(false)
  const [excepcion, setExcepcion] = useState<{ mensaje: string; forzar: boolean }>()
  const [guardando, setGuardando] = useState(false)

  const estadoDe = (id: number) => seguimiento?.estados.find((e) => e.id === id)
  const cambiaEstado = !!seguimiento && estadoId !== seguimiento.estadoId
  const faltaPago = cambiaEstado && esActivo(estadoDe(estadoId)) && !pago.recibido
  const evento =
    seguimiento && eventoDelCambio(seguimiento.transiciones, seguimiento.estadoId, estadoId)

  // Al pasar de ver a editar el diálogo ya está abierto: el foco se mueve acá.
  useEffect(() => document.getElementById('nombre')?.focus(), [])

  function cambiar(dato: keyof typeof datos, valor: string) {
    const campo = dato === 'codigoArea' || dato === 'numeroTelefono' ? 'telefono' : dato
    setDatos((d) => ({ ...d, [dato]: valor }))
    setErrores((e) => ({ ...e, [campo]: undefined }))
    if (dato === 'email') setExistente(undefined)
  }

  function cambiarPago(nuevo: Pago) {
    setPago(nuevo)
    setErrores((e) => ({ ...e, fechaPago: undefined, estadoId: undefined }))
    setConfirmarSinPago(false)
    setExcepcion(undefined)
  }

  function cambiarEstado(id: number) {
    setEstadoId(id)
    setErrores((e) => ({ ...e, estadoId: undefined }))
    setExcepcion(undefined)
  }

  function cambiarProxima(nueva: ProximaAccion) {
    setProxima(nueva)
    setErrores((e) => ({ ...e, proximaAccionId: undefined, fechaProgramada: undefined }))
  }

  function limpiarAvisos() {
    setMensaje('')
    setExistente(undefined)
    setCambiosAjenos(undefined)
    setConfirmarSinPago(false)
    setExcepcion(undefined)
  }

  function mostrarErrores(nuevos: Errores) {
    setErrores(nuevos)
    setMensaje('Revisá los datos marcados.')
    const primero = Object.keys(nuevos)[0]
    document.getElementById(primero === 'telefono' ? 'codigoArea' : primero)?.focus()
  }

  async function guardar({
    forzar = false,
    sinPagoConfirmado = false,
    confirmarEstado = false,
  } = {}) {
    if (guardando) return
    limpiarAvisos()

    // El servidor vuelve a validar todo.
    const nuevos: Errores = {}
    if (!datos.nombre.trim()) nuevos.nombre = 'Ingresá el nombre y apellido.'
    if (!EMAIL_VALIDO.test(datos.email.trim())) nuevos.email = 'Ingresá un correo electrónico válido.'
    const errorTelefono = validarTelefono(datos.codigoArea, datos.numeroTelefono)
    if (errorTelefono) nuevos.telefono = errorTelefono
    if (datos.fechaNacimiento > fechaMaximaNacimiento()) {
      nuevos.fechaNacimiento = 'El programa es para personas adultas (18 años o más).'
    }
    if (!datos.fechaInscripcion && !campoEstado) {
      nuevos.fechaInscripcion = 'Ingresá la fecha de inscripción.'
    }
    if (pago.recibido && pago.fecha > fechaDeHoy()) {
      nuevos.fechaPago = 'La fecha de pago no puede ser futura.'
    }
    if (faltaPago) nuevos.estadoId = FALTA_PAGO
    if (proxima.accionId && !proxima.fecha) nuevos.fechaProgramada = 'Ingresá la fecha programada.'
    if (Object.keys(nuevos).length > 0) {
      mostrarErrores(nuevos)
      return
    }
    if (
      seguimiento?.pago.recibido &&
      !pago.recibido &&
      esActivo(estadoDe(seguimiento.estadoId)) &&
      !sinPagoConfirmado
    ) {
      setConfirmarSinPago(true)
      return
    }

    setGuardando(true)
    try {
      await onEnviar(
        {
          ...datos,
          nombre: datos.nombre.trim(),
          email: datos.email.trim(),
          fenotipoId: aNumero(datos.fenotipoId),
          planId: aNumero(datos.planId),
          fechaInscripcion: datos.fechaInscripcion || null,
          fechaNacimiento: datos.fechaNacimiento || null,
          objetivoId: aNumero(datos.objetivoId),
        },
        { pago, estadoId, proxima, forzar, confirmarEstado },
      )
    } catch (error) {
      if (error instanceof ErrorCorreoExistente) {
        setExistente(error.cliente)
      } else if (error instanceof ErrorClienteModificado) {
        setCambiosAjenos(error.cambios)
      } else if (error instanceof ErrorConfirmarEstado) {
        setExcepcion({ mensaje: error.message, forzar })
      } else if (error instanceof ErrorValidacion) {
        mostrarErrores(
          Object.fromEntries(Object.entries(error.errores).map(([campo, [texto]]) => [campo, texto])),
        )
      } else if (error instanceof ErrorSinSesion) {
        onSesionVencida()
      } else {
        setMensaje('No pudimos guardar. Revisá tu conexión y probá de nuevo: tus datos siguen acá.')
      }
    } finally {
      setGuardando(false)
    }
  }

  // Propiedades comunes de cada campo: id, valor y error asociado.
  const campo = (nombre: keyof typeof datos) => ({
    id: nombre,
    value: datos[nombre],
    onChange: (e: { target: { value: string } }) => cambiar(nombre, e.target.value),
    'aria-invalid': !!errores[nombre],
    'aria-describedby': errores[nombre] ? `${nombre}-error` : undefined,
  })

  return (
    <form
      onSubmit={(e: FormEvent) => {
        e.preventDefault()
        void guardar()
      }}
      noValidate
    >
      <div className="dialogo-cuerpo datos-grilla">
        <Campo id="nombre" etiqueta="Nombre y apellido *" error={errores.nombre} completo>
          <input {...campo('nombre')} type="text" maxLength={150} autoComplete="off" />
        </Campo>
        <Campo id="email" etiqueta="Correo electrónico *" error={errores.email}>
          <input {...campo('email')} type="email" maxLength={150} autoComplete="off" />
        </Campo>
        <CampoTelefono
          codigoArea={datos.codigoArea}
          numero={datos.numeroTelefono}
          error={errores.telefono}
          onCambiar={cambiar}
        />

        <Campo id="fenotipoId" etiqueta="Fenotipo EFCA" error={errores.fenotipoId}>
          <select {...campo('fenotipoId')}>
            <option value="">Sin evaluar</option>
            <Opciones lista={catalogos.fenotipos} />
          </select>
        </Campo>
        <Campo id="planId" etiqueta="Plan" error={errores.planId}>
          <select {...campo('planId')}>
            <option value="">Sin definir</option>
            <Opciones lista={catalogos.planes} />
          </select>
        </Campo>
        {campoEstado}
        {seguimiento && (
          <>
            <div className="campo">
              <span className="campo-titulo">Pago</span>
              <label className="casilla">
                <input
                  type="checkbox"
                  id="pagoRecibido"
                  checked={pago.recibido}
                  onChange={(e) =>
                    cambiarPago(
                      e.target.checked
                        ? { recibido: true, fecha: seguimiento.pago.fecha || fechaDeHoy() }
                        : { recibido: false, fecha: '' },
                    )
                  }
                />
                Pago recibido
              </label>
            </div>
            <Campo id="fechaPago" etiqueta="Fecha de pago" error={errores.fechaPago}>
              <input
                type="date"
                id="fechaPago"
                value={pago.fecha}
                max={fechaDeHoy()}
                disabled={!pago.recibido}
                aria-invalid={!!errores.fechaPago}
                aria-describedby={errores.fechaPago ? 'fechaPago-error' : undefined}
                onChange={(e) => cambiarPago({ recibido: true, fecha: e.target.value })}
              />
            </Campo>
            <Campo id="estadoId" etiqueta="Estado" error={errores.estadoId}>
              <select
                id="estadoId"
                value={estadoId}
                onChange={(e) => cambiarEstado(Number(e.target.value))}
                aria-invalid={!!errores.estadoId}
                aria-describedby={errores.estadoId ? 'estadoId-error' : 'estadoId-ayuda'}
              >
                <Opciones lista={seguimiento.estados} />
              </select>
              {cambiaEstado && !errores.estadoId && (
                <span id="estadoId-ayuda" className="campo-ayuda">
                  {faltaPago && FALTA_PAGO}
                  {!faltaPago && (evento ?? 'Es una excepción: al guardar te vamos a pedir confirmación.')}
                </span>
              )}
            </Campo>
          </>
        )}
        <Campo id="fechaInscripcion" etiqueta="Fecha de inscripción" error={errores.fechaInscripcion}>
          <input {...campo('fechaInscripcion')} type="date" />
        </Campo>
        <Campo id="fechaNacimiento" etiqueta="Fecha de nacimiento" error={errores.fechaNacimiento}>
          <input {...campo('fechaNacimiento')} type="date" max={fechaMaximaNacimiento()} />
        </Campo>
        <Campo id="objetivoId" etiqueta="Objetivo principal" error={errores.objetivoId}>
          <select {...campo('objetivoId')}>
            <option value="">Sin definir</option>
            <Opciones lista={catalogos.objetivos} />
          </select>
        </Campo>
        {seguimiento && (
          <>
            <Campo id="proximaAccionId" etiqueta="Próxima acción" error={errores.proximaAccionId}>
              <select
                id="proximaAccionId"
                value={proxima.accionId}
                aria-invalid={!!errores.proximaAccionId}
                aria-describedby={errores.proximaAccionId ? 'proximaAccionId-error' : undefined}
                onChange={(e) =>
                  cambiarProxima({
                    accionId: e.target.value,
                    fecha: e.target.value ? proxima.fecha : '',
                  })
                }
              >
                <option value="">Sin programar</option>
                <Opciones lista={seguimiento.acciones} />
              </select>
            </Campo>
            <Campo id="fechaProgramada" etiqueta="Fecha programada" error={errores.fechaProgramada}>
              <input
                type="date"
                id="fechaProgramada"
                value={proxima.fecha}
                disabled={!proxima.accionId}
                aria-invalid={!!errores.fechaProgramada}
                aria-describedby={errores.fechaProgramada ? 'fechaProgramada-error' : undefined}
                onChange={(e) => cambiarProxima({ ...proxima, fecha: e.target.value })}
              />
            </Campo>
          </>
        )}
        <Campo id="observacion" etiqueta="Notas / Observaciones" error={errores.observacion} completo>
          <textarea {...campo('observacion')} rows={3} maxLength={4000} />
        </Campo>
      </div>

      <div className="dialogo-pie">
        {existente && (
          <div className="dialogo-mensaje" role="alert">
            <p>
              Ese correo ya pertenece a <strong>{existente.nombre}</strong>.
            </p>
            <button
              type="button"
              className="boton-portal secundario"
              onClick={() => onVerExistente(existente.id)}
            >
              Ver cliente existente
            </button>
          </div>
        )}
        {confirmarSinPago && (
          <div className="dialogo-mensaje" role="alert">
            <p>
              Este cliente está <strong>Activo</strong>. Sin el pago va a quedar con “Pago pendiente”.
            </p>
            <div className="dialogo-acciones">
              <button
                type="button"
                className="boton-portal secundario"
                onClick={() => cambiarPago(seguimiento!.pago)}
              >
                Dejar el pago
              </button>
              <button
                type="button"
                className="boton-portal"
                onClick={() => void guardar({ sinPagoConfirmado: true })}
              >
                Guardar sin pago
              </button>
            </div>
          </div>
        )}
        {excepcion && (
          <div className="dialogo-mensaje" role="alert">
            <p>{excepcion.mensaje} ¿Confirmás el cambio?</p>
            <div className="dialogo-acciones">
              <button
                type="button"
                className="boton-portal secundario"
                onClick={() => cambiarEstado(seguimiento!.estadoId)}
              >
                No cambiar el estado
              </button>
              <button
                type="button"
                className="boton-portal"
                onClick={() =>
                  void guardar({
                    forzar: excepcion.forzar,
                    sinPagoConfirmado: true,
                    confirmarEstado: true,
                  })
                }
              >
                Sí, confirmar
              </button>
            </div>
          </div>
        )}
        {cambiosAjenos && (
          <div className="dialogo-mensaje" role="alert">
            <p>Este cliente cambió mientras lo tenías abierto:</p>
            <ul>
              {cambiosAjenos.map((c, i) => (
                <li key={i}>
                  {c.autor ?? 'Desde la web'}: {c.descripcion}
                </li>
              ))}
            </ul>
            <p>Si guardás igual, quedan los datos de este formulario.</p>
            <div className="dialogo-acciones">
              <button type="button" className="boton-portal secundario" onClick={onRecargar}>
                Descartar lo mío y ver lo actual
              </button>
              <button type="button" className="boton-portal" onClick={() => void guardar({ forzar: true, sinPagoConfirmado: true })}>
                Guardar igual
              </button>
            </div>
          </div>
        )}
        {mensaje && (
          <p className="dialogo-mensaje" role="alert">
            {mensaje}
          </p>
        )}
        <div className="dialogo-botones">
          <button
            type="button"
            className="boton-portal secundario"
            onClick={onCancelar}
            disabled={guardando}
          >
            Cancelar
          </button>
          <button type="submit" className="boton-portal" disabled={guardando}>
            {guardando ? 'Guardando…' : 'Guardar'}
          </button>
        </div>
      </div>
    </form>
  )
}

function aNumero(valor: string): number | null {
  return valor ? Number(valor) : null
}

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
