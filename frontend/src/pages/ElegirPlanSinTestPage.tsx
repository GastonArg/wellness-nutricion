import { useEffect, useRef, useState, type FormEvent } from 'react'
import { Link, useLocation, useSearchParams } from 'react-router-dom'
import {
  elegirPlanSinTest,
  ErrorYaPago,
  type Contacto,
  type DatosContacto,
  type PlanConfirmado,
} from '../api/eleccionPlan'
import { ErrorDemasiadosIntentos, ErrorValidacion } from '../api/errores'
import { ConfirmacionPlan, PagoRegistrado } from '../components/AvisosPlan'
import { Campo } from '../components/Campo'
import { CampoTelefono } from '../components/CampoTelefono'
import { Precio } from '../components/Precio'
import { TarjetasPlanes } from '../components/TarjetasPlanes'
import { validarTelefono } from '../lib/telefono'
import { usePlanes } from '../lib/usePlanes'
import { EMAIL_VALIDO } from '../lib/validaciones'
import './ElegirPlanPage.css'

const CAMPOS = ['nombre', 'email', 'telefono'] as const
type NombreCampo = (typeof CAMPOS)[number]
type Errores = Partial<Record<NombreCampo, string>>

// Elección de plan desde la landing, sin haber hecho el test (HU-19). El plan elegido va en
// la dirección (?plan=completo): con un plan se piden los datos; sin plan se ven las tarjetas.
export function ElegirPlanSinTestPage() {
  // El correo viene cargado si llegó desde un enlace vencido (HU-21).
  const correoInicial = (useLocation().state as { email?: string } | null)?.email ?? ''
  const [parametros, setParametros] = useSearchParams()
  const catalogo = usePlanes()
  const { planes } = catalogo
  const codigo = parametros.get('plan')
  const plan = planes?.find((p) => p.codigo === codigo)

  const [datos, setDatos] = useState<DatosContacto>({
    nombre: '',
    email: correoInicial,
    codigoArea: '',
    numeroTelefono: '',
  })
  const [errores, setErrores] = useState<Errores>({})
  const [mensaje, setMensaje] = useState<string | null>(null)
  const [enviando, setEnviando] = useState(false)
  const [confirmado, setConfirmado] = useState<PlanConfirmado | null>(null)
  const [yaPago, setYaPago] = useState<{ contacto: Contacto | null } | null>(null)
  const campos = useRef<Partial<Record<NombreCampo, HTMLInputElement | null>>>({})

  useEffect(() => {
    window.scrollTo({ top: 0, behavior: 'instant' })
  }, [codigo])

  if (yaPago) return <PagoRegistrado contacto={yaPago.contacto} />

  if (confirmado) {
    return (
      <ConfirmacionPlan
        confirmado={confirmado}
        onCambiar={() => {
          setConfirmado(null)
          setParametros({})
        }}
      >
        <div className="elegir-invitacion">
          <h2>¿Todavía no hiciste el test EFCA?</h2>
          <p>
            Es gratuito y toma entre 3 y 5 minutos. Con tu fenotipo, el programa se adapta a vos. Usá
            el mismo correo para que quede todo junto.
          </p>
          <Link to="/test" className="boton-principal">
            Hacer el test gratis
          </Link>
        </div>
      </ConfirmacionPlan>
    )
  }

  if (!plan) {
    return (
      <main className="elegir-plan">
        <header className="elegir-titulo">
          <h1>
            Elegí el plan <em>que mejor te acompaña</em>
          </h1>
          {(mensaje || (codigo && planes)) && (
            <p className="elegir-error" role="alert">
              {mensaje ?? 'Ese plan no está disponible. Elegí otro.'}
            </p>
          )}
        </header>
        <TarjetasPlanes
          catalogo={catalogo}
          accion={(p) => (
            <Link
              to={`?plan=${encodeURIComponent(p.codigo)}`}
              className="plan-boton"
              onClick={() => setMensaje(null)}
            >
              Elegir {p.nombre}
            </Link>
          )}
        />
      </main>
    )
  }

  function cambiarDato(dato: keyof DatosContacto, valor: string) {
    const campo = dato === 'codigoArea' || dato === 'numeroTelefono' ? 'telefono' : dato
    setDatos((d) => ({ ...d, [dato]: valor }))
    setErrores((e) => ({ ...e, [campo]: undefined }))
  }

  function mostrarErrores(nuevos: Errores) {
    setErrores(nuevos)
    const primero = CAMPOS.find((c) => nuevos[c])
    if (primero) campos.current[primero]?.focus()
    return !!primero
  }

  // Validación en el navegador (el servidor vuelve a validar todo).
  function hayErrores(): boolean {
    return mostrarErrores({
      nombre: datos.nombre.trim() ? undefined : 'Ingresá tu nombre y apellido.',
      email: EMAIL_VALIDO.test(datos.email.trim())
        ? undefined
        : 'Ingresá un correo electrónico válido.',
      telefono: validarTelefono(datos.codigoArea, datos.numeroTelefono) ?? undefined,
    })
  }

  async function enviar(evento: FormEvent, codigoPlan: string) {
    evento.preventDefault()
    setMensaje(null)
    if (enviando || hayErrores()) return

    setEnviando(true)
    try {
      setConfirmado(
        await elegirPlanSinTest(codigoPlan, {
          ...datos,
          nombre: datos.nombre.trim(),
          email: datos.email.trim(),
        }),
      )
    } catch (error) {
      if (error instanceof ErrorYaPago) {
        setYaPago({ contacto: error.contacto })
      } else if (error instanceof ErrorValidacion) {
        const { plan: errorPlan, ...otros } = error.errores
        if (errorPlan) {
          setMensaje(errorPlan[0])
          setParametros({})
          catalogo.recargar()
        } else if (
          !mostrarErrores(Object.fromEntries(CAMPOS.map((c) => [c, otros[c]?.[0]])))
        ) {
          setMensaje(Object.values(otros).flat().join(' ') || 'Revisá los datos.')
        }
      } else if (error instanceof ErrorDemasiadosIntentos) {
        setMensaje('Hubo demasiados intentos seguidos. Esperá unos minutos y volvé a intentar.')
      } else {
        setMensaje('No pudimos guardar tu elección. Revisá tu conexión e intentá de nuevo.')
      }
    } finally {
      setEnviando(false)
    }
  }

  return (
    <main className="elegir-datos">
      <header className="elegir-titulo">
        <h1>
          Plan <em>{plan.nombre}</em>
        </h1>
        <p>
          {plan.subtitulo && `${plan.subtitulo} · `}
          <Precio precio={plan.precio} moneda={plan.moneda} />
        </p>
        <Link to="/elegir-plan" className="elegir-otros">
          Ver los otros planes
        </Link>
      </header>

      <form onSubmit={(e) => enviar(e, plan.codigo)} noValidate>
        <h2>Tus datos de contacto</h2>
        <p>Los usamos para registrar tu plan y que el equipo pueda acompañarte.</p>

        <div className="elegir-campos">
          <Campo id="nombre" etiqueta="Nombre y apellido *" error={errores.nombre}>
            <input
              id="nombre"
              ref={(el) => {
                campos.current.nombre = el
              }}
              type="text"
              autoComplete="name"
              placeholder="Ej: María García"
              maxLength={150}
              value={datos.nombre}
              onChange={(e) => cambiarDato('nombre', e.target.value)}
              aria-invalid={!!errores.nombre}
              aria-describedby={errores.nombre ? 'nombre-error' : undefined}
            />
          </Campo>
          <Campo id="email" etiqueta="Correo electrónico *" error={errores.email}>
            <input
              id="email"
              ref={(el) => {
                campos.current.email = el
              }}
              type="email"
              autoComplete="email"
              placeholder="tu@email.com"
              maxLength={150}
              value={datos.email}
              onChange={(e) => cambiarDato('email', e.target.value)}
              aria-invalid={!!errores.email}
              aria-describedby={errores.email ? 'email-error' : undefined}
            />
          </Campo>
          <CampoTelefono
            codigoArea={datos.codigoArea}
            numero={datos.numeroTelefono}
            error={errores.telefono}
            refCodigoArea={(el) => {
              campos.current.telefono = el
            }}
            onCambiar={cambiarDato}
          />
        </div>

        {mensaje && (
          <p className="elegir-error" role="alert">
            {mensaje}
          </p>
        )}
        <button type="submit" className="boton-principal" disabled={enviando}>
          {enviando ? 'Guardando…' : 'Confirmar plan'}
        </button>
        <p className="elegir-nota">
          🔒 Tus datos son confidenciales y de uso exclusivo del programa. No se comparten con
          terceros.
        </p>
      </form>
    </main>
  )
}
