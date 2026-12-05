import { useEffect, useState } from 'react'
import { Link, useLocation, useParams } from 'react-router-dom'
import { ErrorNoEncontrado, obtenerResultado, type ResultadoTest } from '../api/testEfca'
import './ResultadoPage.css'

type Estado =
  | { tipo: 'cargando' }
  | { tipo: 'listo'; resultado: ResultadoTest }
  | { tipo: 'invalido' }
  | { tipo: 'error' }

// Muestra el resultado del test identificado por el token del cliente (spec 02).
// Si se llega desde el test, usa el resultado recibido; si se recarga, lo pide a la API.
export function ResultadoPage() {
  const { token = '' } = useParams()
  const location = useLocation()
  const recibido = location.state as ResultadoTest | null

  const [estado, setEstado] = useState<Estado>(() =>
    recibido?.token === token ? { tipo: 'listo', resultado: recibido } : { tipo: 'cargando' },
  )
  const [barrasVisibles, setBarrasVisibles] = useState(false)

  useEffect(() => {
    if (estado.tipo !== 'cargando') return
    obtenerResultado(token)
      .then((resultado) => setEstado({ tipo: 'listo', resultado }))
      .catch((error) => setEstado({ tipo: error instanceof ErrorNoEncontrado ? 'invalido' : 'error' }))
  }, [estado.tipo, token])

  useEffect(() => {
    if (estado.tipo !== 'listo') return
    window.scrollTo({ top: 0 })
    const temporizador = setTimeout(() => setBarrasVisibles(true), 200)
    return () => clearTimeout(temporizador)
  }, [estado.tipo])

  if (estado.tipo === 'cargando') {
    return (
      <main className="pagina-mensaje" aria-busy="true">
        <p>Cargando tu resultado…</p>
      </main>
    )
  }

  if (estado.tipo === 'invalido') {
    return (
      <main className="pagina-mensaje">
        <h1>El enlace no es válido o venció</h1>
        <p>Podés volver a hacer el test: es gratuito y toma entre 3 y 5 minutos.</p>
        <Link to="/test" className="boton-principal">
          Hacer el test
        </Link>
      </main>
    )
  }

  if (estado.tipo === 'error') {
    return (
      <main className="pagina-mensaje">
        <h1>No pudimos cargar tu resultado</h1>
        <p>Revisá tu conexión e intentá de nuevo.</p>
        <button type="button" className="boton-principal" onClick={() => setEstado({ tipo: 'cargando' })}>
          Reintentar
        </button>
      </main>
    )
  }

  const { resultado } = estado
  const { predominante } = resultado
  const nivel = predominante.nivel.charAt(0).toUpperCase() + predominante.nivel.slice(1)

  return (
    <main>
      <section className="resultado-hero">
        <p className="resultado-antetitulo">Tu resultado · Escala EFCA</p>
        <p className="resultado-intro">Tu fenotipo alimentario predominante es</p>
        <h1 className="resultado-nombre">
          {predominante.icono && <span aria-hidden="true">{predominante.icono} </span>}
          <em>{predominante.nombre}</em>
        </h1>
        <p className="resultado-nivel">
          <span className="nivel-punto" aria-hidden="true" />
          Nivel {nivel}
        </p>
      </section>

      <div className="resultado-cuerpo">
        <section className="tarjeta">
          <h2>¿Qué es el fenotipo {predominante.nombre}?</h2>
          <p className="tarjeta-texto">{predominante.descripcion}</p>
        </section>

        <section className="tarjeta tarjeta-crema">
          <h2>Tus puntajes por fenotipo</h2>
          <ul className="puntajes">
            {resultado.fenotipos.map((f) => {
              const porcentaje = Math.round((f.puntaje / f.puntajeMax) * 100)
              return (
                <li key={f.codigo} className="puntaje">
                  <div className="puntaje-encabezado">
                    <span className="puntaje-nombre">
                      {f.esPredominante && '★ '}
                      {f.nombre}
                      {f.esPredominante && ' (predominante)'}
                    </span>
                    <span className="puntaje-valores">
                      <span className={`puntaje-nivel ${f.nivel}`}>{f.nivel.toUpperCase()}</span> ·{' '}
                      {f.puntaje}/{f.puntajeMax} pts
                    </span>
                  </div>
                  <div
                    className="puntaje-pista"
                    role="img"
                    aria-label={`${f.nombre}: ${f.puntaje} de ${f.puntajeMax} puntos, nivel ${f.nivel}`}
                  >
                    <div
                      className={`puntaje-relleno ${f.nivel}`}
                      style={{ width: barrasVisibles ? `${porcentaje}%` : '0%' }}
                    />
                  </div>
                </li>
              )
            })}
          </ul>
        </section>

        <section className="tarjeta tarjeta-verde">
          <span className="tarjeta-icono" aria-hidden="true">
            ✉️
          </span>
          <h2>Tu resultado quedó registrado</h2>
          <p>
            Para recibir tu programa de 4 semanas personalizado para tu fenotipo{' '}
            <strong>{predominante.nombre}</strong>, elegí tu plan y confirmá el pago. Lo recibís en{' '}
            <strong>24–48 hs hábiles</strong> de confirmado el pago, en este correo:
          </p>
          <div className="correo-registrado">{resultado.email}</div>
        </section>

        <section className="tarjeta">
          <h2>Próximos pasos</h2>
          <ol className="pasos">
            <li>
              <span className="paso-numero" aria-hidden="true">1</span>
              <div>
                <div className="paso-titulo">Elegí tu plan y confirmá el pago</div>
                <div className="paso-texto">
                  El test es gratuito. Para recibir el programa de 4 semanas, elegí el plan que mejor te
                  acompaña y completá el pago. Tenés 3 opciones: Esencial, Completo o Premium.
                </div>
              </div>
            </li>
            <li>
              <span className="paso-numero" aria-hidden="true">2</span>
              <div>
                <div className="paso-titulo">Recibís tu programa personalizado</div>
                <div className="paso-texto">
                  En 24–48 hs hábiles de confirmado el pago, las licenciadas envían el programa completo de
                  4 semanas adaptado a tu fenotipo. Revisá también la carpeta de spam.
                </div>
              </div>
            </li>
            <li>
              <span className="paso-numero" aria-hidden="true">3</span>
              <div>
                <div className="paso-titulo">Comenzá tu semana 1</div>
                <div className="paso-texto">
                  Con el material en mano, arrancás con objetivos claros, menús, herramientas de mindful
                  eating y registros adaptados a tu perfil.
                </div>
              </div>
            </li>
          </ol>

          <Link to={`/elegir-plan/${resultado.token}`} className="boton-principal boton-ancho">
            Ver planes y confirmar pago →
          </Link>
        </section>
      </div>
    </main>
  )
}
