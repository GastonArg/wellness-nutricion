import { useEffect, useRef, useState, type ReactNode } from 'react'
import { Link } from 'react-router-dom'
import type { Contacto, PlanConfirmado } from '../api/eleccionPlan'
import { enlaceWhatsApp, formatearTelefono } from '../lib/telefono'
import { Precio } from './Precio'
import './AvisosPlan.css'

// Pantallas finales de la elección de plan, con o sin test (HU-18 a HU-20).

interface PagoRegistradoProps {
  plan?: string | null
  contacto: Contacto | null
}

export function PagoRegistrado({ plan, contacto }: PagoRegistradoProps) {
  return (
    <main className="pagina-mensaje">
      <h1>Tu pago ya está registrado</h1>
      <p>
        {plan && (
          <>
            Tu plan es <strong>{plan}</strong>.{' '}
          </>
        )}
        Para cambiarlo, comunicate con el equipo.
      </p>
      {contacto && (
        <Canales contacto={contacto} mensaje="Hola, quiero consultar por un cambio de plan. Soy " />
      )}
      <Link to="/" className="boton-principal">
        Ir al inicio
      </Link>
    </main>
  )
}

interface ConfirmacionProps {
  confirmado: PlanConfirmado
  onCambiar: () => void
  children?: ReactNode
}

export function ConfirmacionPlan({ confirmado, onCambiar, children }: ConfirmacionProps) {
  const { plan, precio, moneda, pago, contacto } = confirmado
  const titulo = useRef<HTMLHeadingElement>(null)

  // Cambió toda la pantalla: se sube y se anuncia el título nuevo.
  useEffect(() => {
    window.scrollTo({ top: 0, behavior: 'instant' })
    titulo.current?.focus({ preventScroll: true })
  }, [])

  return (
    <main className="pagina-mensaje confirmacion">
      <h1 ref={titulo} tabIndex={-1}>
        Elegiste el plan {plan}
      </h1>
      <p className="confirmacion-precio">
        <Precio precio={precio} moneda={moneda} />
      </p>

      {pago && contacto ? (
        <section className="confirmacion-pago">
          <h2>Cómo pagar</h2>
          <ol>
            <li>
              Transferí{' '}
              <strong>
                <Precio precio={precio} moneda={moneda} />
              </strong>{' '}
              a esta cuenta:
              <dl>
                {pago.alias && <Dato nombre="Alias" valor={pago.alias} copiable />}
                {pago.cbu && <Dato nombre="CBU" valor={pago.cbu} copiable />}
                <Dato nombre="Titular" valor={pago.titular} />
                {pago.banco && <Dato nombre="Banco" valor={pago.banco} />}
              </dl>
            </li>
            <li>
              En la referencia, poné <strong>tu nombre y apellido</strong>.
            </li>
            <li>
              Mandanos el comprobante:
              <Canales
                contacto={contacto}
                mensaje={`Hola, te envío el comprobante de pago del plan ${plan}. Soy `}
              />
            </li>
          </ol>
        </section>
      ) : (
        <section className="confirmacion-pago">
          <h2>Cómo sigue</h2>
          <p>
            {precio === null
              ? 'El equipo te va a informar el monto y cómo pagarlo.'
              : 'El equipo te va a contactar para coordinar el pago.'}
          </p>
          {contacto && (
            <>
              <p>Si preferís, escribinos:</p>
              <Canales
                contacto={contacto}
                mensaje={`Hola, elegí el plan ${plan} y quiero coordinar el pago. Soy `}
              />
            </>
          )}
        </section>
      )}

      <p>
        En <strong>24–48 hs hábiles</strong> de confirmado el pago recibís el programa en tu correo.
      </p>
      {children}
      <button type="button" className="plan-boton" onClick={onCambiar}>
        Cambiar de plan
      </button>
    </main>
  )
}

function Canales({ contacto, mensaje }: { contacto: Contacto; mensaje: string }) {
  return (
    <ul className="canales">
      {contacto.whatsApp && (
        <li>
          WhatsApp:{' '}
          <a
            href={`${enlaceWhatsApp(contacto.whatsApp)}?text=${encodeURIComponent(mensaje)}`}
            target="_blank"
            rel="noreferrer"
          >
            {formatearTelefono(contacto.whatsApp)}
          </a>
        </li>
      )}
      {contacto.correo && (
        <li>
          Correo: <a href={`mailto:${contacto.correo}`}>{contacto.correo}</a>
        </li>
      )}
    </ul>
  )
}

interface DatoProps {
  nombre: string
  valor: string
  copiable?: boolean
}

function Dato({ nombre, valor, copiable }: DatoProps) {
  const [aviso, setAviso] = useState('Copiar')
  const texto = useRef<HTMLSpanElement>(null)

  async function copiar() {
    try {
      await navigator.clipboard.writeText(valor)
      setAviso('¡Copiado!')
    } catch {
      // El navegador no permite copiar: queda seleccionado para hacerlo a mano.
      window.getSelection()?.selectAllChildren(texto.current!)
      setAviso('Seleccionado')
    }
    setTimeout(() => setAviso('Copiar'), 2500)
  }

  return (
    <div>
      <dt>{nombre}</dt>
      <dd>
        <span ref={texto}>{valor}</span>
        {copiable && (
          <button type="button" onClick={copiar} aria-label={`Copiar ${nombre}`}>
            <span aria-live="polite">{aviso}</span>
          </button>
        )}
      </dd>
    </div>
  )
}
