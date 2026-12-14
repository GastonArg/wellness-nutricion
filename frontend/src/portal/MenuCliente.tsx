import { useRef } from 'react'
import type { ModoFicha } from './FichaClienteDialogo'

interface Props {
  id: string
  nombre: string
  onAbrir: (modo: ModoFicha) => void
}

// Menú ⋮ de cada fila. Usa el popover del navegador: se cierra solo con Escape o al
// tocar afuera, y no lo recorta el borde de la tabla.
export function MenuCliente({ id, nombre, onAbrir }: Props) {
  const menu = useRef<HTMLDivElement>(null)
  const idMenu = `menu-${id}`

  return (
    <>
      <button
        type="button"
        className="menu-boton"
        aria-label={`Acciones de ${nombre}`}
        popoverTarget={idMenu}
        onClick={(e) => {
          const boton = e.currentTarget.getBoundingClientRect()
          if (menu.current) {
            menu.current.style.top = `${boton.bottom + window.scrollY + 4}px`
            menu.current.style.right = `${document.documentElement.clientWidth - boton.right}px`
          }
        }}
      >
        ⋮
      </button>
      <div ref={menu} id={idMenu} popover="auto" className="menu-opciones">
        <button
          type="button"
          popoverTarget={idMenu}
          popoverTargetAction="hide"
          onClick={() => onAbrir('ver')}
        >
          Ver detalle
        </button>
        <button
          type="button"
          popoverTarget={idMenu}
          popoverTargetAction="hide"
          onClick={() => onAbrir('editar')}
        >
          Editar
        </button>
      </div>
    </>
  )
}
