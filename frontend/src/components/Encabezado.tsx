import type { ReactNode } from 'react'
import { Link } from 'react-router-dom'

export function Encabezado({ children }: { children?: ReactNode }) {
  return (
    <header className="encabezado">
      <Link to="/" className="logo">
        Wellness <span>Nutrición</span>
      </Link>
      {children}
    </header>
  )
}
