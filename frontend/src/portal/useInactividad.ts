import { useEffect } from 'react'
import { ErrorSinSesion, obtenerSesion } from '../api/sesion'

const CLAVE = 'portal.ultimaActividad'
const MINUTO = 60_000

// Vence la sesión en pantalla al cumplirse el tiempo sin actividad (HU-02 CA-04), para que
// no queden datos de clientes a la vista. Mientras la persona usa el Portal, avisa al servidor
// como mucho una vez por minuto: así no vence si está escribiendo sin guardar todavía.
// La última actividad se comparte entre pestañas.
export function useInactividad(minutos: number | undefined, alVencer: () => void) {
  useEffect(() => {
    if (minutos === undefined) return

    let ultimoAviso = Date.now()
    localStorage.setItem(CLAVE, String(Date.now()))

    const yaVencio = () => Date.now() - Number(localStorage.getItem(CLAVE)) >= minutos * MINUTO

    const registrar = () => {
      // Al despertar la notebook, el primer clic no debe revivir una sesión vencida.
      if (yaVencio()) {
        alVencer()
        return
      }
      const ahora = Date.now()
      localStorage.setItem(CLAVE, String(ahora))
      if (ahora - ultimoAviso >= MINUTO) {
        ultimoAviso = ahora
        obtenerSesion().catch((error: unknown) => {
          if (error instanceof ErrorSinSesion) alVencer()
        })
      }
    }

    const revisar = () => {
      if (yaVencio()) alVencer()
    }

    const eventos = ['pointerdown', 'keydown', 'wheel', 'touchmove'] as const
    eventos.forEach((evento) => window.addEventListener(evento, registrar, { passive: true }))
    document.addEventListener('visibilitychange', revisar)
    const intervalo = window.setInterval(revisar, 15_000)

    return () => {
      eventos.forEach((evento) => window.removeEventListener(evento, registrar))
      document.removeEventListener('visibilitychange', revisar)
      window.clearInterval(intervalo)
    }
  }, [minutos, alVencer])
}
