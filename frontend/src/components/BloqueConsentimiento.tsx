import { useId, useState } from 'react'
import type { TextoConsentimiento } from '../api/testEfca'

interface Props {
  texto: TextoConsentimiento
  aceptado: boolean
  onCambiar: (aceptado: boolean) => void
}

// Separa el contenido guardado en la base (TextoConsentimiento.Contenido) en partes.
// Formato: bloques separados por una línea en blanco. Los numerados ("1. ...") son
// las secciones; el anteúltimo, las firmas; el último, el texto de la casilla.
function separarContenido(contenido: string) {
  const bloques = contenido
    .split(/\r?\n\s*\r?\n/)
    .map((b) => b.trim())
    .filter(Boolean)

  const textoCasilla = bloques.pop() ?? ''
  const firmas = (bloques.pop() ?? '').split(/\r?\n/)
  const secciones = bloques.map((bloque) => {
    const [titulo, ...parrafos] = bloque.split(/\r?\n/)
    const coincidencia = /^(\d+)\.\s*(.*)$/.exec(titulo)
    return {
      numero: coincidencia?.[1] ?? '',
      titulo: coincidencia?.[2] ?? titulo,
      parrafos,
    }
  })

  return { secciones, firmas, textoCasilla }
}

export function BloqueConsentimiento({ texto, aceptado, onCambiar }: Props) {
  const [abierto, setAbierto] = useState(false)
  const idCuerpo = useId()
  const { secciones, firmas, textoCasilla } = separarContenido(texto.contenido)

  return (
    <section className="consentimiento" aria-labelledby={`${idCuerpo}-titulo`}>
      <div className="consentimiento-encabezado">
        <span className="consentimiento-icono" aria-hidden="true">
          📄
        </span>
        <div>
          <h2 id={`${idCuerpo}-titulo`} className="consentimiento-titulo">
            Consentimiento Informado
          </h2>
          <p className="consentimiento-subtitulo">
            Programa Virtual de Alimentación Consciente · Versión {texto.version}
          </p>
        </div>
      </div>

      <button
        type="button"
        className="consentimiento-desplegar"
        aria-expanded={abierto}
        aria-controls={idCuerpo}
        onClick={() => setAbierto((a) => !a)}
      >
        <span>{abierto ? 'Ocultar consentimiento' : 'Leer el consentimiento completo'}</span>
        <span className={`desplegar-icono ${abierto ? 'abierto' : ''}`} aria-hidden="true">
          ▼
        </span>
      </button>

      <div id={idCuerpo} className={`consentimiento-cuerpo ${abierto ? 'abierto' : ''}`} hidden={!abierto}>
        {secciones.map((s) => (
          <div className="consentimiento-bloque" key={s.numero + s.titulo}>
            <span className="bloque-numero" aria-hidden="true">
              {s.numero}
            </span>
            <div>
              <h3 className="bloque-titulo">{s.titulo}</h3>
              {s.parrafos.map((p) => (
                <p className="bloque-texto" key={p}>
                  {p}
                </p>
              ))}
            </div>
          </div>
        ))}

        <div className="consentimiento-firmas">
          {firmas.map((firma) => {
            const [nombre, ...cargo] = firma.split(' · ')
            return (
              <div key={firma}>
                <div className="firma-nombre">{nombre}</div>
                <div className="firma-cargo">{cargo.join(' · ')}</div>
              </div>
            )
          })}
        </div>
      </div>

      <label className="consentimiento-casilla">
        <input
          type="checkbox"
          checked={aceptado}
          onChange={(e) => onCambiar(e.target.checked)}
        />
        <span className="casilla-visual" aria-hidden="true" />
        <span className="casilla-texto">{textoCasilla}</span>
      </label>
    </section>
  )
}
