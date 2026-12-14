import { useEffect, useRef, type ReactNode } from 'react'
import { Link } from 'react-router-dom'

// Pantallas finales de la elección de plan, con o sin test (HU-18 y HU-19).

export function PagoRegistrado({ plan }: { plan?: string | null }) {
  return (
    <main className="pagina-mensaje">
      <h1>Tu pago ya está registrado</h1>
      <p>
        {plan && (
          <>
            Tu plan es <strong>{plan}</strong>.{' '}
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

interface PlanConfirmadoProps {
  plan: string
  onCambiar: () => void
  children?: ReactNode
}

export function PlanConfirmado({ plan, onCambiar, children }: PlanConfirmadoProps) {
  const titulo = useRef<HTMLHeadingElement>(null)

  // Cambió toda la pantalla: se sube y se anuncia el título nuevo.
  useEffect(() => {
    window.scrollTo({ top: 0, behavior: 'instant' })
    titulo.current?.focus({ preventScroll: true })
  }, [])

  return (
    <main className="pagina-mensaje">
      <h1 ref={titulo} tabIndex={-1}>
        Elegiste el plan {plan}
      </h1>
      <p>
        Tu elección quedó registrada. En 24–48 hs hábiles de confirmado el pago recibís el programa.
      </p>
      {children}
      <button type="button" className="plan-boton" onClick={onCambiar}>
        Cambiar de plan
      </button>
    </main>
  )
}
