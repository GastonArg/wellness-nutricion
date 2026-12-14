import { useRef, useState, type FormEvent } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { EMAIL_VALIDO } from '../lib/validaciones'
import { Campo } from './Campo'
import './EnlaceVencido.css'

// Enlace personal vencido o inexistente (HU-21). El correo solo se lleva al formulario de la
// elección de plan: no se consulta si está registrado ni se da acceso con él, porque cualquiera
// puede escribir un correo ajeno. Al confirmar el plan, el servidor lo vincula y renueva el enlace.
export function EnlaceVencido() {
  const navigate = useNavigate()
  const [email, setEmail] = useState('')
  const [error, setError] = useState<string>()
  const campo = useRef<HTMLInputElement>(null)

  function continuar(evento: FormEvent) {
    evento.preventDefault()
    if (!EMAIL_VALIDO.test(email.trim())) {
      setError('Ingresá un correo electrónico válido.')
      campo.current?.focus()
      return
    }
    // Por el estado de la navegación y no en la dirección, que queda en el historial.
    navigate('/elegir-plan', { state: { email: email.trim() } })
  }

  return (
    <main className="pagina-mensaje">
      <h1>El enlace no es válido o venció</h1>
      <p>Ingresá tu correo para elegir tu plan. Si ya hiciste el test, usá el mismo.</p>

      <form className="enlace-vencido" onSubmit={continuar} noValidate>
        <Campo id="email" etiqueta="Correo electrónico" error={error}>
          <input
            id="email"
            ref={campo}
            type="email"
            autoComplete="email"
            placeholder="tu@email.com"
            maxLength={150}
            value={email}
            onChange={(e) => {
              setEmail(e.target.value)
              setError(undefined)
            }}
            aria-invalid={!!error}
            aria-describedby={error ? 'email-error' : undefined}
          />
        </Campo>
        <button type="submit" className="boton-principal">
          Continuar
        </button>
      </form>

      <p>
        ¿Querés ver tu resultado? <Link to="/test">Volvé a hacer el test</Link>: es gratuito y toma
        entre 3 y 5 minutos.
      </p>
    </main>
  )
}
