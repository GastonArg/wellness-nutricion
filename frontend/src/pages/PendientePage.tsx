import { Link } from 'react-router-dom'

interface Props {
  titulo: string
  texto: string
}

export function PendientePage({ titulo, texto }: Props) {
  return (
    <main className="pagina-mensaje">
      <h1>{titulo}</h1>
      <p>{texto}</p>
      <Link to="/test" className="boton-principal">
        Ir al test
      </Link>
    </main>
  )
}
