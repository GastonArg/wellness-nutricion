import { Link } from 'react-router-dom'
import { TarjetasPlanes } from '../components/TarjetasPlanes'
import { usePlanes } from '../lib/usePlanes'

// Componente aparte para que la carga de los planes no vuelva a dibujar toda la landing.
export function PlanesLanding() {
  const catalogo = usePlanes()

  return (
    <TarjetasPlanes
      catalogo={catalogo}
      accion={(p) => (
        <Link to={`/elegir-plan?plan=${encodeURIComponent(p.codigo)}`} className="plan-boton">
          Elegir {p.nombre}
        </Link>
      )}
    />
  )
}
