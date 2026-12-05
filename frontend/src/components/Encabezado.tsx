import { Link } from 'react-router-dom'

export function Encabezado() {
  return (
    <header className="encabezado">
      <Link to="/" className="logo">
        Wellness <span>Nutrición</span>
      </Link>
    </header>
  )
}
