import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import {
  elegirPlan,
  ErrorEnlaceInvalido,
  ErrorYaPago,
  obtenerEleccion,
  type EleccionPlan,
  type PlanConfirmado,
} from '../api/eleccionPlan'
import { ErrorValidacion } from '../api/errores'
import type { Plan } from '../api/planes'
import { ConfirmacionPlan, PagoRegistrado } from '../components/AvisosPlan'
import { Precio } from '../components/Precio'
import { TarjetasPlanes } from '../components/TarjetasPlanes'
import { usePlanes } from '../lib/usePlanes'
import './ElegirPlanPage.css'

type Estado =
  | { tipo: 'cargando' }
  | { tipo: 'invalido' }
  | { tipo: 'error' }
  | { tipo: 'eligiendo'; eleccion: EleccionPlan }
  | { tipo: 'confirmado'; eleccion: EleccionPlan; confirmado: PlanConfirmado }

// Elección de plan después del test, con el enlace personal (HU-18).
export function ElegirPlanPage() {
  const { token = '' } = useParams()
  const catalogo = usePlanes()

  const [estado, setEstado] = useState<Estado>({ tipo: 'cargando' })
  const [marcado, setMarcado] = useState<string | null>(null)
  const [guardando, setGuardando] = useState(false)
  const [mensaje, setMensaje] = useState<string | null>(null)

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
    return <PagoRegistrado plan={eleccion.planNombre} contacto={eleccion.contacto} />
  }

  if (estado.tipo === 'confirmado') {
    return (
      <ConfirmacionPlan
        confirmado={estado.confirmado}
        onCambiar={() => setEstado({ tipo: 'eligiendo', eleccion })}
      />
    )
  }

  // Si el plan que tenía se dio de baja, no está en el catálogo y hay que elegir otro.
  const elegido = catalogo.planes?.find((p) => p.codigo === marcado)

  async function confirmar(plan: Plan) {
    setGuardando(true)
    setMensaje(null)
    try {
      const confirmado = await elegirPlan(token, plan.codigo)
      setEstado({
        tipo: 'confirmado',
        eleccion: { ...eleccion, planCodigo: plan.codigo, planNombre: confirmado.plan },
        confirmado,
      })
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
                Plan <strong>{elegido.nombre}</strong> · <Precio precio={elegido.precio} moneda={elegido.moneda} />
              </p>
              <button
                type="button"
                className="boton-principal"
                disabled={guardando}
                onClick={() => confirmar(elegido)}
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
