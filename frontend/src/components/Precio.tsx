import { formatearPrecio } from '../lib/formato'

interface Props {
  precio: number | null
  moneda: string | null
}

export function Precio({ precio, moneda }: Props) {
  if (precio === null) return 'Consultar'
  return (
    <>
      {formatearPrecio(precio)} {moneda && <small>{moneda}</small>}
    </>
  )
}
