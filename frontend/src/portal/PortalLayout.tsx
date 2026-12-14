import { useCallback, useEffect, useState } from 'react'
import { Outlet, useNavigate } from 'react-router-dom'
import { cerrarSesion, ErrorSinSesion, obtenerSesion, type Sesion } from '../api/sesion'
import { useInactividad } from './useInactividad'
import './portal.css'

// Marco del Portal: exige sesión y muestra quién está conectada (HU-02 CA-01 y CA-02).
export function PortalLayout() {
  const navegar = useNavigate()
  const [sesion, setSesion] = useState<Sesion>()
  const [error, setError] = useState('')

  useEffect(() => {
    let vigente = true
    obtenerSesion()
      .then((datos) => {
        if (vigente) setSesion(datos)
      })
      .catch((causa: unknown) => {
        if (!vigente) return
        if (causa instanceof ErrorSinSesion) {
          navegar('/ingreso', { replace: true })
        } else {
          setError('No pudimos cargar el Portal. Revisá tu conexión y recargá la página.')
        }
      })
    return () => {
      vigente = false
    }
  }, [navegar])

  const alVencer = useCallback(() => {
    // Aunque falle el aviso, la sesión vence sola en el servidor.
    cerrarSesion().catch(() => undefined)
    navegar('/ingreso', { replace: true, state: { vencio: true } })
  }, [navegar])

  useInactividad(sesion?.minutosInactividad, alVencer)

  async function salir() {
    try {
      await cerrarSesion()
      navegar('/ingreso', { replace: true })
    } catch {
      setError('No pudimos cerrar la sesión. Revisá tu conexión y probá de nuevo.')
    }
  }

  if (!sesion) {
    return (
      <main className="portal portal-cargando">
        <p role={error ? 'alert' : 'status'}>{error || 'Cargando…'}</p>
      </main>
    )
  }

  return (
    <div className="portal">
      <header className="portal-barra">
        <p className="portal-marca">
          ReConectá <span>· Portal del equipo</span>
        </p>
        <div className="portal-quien">
          <div>
            <p className="portal-nombre">{sesion.nombre}</p>
            <p className="portal-rol">
              {[sesion.nombreCompleto, sesion.matricula].filter(Boolean).join(' · ')}
            </p>
          </div>
          <button type="button" onClick={() => void salir()}>
            Cerrar sesión
          </button>
        </div>
      </header>
      {error && (
        <p className="portal-error" role="alert">
          {error}
        </p>
      )}
      <main className="portal-contenido">
        <Outlet />
      </main>
    </div>
  )
}
