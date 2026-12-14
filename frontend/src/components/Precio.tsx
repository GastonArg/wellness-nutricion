import type { Plan } from '../api/planes'
import { formatearPrecio } from '../lib/formato'

export function Precio({ plan }: { plan: Plan }) {
  if (plan.precio === null) return 'Consultar'
  return (
    <>
      {formatearPrecio(plan.precio)} {plan.moneda && <small>{plan.moneda}</small>}
    </>
  )
}
