import { useEffect, useRef, useState } from 'react'
import { useLocation, useNavigate } from 'react-router-dom'
import { ErrorIngreso, ingresarConGoogle, obtenerGoogleClientId } from '../api/sesion'
import { cargarGoogle } from './google'
import './portal.css'

// Ingreso de las administradoras con su cuenta de Google (HU-02).
export function IngresoPage() {
  const navegar = useNavigate()
  const vencio = (useLocation().state as { vencio?: boolean } | null)?.vencio
  const contenedor = useRef<HTMLDivElement>(null)
  const [error, setError] = useState('')
  const [sinBoton, setSinBoton] = useState(false)
  const [intento, setIntento] = useState(0)

  useEffect(() => {
    let vigente = true

    async function ingresar(credencial: string) {
      setError('')
      try {
        await ingresarConGoogle(credencial)
        navegar('/portal', { replace: true })
      } catch (causa) {
        setError(
          causa instanceof ErrorIngreso
            ? causa.message
            : 'No pudimos conectarnos. Revisá tu conexión y probá de nuevo.',
        )
      }
    }

    Promise.all([cargarGoogle(), obtenerGoogleClientId()])
      .then(([google, clientId]) => {
        if (!vigente || !contenedor.current) return
        google.initialize({
          client_id: clientId,
          callback: ({ credential }) => void ingresar(credential),
        })
        google.renderButton(contenedor.current, {
          theme: 'outline',
          size: 'large',
          text: 'signin_with',
          locale: 'es',
          width: 240,
        })
      })
      .catch(() => {
        if (!vigente) return
        setError('No pudimos cargar el ingreso con Google. Revisá tu conexión.')
        setSinBoton(true)
      })

    return () => {
      vigente = false
    }
  }, [navegar, intento])

  return (
    <main className="portal ingreso">
      <div className="ingreso-tarjeta">
        <p className="ingreso-marca">Wellness Nutrición</p>
        <h1>Portal del equipo</h1>
        <p className="ingreso-texto">
          Acceso interno para el seguimiento de clientes de ReConectá con Vos
        </p>
        {vencio && !error && (
          <p className="ingreso-aviso" role="status">
            Tu sesión venció por inactividad. Volvé a ingresar.
          </p>
        )}
        {error && (
          <p className="ingreso-error" role="alert">
            {error}
          </p>
        )}
        <div ref={contenedor} className="ingreso-google" />
        {sinBoton && (
          <button
            type="button"
            className="ingreso-reintentar"
            onClick={() => {
              setError('')
              setSinBoton(false)
              setIntento((n) => n + 1)
            }}
          >
            Reintentar
          </button>
        )}
      </div>
    </main>
  )
}
