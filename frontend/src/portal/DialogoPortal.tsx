import { useEffect, useRef, type ReactNode } from 'react'
import './DialogoPortal.css'

interface Props {
  titulo: string
  onCerrar: () => void
  children: ReactNode
}

// <dialog> modal: el navegador retiene el foco adentro y avisa con Escape.
export function DialogoPortal({ titulo, onCerrar, children }: Props) {
  const dialogo = useRef<HTMLDialogElement>(null)

  useEffect(() => {
    const elemento = dialogo.current
    elemento?.showModal()
    // Si el contenido se desplaza, el navegador enfoca el contenedor y no el primer campo.
    elemento?.querySelector('input')?.focus()
    return () => elemento?.close()
  }, [])

  return (
    <dialog
      ref={dialogo}
      className="dialogo"
      aria-labelledby="dialogo-titulo"
      onCancel={(e) => {
        e.preventDefault()
        onCerrar()
      }}
    >
      <div className="dialogo-marco">
        <h2 id="dialogo-titulo">{titulo}</h2>
        {children}
      </div>
    </dialog>
  )
}
