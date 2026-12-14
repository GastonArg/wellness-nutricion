import { useRef, type ReactNode } from 'react'
import { Link } from 'react-router-dom'
import { Encabezado } from '../components/Encabezado'
import {
  EQUIPO,
  FENOTIPOS,
  MATERIALES,
  PASOS,
  PLANES,
  PREGUNTAS,
  SECCIONES,
  SITUACIONES,
} from './landingContenido'
import './LandingPage.css'

// Landing del programa (HU-12). Se genera como HTML al compilar (scripts/prerender.mjs), así
// que no puede depender de JavaScript para leerse: menú y preguntas usan <details>.
export function LandingPage() {
  const menu = useRef<HTMLDetailsElement>(null)

  const enlaces = SECCIONES.map(({ id, titulo }) => (
    <li key={id}>
      <a href={`#${id}`} onClick={() => menu.current?.removeAttribute('open')}>
        {titulo}
      </a>
    </li>
  ))

  return (
    <div className="landing">
      <Encabezado>
        <nav className="landing-menu" aria-label="Secciones">
          <ul className="landing-enlaces">{enlaces}</ul>
          <Link to="/test" className="boton-principal compacto">
            Hacer el test<span className="solo-ancho">&nbsp;EFCA</span>
          </Link>
          <details ref={menu} className="landing-desplegable">
            <summary>Menú</summary>
            <ul>{enlaces}</ul>
          </details>
        </nav>
      </Encabezado>

      <main>
        <section className="portada">
          <div className="portada-texto">
            <p className="etiqueta">Reeducación Alimentaria · 4 Semanas</p>
            <h1>
              Reeducación <em>por tu Fenotipo</em>
            </h1>
            <p className="portada-bajada">
              No es una dieta más. Es un método de reeducación alimentaria nutricional que parte de
              tu fenotipo de comportamiento alimentario para transformar tus hábitos de forma real y
              sostenible.
            </p>
            <dl className="portada-datos">
              <div>
                <dt>Duración</dt>
                <dd>4 Semanas</dd>
              </div>
              <div>
                <dt>Modalidad</dt>
                <dd>100% Virtual</dd>
              </div>
              <div>
                <dt>Metodología</dt>
                <dd>EFCA + Mindful</dd>
              </div>
            </dl>
            <div className="portada-acciones">
              <Link to="/test" className="boton-principal">
                Descubrí tu fenotipo
              </Link>
              <a href="#test" className="enlace-secundario">
                ¿Cómo funciona?
              </a>
            </div>
          </div>
          <div className="portada-panel">
            <div className="portada-tarjeta">
              <Icono>🌿</Icono>
              <p className="portada-programa">Reeducación Alimentaria</p>
              <p className="portada-lema">Wellness Nutrición · Método por fenotipo</p>
              <ul>
                <li>
                  <strong>5</strong> Fenotipos
                </li>
                <li>
                  <strong>4</strong> Semanas
                </li>
                <li>
                  <strong>1</strong> Test inicial
                </li>
                <li>
                  <strong aria-hidden="true">✉</strong> Programa por mail
                </li>
              </ul>
            </div>
          </div>
        </section>

        <section id="quienes" className="seccion crema quienes">
          <div className="aparece">
            <p className="etiqueta">Para quién es</p>
            <h2>
              ¿Te identificás con <em>alguna de estas</em> situaciones?
            </h2>
            <p className="bajada">
              Este programa de reeducación alimentaria es para personas adultas que quieren
              transformar su relación con la comida de manera real y sostenible, entendiendo primero
              por qué comen como comen — sin restricciones extremas ni dietas de moda.
            </p>
          </div>
          <ul className="situaciones aparece">
            {SITUACIONES.map((s) => (
              <li key={s.titulo}>
                <Icono>{s.icono}</Icono>
                <div>
                  <h3>{s.titulo}</h3>
                  <p>{s.texto}</p>
                </div>
              </li>
            ))}
          </ul>
        </section>

        <section id="test" className="seccion oscura">
          <Titulo
            etiqueta="El punto de partida de la reeducación"
            bajada="No se puede reeducar un hábito sin entender primero por qué existe. La Escala EFCA identifica tu fenotipo de comportamiento alimentario y permite que cada semana del programa de reeducación esté diseñada específicamente para vos."
          >
            Reeducar empieza por <em>entenderte</em>
          </Titulo>
          <ol className="recorrido">
            {PASOS.map((p, i) => (
              <li key={p.titulo} className="aparece">
                <span className="recorrido-circulo" aria-hidden="true">
                  {p.icono}
                  <span className="recorrido-numero">{i + 1}</span>
                </span>
                <h3>{p.titulo}</h3>
                <p>{p.texto}</p>
              </li>
            ))}
          </ol>
          <div className="test-llamado aparece">
            <Icono>🧬</Icono>
            <h3>Test EFCA — 100% gratuito</h3>
            <p>
              Completá la Escala de Fenotipo de Comportamiento Alimentario y descubrí cuál es tu
              patrón alimentario. El test es gratuito. Para recibir tu programa de reeducación
              alimentaria de 4 semanas, elegís tu plan y confirmás el pago.
            </p>
            <Link to="/test" className="boton-principal dorado">
              Hacer el test gratis <span aria-hidden="true">→</span>
            </Link>
            <p className="nota">
              Gratuito · 3–5 minutos · Programa disponible con pago confirmado
            </p>
          </div>
        </section>

        <section id="fenotipos" className="seccion crema">
          <Titulo
            etiqueta="Escala EFCA"
            bajada="La EFCA identifica 5 subescalas de conducta alimentaria. El test determina cuál es tu perfil predominante y con eso construimos tu reeducación alimentaria: qué trabajar, en qué orden y con qué herramientas cada semana."
          >
            ¿Cuál es <em>tu fenotipo</em>?
          </Titulo>
          <ul className="fenotipos">
            {FENOTIPOS.map((f) => (
              <li key={f.titulo} className="cuadro aparece">
                <Icono>{f.icono}</Icono>
                <h3>{f.titulo}</h3>
                <p>{f.texto}</p>
              </li>
            ))}
          </ul>
          <div className="centrado">
            <p>¿Ya sabés cuál es el tuyo? El test lo confirma en minutos.</p>
            <Link to="/test" className="boton-principal">
              Hacer el test EFCA <span aria-hidden="true">→</span>
            </Link>
          </div>
        </section>

        <section id="material" className="seccion">
          <Titulo
            etiqueta="Material incluido"
            bajada="Una vez identificado tu perfil, recibís por mail el programa completo de reeducación alimentaria de 4 semanas con todo el material personalizado."
          >
            Tu programa de reeducación <em>según tu fenotipo</em>
          </Titulo>
          <ul className="materiales">
            {MATERIALES.map((m) => (
              <li key={m.titulo} className="cuadro aparece">
                <Icono>{m.icono}</Icono>
                <div>
                  <h3>{m.titulo}</h3>
                  <p>{m.texto}</p>
                </div>
              </li>
            ))}
          </ul>
        </section>

        <section id="equipo" className="seccion crema">
          <Titulo etiqueta="El equipo">
            Profesionales <em>a cargo</em>
          </Titulo>
          <ul className="equipo">
            {EQUIPO.map((p) => (
              <li key={p.nombre} className="aparece">
                <span className="equipo-avatar" aria-hidden="true">
                  👩‍⚕️
                </span>
                <h3>{p.nombre}</h3>
                <p className="equipo-matricula">{p.matricula}</p>
                <p>{p.texto}</p>
              </li>
            ))}
          </ul>
        </section>

        <section id="precios" className="seccion">
          <Titulo
            etiqueta="Planes y precios"
            bajada="El test EFCA es gratuito. Para recibir tu programa completo de reeducación alimentaria de 4 semanas según tu fenotipo, elegí el plan que mejor te acompaña."
          >
            Elegí el plan <em>que mejor te acompaña</em>
          </Titulo>
          <ul className="planes">
            {PLANES.map((p) => (
              <li key={p.codigo} className={p.destacado ? 'plan destacado' : 'plan'}>
                {p.destacado && (
                  <p className="plan-insignia">
                    <span aria-hidden="true">⭐ </span>Más elegido
                  </p>
                )}
                <h3>{p.nombre}</h3>
                <p className="plan-subtitulo">{p.subtitulo}</p>
                <p className="plan-precio">Consultar</p>
                <p className="plan-leyenda">{p.leyenda}</p>
                <ul>
                  {p.prestaciones.map((prestacion) => (
                    <li key={prestacion}>{prestacion}</li>
                  ))}
                </ul>
                <Link to={`/elegir-plan?plan=${p.codigo}`} className="plan-boton">
                  Elegir {p.nombre}
                </Link>
              </li>
            ))}
          </ul>
          <p className="nota centrado">
            Test EFCA gratuito · Elegís tu plan y confirmás el pago · Programa enviado en 24–48 hs
            hábiles
          </p>
        </section>

        <section id="faq" className="seccion crema">
          <Titulo etiqueta="Preguntas frecuentes">
            Todo lo que <em>necesitás saber</em>
          </Titulo>
          <div className="preguntas">
            {PREGUNTAS.map((p) => (
              // El mismo name hace que al abrir una se cierre la anterior, sin JavaScript.
              <details key={p.titulo} name="faq">
                <summary>{p.titulo}</summary>
                <p>{p.texto}</p>
              </details>
            ))}
          </div>
        </section>

        <section className="seccion final">
          <p className="etiqueta">Empezá hoy, gratis</p>
          <h2>
            Tu reeducación empieza <em>conociendo tu fenotipo</em>
          </h2>
          <p className="bajada">
            Hacé el test EFCA gratuito y recibí tu programa de reeducación alimentaria personalizado
            en tu mail.
          </p>
          <Link to="/test" className="boton-principal dorado">
            Hacer el test ahora <span aria-hidden="true">→</span>
          </Link>
          <p className="nota">
            Gratuito · Sin registro previo · Programa en 24–48 hs hábiles de confirmado el pago ·
            Avalado por Lic. en Nutrición MP 1440/2 y MP 1512/2
          </p>
        </section>
      </main>

      <footer className="pie">
        <p className="pie-logo">Wellness Nutrición</p>
        <p>Programa “ReConectá con Vos” · Reeducación Alimentaria por Fenotipo</p>
        <p>Lic. Alurralde &amp; Lic. Borras</p>
        <p className="pie-aviso">
          Dirigido a personas adultas sanas. No reemplaza la consulta nutricional ni médica.
        </p>
      </footer>
    </div>
  )
}

function Icono({ children }: { children: string }) {
  return (
    <span className="icono" aria-hidden="true">
      {children}
    </span>
  )
}

interface TituloProps {
  etiqueta: string
  bajada?: string
  children: ReactNode
}

function Titulo({ etiqueta, bajada, children }: TituloProps) {
  return (
    <div className="titulo aparece">
      <p className="etiqueta">{etiqueta}</p>
      <h2>{children}</h2>
      {bajada && <p className="bajada">{bajada}</p>}
    </div>
  )
}
