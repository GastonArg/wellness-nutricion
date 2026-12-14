import { useEffect, useRef, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import {
  elegirPlan,
  ErrorEnlaceInvalido,
  ErrorYaPago,
  obtenerEleccion,
  type EleccionPlan,
} from '../api/eleccionPlan'
import { ErrorValidacion } from '../api/errores'
import { Precio } from '../components/Precio'
import { TarjetasPlanes } from '../components/TarjetasPlanes'
import { usePlanes } from '../lib/usePlanes'
import './ElegirPlanPage.css'

type Estado =
  | { tipo: 'cargando' }
  | { tipo: 'invalido' }
  | { tipo: 'error' }
  | { tipo: 'eligiendo'; eleccion: EleccionPlan }
  | { tipo: 'confirmado'; eleccion: EleccionPlan }

// Elección de plan después del test, con el enlace personal (HU-18).
export function ElegirPlanPage() {
  const { token = '' } = useParams()
  const catalogo = usePlanes()

  const [estado, setEstado] = useState<Estado>({ tipo: 'cargando' })
  const [marcado, setMarcado] = useState<string | null>(null)
  const [guardando, setGuardando] = useState(false)
  const [mensaje, setMensaje] = useState<string | null>(null)
  const titulo = useRef<HTMLHeadingElement>(null)

  useEffect(() => {
    if (estado.tipo !== 'cargando') return
    let vigente = true
    obtenerEleccion(token)
      .then((eleccion) => {
        if (!vigente) return
        setMarcado(eleccion.planCodigo)
        setEstado({ tipo: 'eligiendo', eleccion })
      })
      .catch((error) => {
        if (vigente) setEstado({ tipo: error instanceof ErrorEnlaceInvalido ? 'invalido' : 'error' })
      })
    return () => {
      vigente = false
    }
  }, [estado.tipo, token])

  // Al confirmar cambia toda la pantalla: se sube y se anuncia el título nuevo.
  useEffect(() => {
    if (estado.tipo !== 'confirmado') return
    window.scrollTo({ top: 0, behavior: 'instant' })
    titulo.current?.focus({ preventScroll: true })
  }, [estado.tipo])

  if (estado.tipo === 'cargando') {
    return (
      <main className="pagina-mensaje" aria-busy="true">
        <p role="status">Cargando…</p>
      </main>
    )
  }

  if (estado.tipo === 'invalido') {
    return (
      <main className="pagina-mensaje">
        <h1>El enlace no es válido o venció</h1>
        <p>Podés volver a hacer el test: es gratuito y toma entre 3 y 5 minutos.</p>
        <Link to="/test" className="boton-principal">
          Hacer el test
        </Link>
      </main>
    )
  }

  if (estado.tipo === 'error') {
    return (
      <main className="pagina-mensaje">
        <h1>No pudimos cargar la página</h1>
        <p>Revisá tu conexión e intentá de nuevo.</p>
        <button
          type="button"
          className="boton-principal"
          onClick={() => setEstado({ tipo: 'cargando' })}
        >
          Reintentar
        </button>
      </main>
    )
  }

  const { eleccion } = estado

  if (eleccion.pagoRecibido) {
    return (
      <main className="pagina-mensaje">
        <h1>Tu pago ya está registrado</h1>
        <p>
          {eleccion.planNombre && (
            <>
              Tu plan es <strong>{eleccion.planNombre}</strong>.{' '}
            </>
          )}
          Para cambiarlo, comunicate con el equipo.
        </p>
        <Link to="/" className="boton-principal">
          Ir al inicio
        </Link>
      </main>
    )
  }

  if (estado.tipo === 'confirmado') {
    return (
      <main className="pagina-mensaje">
        <h1 ref={titulo} tabIndex={-1}>
          Elegiste el plan {eleccion.planNombre}
        </h1>
        <p>
          Tu elección quedó registrada. En 24–48 hs hábiles de confirmado el pago recibís el programa.
        </p>
        <button
          type="button"
          className="plan-boton"
          onClick={() => setEstado({ tipo: 'eligiendo', eleccion })}
        >
          Cambiar de plan
        </button>
      </main>
    )
  }

  // Si el plan que tenía se dio de baja, no está en el catálogo y hay que elegir otro.
  const elegido = catalogo.planes?.find((p) => p.codigo === marcado)

  async function confirmar(plan: string) {
    setGuardando(true)
    setMensaje(null)
    try {
      setEstado({ tipo: 'confirmado', eleccion: await elegirPlan(token, plan) })
    } catch (error) {
      if (error instanceof ErrorEnlaceInvalido) {
        setEstado({ tipo: 'invalido' })
      } else if (error instanceof ErrorYaPago) {
        // El equipo registró el pago con esta pantalla abierta: se vuelve a leer.
        setEstado({ tipo: 'cargando' })
      } else if (error instanceof ErrorValidacion) {
        setMensaje(error.errores.plan?.[0] ?? 'Elegí otro plan.')
        setMarcado(null)
        catalogo.recargar()
      } else {
        setMensaje('No pudimos guardar tu elección. Revisá tu conexión e intentá de nuevo.')
      }
    } finally {
      setGuardando(false)
    }
  }

  return (
    <main className="elegir-plan">
      <header className="elegir-titulo">
        <h1>
          Elegí el plan <em>que mejor te acompaña</em>
        </h1>
        <p>
          {eleccion.planNombre
            ? `Hoy tenés elegido el plan ${eleccion.planNombre}. Podés cambiarlo hasta confirmar el pago.`
            : 'Podés cambiarlo hasta confirmar el pago.'}
        </p>
      </header>

      <TarjetasPlanes
        catalogo={catalogo}
        elegido={elegido?.codigo}
        accion={(p) => (
          <button
            type="button"
            className="plan-boton"
            aria-pressed={p === elegido}
            disabled={guardando}
            onClick={() => {
              setMarcado(p.codigo)
              setMensaje(null)
            }}
          >
            {p === elegido ? `✓ ${p.nombre}` : `Elegir ${p.nombre}`}
          </button>
        )}
      />

      {(elegido || mensaje) && (
        <div className="elegir-barra">
          {mensaje && (
            <p className="elegir-error" role="alert">
              {mensaje}
            </p>
          )}
          {elegido && (
            <>
              <p>
                Plan <strong>{elegido.nombre}</strong> · <Precio plan={elegido} />
              </p>
              <button
                type="button"
                className="boton-principal"
                disabled={guardando}
                onClick={() => confirmar(elegido.codigo)}
              >
                {guardando ? 'Guardando…' : 'Confirmar plan'}
              </button>
            </>
          )}
        </div>
      )}
    </main>
  )
}
