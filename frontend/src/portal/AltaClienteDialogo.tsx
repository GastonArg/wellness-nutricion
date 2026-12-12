import { useEffect, useRef, useState, type FormEvent, type ReactNode } from 'react'
import { crearCliente, ErrorCorreoExistente, type Catalogos, type Opcion } from '../api/clientes'
import { ErrorValidacion } from '../api/errores'
import { ErrorSinSesion } from '../api/sesion'
import { CampoTelefono } from '../components/CampoTelefono'
import { validarTelefono } from '../lib/telefono'
import { EMAIL_VALIDO, fechaDeHoy, fechaMaximaNacimiento } from '../lib/validaciones'
import './AltaClienteDialogo.css'

interface Props {
  catalogos: Catalogos
  onCerrar: () => void
  onGuardado: (nombre: string) => void
  onVerExistente: (nombre: string) => void
  onSesionVencida: () => void
}

type Errores = Record<string, string | undefined>

// Formulario "+ Agregar persona" (HU-04).
export function AltaClienteDialogo({
  catalogos,
  onCerrar,
  onGuardado,
  onVerExistente,
  onSesionVencida,
}: Props) {
  const dialogo = useRef<HTMLDialogElement>(null)
  const [datos, setDatos] = useState({
    nombre: '',
    email: '',
    codigoArea: '',
    numeroTelefono: '',
    fenotipoId: '',
    planId: '',
    estadoId: String(catalogos.estados[0]?.id ?? ''),
    fechaInscripcion: fechaDeHoy(),
    fechaNacimiento: '',
    objetivoId: '',
    observacion: '',
  })
  const [errores, setErrores] = useState<Errores>({})
  const [mensaje, setMensaje] = useState('')
  const [existente, setExistente] = useState<string>()
  const [guardando, setGuardando] = useState(false)

  // <dialog> modal: el navegador retiene el foco adentro y cierra con Escape.
  useEffect(() => {
    const elemento = dialogo.current
    elemento?.showModal()
    return () => elemento?.close()
  }, [])

  function cambiar(dato: keyof typeof datos, valor: string) {
    const campo = dato === 'codigoArea' || dato === 'numeroTelefono' ? 'telefono' : dato
    setDatos((d) => ({ ...d, [dato]: valor }))
    setErrores((e) => ({ ...e, [campo]: undefined }))
    if (dato === 'email') setExistente(undefined)
  }

  function mostrarErrores(nuevos: Errores) {
    setErrores(nuevos)
    setMensaje('Revisá los datos marcados.')
    const primero = Object.keys(nuevos)[0]
    document.getElementById(primero === 'telefono' ? 'codigoArea' : primero)?.focus()
  }

  async function guardar(evento: FormEvent) {
    evento.preventDefault()
    if (guardando) return

    // El servidor vuelve a validar todo.
    const nuevos: Errores = {}
    if (!datos.nombre.trim()) nuevos.nombre = 'Ingresá el nombre y apellido.'
    if (!EMAIL_VALIDO.test(datos.email.trim())) nuevos.email = 'Ingresá un correo electrónico válido.'
    const errorTelefono = validarTelefono(datos.codigoArea, datos.numeroTelefono)
    if (errorTelefono) nuevos.telefono = errorTelefono
    if (datos.fechaNacimiento > fechaMaximaNacimiento()) {
      nuevos.fechaNacimiento = 'El programa es para personas adultas (18 años o más).'
    }
    if (Object.keys(nuevos).length > 0) {
      mostrarErrores(nuevos)
      return
    }

    setMensaje('')
    setExistente(undefined)
    setGuardando(true)
    const nombre = datos.nombre.trim()
    try {
      await crearCliente({
        ...datos,
        nombre,
        email: datos.email.trim(),
        fenotipoId: aNumero(datos.fenotipoId),
        planId: aNumero(datos.planId),
        estadoId: Number(datos.estadoId),
        fechaInscripcion: datos.fechaInscripcion || null,
        fechaNacimiento: datos.fechaNacimiento || null,
        objetivoId: aNumero(datos.objetivoId),
      })
      onGuardado(nombre)
    } catch (error) {
      if (error instanceof ErrorCorreoExistente) {
        setExistente(error.cliente.nombre)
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
    <dialog
      ref={dialogo}
      className="alta"
      aria-labelledby="alta-titulo"
      onCancel={(e) => {
        e.preventDefault()
        if (!guardando) onCerrar()
      }}
    >
      <form onSubmit={(e) => void guardar(e)} noValidate>
        <h2 id="alta-titulo">Agregar persona</h2>

        <div className="alta-cuerpo datos-grilla">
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
          <Campo id="estadoId" etiqueta="Estado inicial" error={errores.estadoId}>
            <select {...campo('estadoId')}>
              <Opciones lista={catalogos.estados} />
            </select>
          </Campo>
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
          <Campo id="observacion" etiqueta="Notas / Observaciones" error={errores.observacion} completo>
            <textarea {...campo('observacion')} rows={3} maxLength={4000} />
          </Campo>
        </div>

        <div className="alta-pie">
          {existente && (
            <div className="alta-mensaje" role="alert">
              <p>
                Ese correo ya pertenece a <strong>{existente}</strong>.
              </p>
              <button
                type="button"
                className="boton-portal secundario"
                onClick={() => onVerExistente(existente)}
              >
                Ver cliente existente
              </button>
            </div>
          )}
          {mensaje && (
            <p className="alta-mensaje" role="alert">
              {mensaje}
            </p>
          )}
          <div className="alta-botones">
            <button
              type="button"
              className="boton-portal secundario"
              onClick={onCerrar}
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
    </dialog>
  )
}

function aNumero(valor: string): number | null {
  return valor ? Number(valor) : null
}

function Opciones({ lista }: { lista: Opcion[] }) {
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

function Campo({ id, etiqueta, error, completo, children }: CampoProps) {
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
