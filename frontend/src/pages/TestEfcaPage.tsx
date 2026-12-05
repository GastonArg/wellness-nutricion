import { useEffect, useRef, useState, type FormEvent } from 'react'
import { useNavigate } from 'react-router-dom'
import {
  enviarTest,
  ErrorDemasiadosIntentos,
  ErrorValidacion,
  obtenerFormulario,
  type FormularioTest,
} from '../api/testEfca'
import { BloqueConsentimiento } from '../components/BloqueConsentimiento'
import './TestEfcaPage.css'

const OPCIONES = [
  { valor: 1, texto: 'Nunca' },
  { valor: 2, texto: 'Rara vez' },
  { valor: 3, texto: 'A veces' },
  { valor: 4, texto: 'Casi siempre' },
  { valor: 5, texto: 'Siempre' },
]

const EMAIL_VALIDO = /^[^\s@]+@[^\s@]+\.[^\s@]+$/
const TELEFONO_VALIDO = /^[0-9+\-() ]{6,30}$/

type Campo = 'nombre' | 'email' | 'telefono' | 'fechaNacimiento' | 'objetivoId'

interface Datos {
  nombre: string
  email: string
  telefono: string
  fechaNacimiento: string
  objetivoId: string
}

// Fecha máxima de nacimiento para tener 18 años hoy (formato yyyy-mm-dd).
function fechaMaximaNacimiento() {
  const hoy = new Date()
  const limite = new Date(hoy.getFullYear() - 18, hoy.getMonth(), hoy.getDate())
  const mm = String(limite.getMonth() + 1).padStart(2, '0')
  const dd = String(limite.getDate()).padStart(2, '0')
  return `${limite.getFullYear()}-${mm}-${dd}`
}

export function TestEfcaPage() {
  const navigate = useNavigate()

  const [formulario, setFormulario] = useState<FormularioTest | null>(null)
  const [errorCarga, setErrorCarga] = useState(false)

  const [respuestas, setRespuestas] = useState<Record<number, number>>({})
  const [datos, setDatos] = useState<Datos>({
    nombre: '',
    email: '',
    telefono: '',
    fechaNacimiento: '',
    objetivoId: '',
  })
  const [aceptaConsentimiento, setAceptaConsentimiento] = useState(false)

  const [errores, setErrores] = useState<Partial<Record<Campo, string>>>({})
  const [mensaje, setMensaje] = useState<string | null>(null)
  const [puedeReintentar, setPuedeReintentar] = useState(false)
  const [enviando, setEnviando] = useState(false)

  // Un id por test: si se reintenta o hay doble clic, el servidor no duplica.
  const idEnvio = useRef(crypto.randomUUID())
  const campos = useRef<Partial<Record<Campo, HTMLInputElement | HTMLSelectElement | null>>>({})

  useEffect(() => {
    obtenerFormulario()
      .then(setFormulario)
      .catch(() => setErrorCarga(true))
  }, [])

  if (errorCarga) {
    return (
      <main className="pagina-mensaje">
        <h1>No pudimos cargar el test</h1>
        <p>Revisá tu conexión e intentá de nuevo en unos minutos.</p>
        <button type="button" className="boton-principal" onClick={() => window.location.reload()}>
          Reintentar
        </button>
      </main>
    )
  }

  if (!formulario) {
    return (
      <main className="pagina-mensaje" aria-busy="true">
        <p>Cargando el test…</p>
      </main>
    )
  }

  const preguntas = formulario.preguntas
  const respondidas = preguntas.filter((p) => respuestas[p.id] !== undefined).length
  const porcentaje = (respondidas / preguntas.length) * 100
  const fechaMaxima = fechaMaximaNacimiento()

  function cambiarDato(campo: Campo, valor: string) {
    setDatos((d) => ({ ...d, [campo]: valor }))
    setErrores((e) => ({ ...e, [campo]: undefined }))
  }

  function enfocar(campo: Campo) {
    campos.current[campo]?.focus()
  }

  // Validación en el navegador (el servidor vuelve a validar todo).
  function validar(): boolean {
    const sinResponder = preguntas.filter((p) => respuestas[p.id] === undefined)
    if (sinResponder.length > 0) {
      const cuantas = sinResponder.length === 1 ? 'Te falta 1' : `Te faltan ${sinResponder.length}`
      setMensaje(
        `Por favor respondé todas las preguntas. ${cuantas}: ` +
          sinResponder.map((p) => `pregunta ${p.orden}`).join(', ') +
          '.',
      )
      setPuedeReintentar(false)
      document
        .getElementById(`pregunta-${sinResponder[0].id}`)
        ?.scrollIntoView({ behavior: 'smooth', block: 'center' })
      return false
    }

    const nuevos: Partial<Record<Campo, string>> = {}
    if (!datos.nombre.trim()) nuevos.nombre = 'Ingresá tu nombre y apellido.'
    if (!EMAIL_VALIDO.test(datos.email.trim())) nuevos.email = 'Ingresá un correo electrónico válido.'
    const telefono = datos.telefono.trim()
    if (!telefono) {
      nuevos.telefono = 'Ingresá tu WhatsApp o teléfono.'
    } else if (!TELEFONO_VALIDO.test(telefono) || telefono.replace(/\D/g, '').length < 6) {
      nuevos.telefono = 'Ingresá un teléfono válido (solo números, espacios, +, - o paréntesis).'
    }
    if (datos.fechaNacimiento && datos.fechaNacimiento > fechaMaxima) {
      nuevos.fechaNacimiento = 'El programa es para personas adultas (18 años o más).'
    }

    setErrores(nuevos)
    const primero = (['nombre', 'email', 'telefono', 'fechaNacimiento'] as Campo[]).find((c) => nuevos[c])
    if (primero) {
      setMensaje('Revisá los datos marcados.')
      setPuedeReintentar(false)
      enfocar(primero)
      return false
    }

    setMensaje(null)
    return true
  }

  async function enviar(evento?: FormEvent) {
    evento?.preventDefault()
    if (enviando || !aceptaConsentimiento || !formulario || !validar()) return

    setEnviando(true)
    try {
      const resultado = await enviarTest({
        idEnvio: idEnvio.current,
        respuestas: preguntas.map((p) => ({ preguntaId: p.id, valor: respuestas[p.id] })),
        nombre: datos.nombre.trim(),
        email: datos.email.trim(),
        telefono: datos.telefono.trim(),
        fechaNacimiento: datos.fechaNacimiento || null,
        objetivoId: datos.objetivoId ? Number(datos.objetivoId) : null,
        textoConsentimientoId: formulario.consentimiento.id,
        aceptaConsentimiento,
      })
      navigate(`/resultado/${resultado.token}`, { state: resultado })
    } catch (error) {
      if (error instanceof ErrorValidacion) {
        const delServidor: Partial<Record<Campo, string>> = {}
        for (const campo of ['nombre', 'email', 'telefono', 'fechaNacimiento', 'objetivoId'] as Campo[]) {
          if (error.errores[campo]) delServidor[campo] = error.errores[campo][0]
        }
        setErrores(delServidor)
        const otros = Object.entries(error.errores)
          .filter(([campo]) => !(campo in delServidor))
          .flatMap(([, mensajes]) => mensajes)
        setMensaje(otros.length > 0 ? otros.join(' ') : 'Revisá los datos marcados.')
        setPuedeReintentar(false)
        const primero = (Object.keys(delServidor) as Campo[])[0]
        if (primero) enfocar(primero)
      } else if (error instanceof ErrorDemasiadosIntentos) {
        setMensaje('Hubo demasiados intentos seguidos. Esperá unos minutos y volvé a intentar.')
        setPuedeReintentar(true)
      } else {
        // Falla de red o del servidor: se conserva todo y se puede reintentar.
        setMensaje('No pudimos guardar tu test. Revisá tu conexión e intentá de nuevo: tus respuestas siguen acá.')
        setPuedeReintentar(true)
      }
    } finally {
      setEnviando(false)
    }
  }

  return (
    <main>
      <section className="test-intro">
        <p className="intro-antetitulo">Módulo 1 · Evaluación inicial</p>
        <h1>
          Test <em>EFCA</em>
        </h1>
        <p>
          Escala de Fenotipo de Comportamiento Alimentario. Respondé 16 preguntas cortas y descubrí
          cuál es tu patrón alimentario predominante.
        </p>
        <ul className="intro-chips">
          <li>📋 {preguntas.length} preguntas</li>
          <li>⏱ 3 a 5 minutos</li>
          <li>✨ Resultado al instante</li>
          <li>🔒 Datos confidenciales</li>
        </ul>
      </section>

      <div className="progreso">
        <div className="progreso-interno">
          <span className="progreso-etiqueta">Tu progreso</span>
          <div
            className="progreso-pista"
            role="progressbar"
            aria-label="Preguntas respondidas"
            aria-valuemin={0}
            aria-valuemax={preguntas.length}
            aria-valuenow={respondidas}
          >
            <div className="progreso-relleno" style={{ width: `${porcentaje}%` }} />
          </div>
          <span className="progreso-cuenta">
            {respondidas} / {preguntas.length}
          </span>
        </div>
      </div>

      <form className="test-formulario" onSubmit={enviar} noValidate>
        {preguntas.map((pregunta) => (
          <fieldset
            key={pregunta.id}
            id={`pregunta-${pregunta.id}`}
            className={`pregunta ${respuestas[pregunta.id] !== undefined ? 'respondida' : ''}`}
          >
            <legend className="pregunta-encabezado">
              <span className="pregunta-numero" aria-hidden="true">
                {String(pregunta.orden).padStart(2, '0')}
              </span>
              <span className="pregunta-texto">
                <span className="visualmente-oculto">Pregunta {pregunta.orden}: </span>
                {pregunta.texto}
              </span>
            </legend>
            <div className="pregunta-opciones">
              {OPCIONES.map((opcion) => (
                <label key={opcion.valor} className="opcion">
                  <input
                    type="radio"
                    name={`pregunta-${pregunta.id}`}
                    value={opcion.valor}
                    checked={respuestas[pregunta.id] === opcion.valor}
                    onChange={() => setRespuestas((r) => ({ ...r, [pregunta.id]: opcion.valor }))}
                  />
                  <span className="opcion-caja">
                    <span className="opcion-punto" aria-hidden="true">
                      {opcion.valor}
                    </span>
                    <span className="opcion-texto">{opcion.texto}</span>
                  </span>
                </label>
              ))}
            </div>
          </fieldset>
        ))}

        <section className="datos" aria-labelledby="datos-titulo">
          <h2 id="datos-titulo">Tus datos de contacto</h2>
          <p>
            Completá tus datos para ver tu resultado y para que el equipo pueda acompañarte. Toda la
            información es confidencial y de uso exclusivo del programa.
          </p>

          <div className="datos-grilla">
            <div className="campo">
              <label htmlFor="nombre">Nombre y apellido *</label>
              <input
                id="nombre"
                ref={(el) => {
                  campos.current.nombre = el
                }}
                type="text"
                autoComplete="name"
                placeholder="Ej: María García"
                maxLength={150}
                value={datos.nombre}
                onChange={(e) => cambiarDato('nombre', e.target.value)}
                aria-invalid={!!errores.nombre}
                aria-describedby={errores.nombre ? 'nombre-error' : undefined}
              />
              {errores.nombre && (
                <span id="nombre-error" className="campo-error">
                  {errores.nombre}
                </span>
              )}
            </div>

            <div className="campo">
              <label htmlFor="email">Correo electrónico *</label>
              <input
                id="email"
                ref={(el) => {
                  campos.current.email = el
                }}
                type="email"
                autoComplete="email"
                placeholder="tu@email.com"
                maxLength={150}
                value={datos.email}
                onChange={(e) => cambiarDato('email', e.target.value)}
                aria-invalid={!!errores.email}
                aria-describedby={errores.email ? 'email-error' : undefined}
              />
              {errores.email && (
                <span id="email-error" className="campo-error">
                  {errores.email}
                </span>
              )}
            </div>

            <div className="campo">
              <label htmlFor="telefono">WhatsApp / Teléfono *</label>
              <input
                id="telefono"
                ref={(el) => {
                  campos.current.telefono = el
                }}
                type="tel"
                autoComplete="tel"
                placeholder="Ej: +54 9 11 1234-5678"
                maxLength={30}
                value={datos.telefono}
                onChange={(e) => cambiarDato('telefono', e.target.value)}
                aria-invalid={!!errores.telefono}
                aria-describedby={errores.telefono ? 'telefono-error' : undefined}
              />
              {errores.telefono && (
                <span id="telefono-error" className="campo-error">
                  {errores.telefono}
                </span>
              )}
            </div>

            <div className="campo">
              <label htmlFor="fechaNacimiento">Fecha de nacimiento</label>
              <input
                id="fechaNacimiento"
                ref={(el) => {
                  campos.current.fechaNacimiento = el
                }}
                type="date"
                autoComplete="bday"
                max={fechaMaxima}
                value={datos.fechaNacimiento}
                onChange={(e) => cambiarDato('fechaNacimiento', e.target.value)}
                aria-invalid={!!errores.fechaNacimiento}
                aria-describedby={errores.fechaNacimiento ? 'fecha-error' : undefined}
              />
              {errores.fechaNacimiento && (
                <span id="fecha-error" className="campo-error">
                  {errores.fechaNacimiento}
                </span>
              )}
            </div>

            <div className="campo completo">
              <label htmlFor="objetivoId">¿Cuál es tu objetivo principal?</label>
              <select
                id="objetivoId"
                ref={(el) => {
                  campos.current.objetivoId = el
                }}
                value={datos.objetivoId}
                onChange={(e) => cambiarDato('objetivoId', e.target.value)}
              >
                <option value="">Seleccioná una opción</option>
                {formulario.objetivos.map((o) => (
                  <option key={o.id} value={o.id}>
                    {o.descripcion}
                  </option>
                ))}
              </select>
              {errores.objetivoId && <span className="campo-error">{errores.objetivoId}</span>}
            </div>
          </div>

          <p className="nota-privacidad">
            🔒 Tus datos son confidenciales y de uso exclusivo del programa. No se comparten con terceros.
          </p>
        </section>

        <BloqueConsentimiento
          texto={formulario.consentimiento}
          aceptado={aceptaConsentimiento}
          onCambiar={setAceptaConsentimiento}
        />

        {mensaje && (
          <div className="mensaje-validacion" role="alert">
            <p>⚠️ {mensaje}</p>
            {puedeReintentar && (
              <button type="button" className="boton-reintentar" onClick={() => enviar()} disabled={enviando}>
                Reintentar
              </button>
            )}
          </div>
        )}

        <div className="enviar">
          <button
            type="submit"
            className="boton-principal"
            disabled={!aceptaConsentimiento || enviando}
            aria-describedby="enviar-nota"
          >
            {enviando ? 'Calculando…' : 'Ver mi fenotipo'} <span aria-hidden="true">→</span>
          </button>
          <p id="enviar-nota" className={`enviar-nota ${aceptaConsentimiento ? '' : 'pendiente'}`}>
            {aceptaConsentimiento
              ? 'Vas a ver tu resultado apenas termines.'
              : 'Aceptá el consentimiento informado para continuar.'}
          </p>
        </div>
      </form>
    </main>
  )
}
