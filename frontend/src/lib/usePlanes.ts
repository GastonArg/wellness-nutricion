import { useCallback, useEffect, useState } from 'react'
import { obtenerPlanes, type Plan } from '../api/planes'

export interface Catalogo {
  // Nulo mientras carga.
  planes: Plan[] | null
  error: boolean
  recargar: () => void
}

// Se piden al abrir la página y no al compilar, para que un cambio de precio en el catálogo
// se vea enseguida.
export function usePlanes(): Catalogo {
  const [planes, setPlanes] = useState<Plan[] | null>(null)
  const [error, setError] = useState(false)
  const [intento, setIntento] = useState(0)

  useEffect(() => {
    let vigente = true
    obtenerPlanes()
      .then((p) => vigente && setPlanes(p))
      .catch(() => vigente && setError(true))
    return () => {
      vigente = false
    }
  }, [intento])

  const recargar = useCallback(() => {
    setPlanes(null)
    setError(false)
    setIntento((i) => i + 1)
  }, [])

  return { planes, error, recargar }
}
