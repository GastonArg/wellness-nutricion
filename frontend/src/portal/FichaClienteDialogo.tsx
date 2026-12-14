import { useEffect, useState, type KeyboardEvent, type ReactNode } from 'react'
import {
  editarCliente,
  ErrorClienteInexistente,
  obtenerCliente,
  type Catalogos,
  type ClienteDetalle,
  type Opcion,
} from '../api/clientes'
import { ErrorSinSesion } from '../api/sesion'
import { describirAccion, formatearFecha } from '../lib/formato'
import { enlaceWhatsApp, formatearTelefono, separarTelefono } from '../lib/telefono'
import { aSolicitud } from './acciones'
import { DialogoPortal } from './DialogoPortal'
import { EliminarClienteDialogo } from './EliminarClienteDialogo'
import { FormularioCliente } from './FormularioCliente'
import { HistorialCliente } from './HistorialCliente'
import { AvisoNuevo } from './NuevoDesdeWeb'

export type ModoFicha = 'ver' | 'editar'

const SOLAPAS = [
  { id: 'principal', titulo: 'Principal' },
  { id: 'historial', titulo: 'Historial' },
] as const

type Solapa = (typeof SOLAPAS)[number]['id']

interface Props {
  id: string
  modoInicial: ModoFicha
  catalogos: Catalogos
  onCerrar: () => void
  onGuardado: (nombre: string) => void
  onEliminado: (nombre: string) => void
  onRevisado: () => void
  onVerExistente: (id: string) => void
  onSesionVencida: () => void
}

// Ficha del cliente: detalle en solo lectura, edición (HU-05) e historial (HU-10).
export function FichaClienteDialogo({
  id,
  modoInicial,
  catalogos,
  onCerrar,
  onGuardado,
  onEliminado,
  onRevisado,
  onVerExistente,
  onSesionVencida,
}: Props) {
  const [modo, setModo] = useState(modoInicial)
  const [solapa, setSolapa] = useState<Solapa>('principal')
  const [eliminando, setEliminando] = useState(false)
  const [cliente, setCliente] = useState<ClienteDetalle>()
  const [error, setError] = useState<'red' | 'inexistente'>()
  const [intento, setIntento] = useState(0)

  useEffect(() => {
    let vigente = true
    obtenerCliente(id)
      .then((datos) => {
        if (vigente) setCliente(datos)
      })
      .catch((causa: unknown) => {
        if (!vigente) return
        if (causa instanceof ErrorSinSesion) onSesionVencida()
        else setError(causa instanceof ErrorClienteInexistente ? 'inexistente' : 'red')
      })
    return () => {
      vigente = false
    }
  }, [id, intento, onSesionVencida])

  function recargar() {
    setCliente(undefined)
    setError(undefined)
    setIntento((n) => n + 1)
  }

  // Con las flechas se pasa de una solapa a la otra.
  function moverSolapa(e: KeyboardEvent) {
    if (e.key !== 'ArrowLeft' && e.key !== 'ArrowRight') return
    const otra = solapa === 'principal' ? 'historial' : 'principal'
    setSolapa(otra)
    document.getElementById(`solapa-${otra}`)?.focus()
  }

  return (
    <DialogoPortal titulo={cliente?.nombre ?? 'Ficha del cliente'} onCerrar={onCerrar}>
      <div className="solapas" role="tablist" onKeyDown={moverSolapa}>
        {SOLAPAS.map(({ id: clave, titulo }) => (
          <button
            key={clave}
            type="button"
            role="tab"
            id={`solapa-${clave}`}
            aria-selected={solapa === clave}
            aria-controls={`panel-${clave}`}
            tabIndex={solapa === clave ? 0 : -1}
            disabled={!cliente}
            onClick={() => setSolapa(clave)}
          >
            {titulo}
          </button>
        ))}
      </div>

      {!cliente && (
        <>
          <p className="dialogo-cargando" role={error ? 'alert' : 'status'}>
            {error === 'red' && 'No pudimos cargar la ficha. Revisá tu conexión.'}
            {error === 'inexistente' && 'Este cliente ya no existe.'}
            {!error && 'Cargando…'}
          </p>
          <div className="dialogo-pie dialogo-botones">
            <button type="button" className="boton-portal secundario" onClick={onCerrar}>
              Cerrar
            </button>
            {error === 'red' && (
              <button type="button" className="boton-portal" onClick={recargar}>
                Reintentar
              </button>
            )}
          </div>
        </>
      )}

      {cliente && (
        // Sigue montada al pasar al historial, para no perder lo que se esté editando.
        <div
          className="solapa-panel"
          role="tabpanel"
          id="panel-principal"
          aria-labelledby="solapa-principal"
          hidden={solapa !== 'principal'}
        >
          {modo === 'ver' && (
            <>
              <div className="dialogo-cuerpo">
                {cliente.nuevoDesdeWeb && (
                  <AvisoNuevo
                    id={id}
                    onSesionVencida={onSesionVencida}
                    onRevisado={() => {
                      // La ficha sigue abierta; la grilla se actualiza detrás.
                      setCliente({ ...cliente, nuevoDesdeWeb: false })
                      onRevisado()
                    }}
                  />
                )}
                <Detalle cliente={cliente} />
              </div>
              <div className="dialogo-pie dialogo-botones">
                <button type="button" className="boton-portal secundario" onClick={onCerrar}>
                  Cerrar
                </button>
                <button type="button" className="boton-portal" onClick={() => setModo('editar')}>
                  Editar
                </button>
              </div>
            </>
          )}

          {modo === 'editar' && (
            <FormularioCliente
              inicial={aFormulario(cliente)}
              catalogos={{
                planes: conActual(catalogos.planes, cliente.plan),
                fenotipos: conActual(catalogos.fenotipos, cliente.fenotipo),
                objetivos: conActual(catalogos.objetivos, cliente.objetivo),
              }}
              onCancelar={onCerrar}
              onVerExistente={onVerExistente}
              onRecargar={recargar}
              onEliminar={() => setEliminando(true)}
              onSesionVencida={onSesionVencida}
              seguimiento={{
                pago: { recibido: cliente.pagoRecibido, fecha: cliente.fechaPago ?? '' },
                estadoId: cliente.estadoId,
                estados: catalogos.estados,
                transiciones: catalogos.transiciones,
                ultimaAccion: cliente.ultimaAccion,
                programada: cliente.proximaAccion,
                acciones: catalogos.acciones,
              }}
              onEnviar={async (datos, { pago, acciones, ...opciones }) => {
                await editarCliente(id, {
                  ...datos,
                  ...opciones,
                  pagoRecibido: pago.recibido,
                  fechaPago: pago.fecha || null,
                  ...aSolicitud(acciones, cliente.proximaAccion),
                  version: cliente.version,
                })
                onGuardado(datos.nombre)
              }}
            />
          )}
        </div>
      )}

      {cliente && solapa === 'historial' && (
        <div
          className="solapa-panel"
          role="tabpanel"
          id="panel-historial"
          aria-labelledby="solapa-historial"
        >
          <div className="dialogo-cuerpo">
            <HistorialCliente id={id} onSesionVencida={onSesionVencida} />
          </div>
          <div className="dialogo-pie dialogo-botones">
            {modo === 'ver' ? (
              <button type="button" className="boton-portal secundario" onClick={onCerrar}>
                Cerrar
              </button>
            ) : (
              <button
                type="button"
                className="boton-portal secundario"
                onClick={() => setSolapa('principal')}
              >
                Volver a la edición
              </button>
            )}
          </div>
        </div>
      )}

      {cliente && eliminando && (
        <EliminarClienteDialogo
          id={id}
          nombre={cliente.nombre}
          onCancelar={() => setEliminando(false)}
          onEliminado={() => onEliminado(cliente.nombre)}
          onSesionVencida={onSesionVencida}
        />
      )}
    </DialogoPortal>
  )
}

function Detalle({ cliente: c }: { cliente: ClienteDetalle }) {
  return (
    <dl className="ficha datos-grilla">
      <Dato nombre="Correo electrónico">{c.email}</Dato>
      <Dato nombre="WhatsApp / Teléfono">
        <a href={enlaceWhatsApp(c.telefono)} target="_blank" rel="noopener noreferrer">
          {formatearTelefono(c.telefono)}
        </a>
      </Dato>
      <Dato nombre="Fenotipo EFCA">{c.fenotipo?.descripcion ?? 'Sin evaluar'}</Dato>
      <Dato nombre="Plan">{c.plan?.descripcion ?? 'Sin definir'}</Dato>
      <Dato nombre="Estado">
        {c.estado} ({c.estadoVisible.toLowerCase()})
      </Dato>
      <Dato nombre="Pago recibido">
        {c.pagoRecibido ? `Sí${c.fechaPago ? `, el ${formatearFecha(c.fechaPago)}` : ''}` : 'No'}
      </Dato>
      <Dato nombre="Fecha de inscripción">{formatearFecha(c.fechaInscripcion)}</Dato>
      <Dato nombre="Fecha de nacimiento">
        {c.fechaNacimiento ? formatearFecha(c.fechaNacimiento) : 'Sin dato'}
      </Dato>
      <Dato nombre="Objetivo principal">{c.objetivo?.descripcion ?? 'Sin definir'}</Dato>
      <Dato nombre="Última acción">
        {c.ultimaAccion ? describirAccion(c.ultimaAccion) : 'Sin registrar'}
      </Dato>
      <Dato nombre="Próxima acción">
        {c.proximaAccion ? describirAccion(c.proximaAccion) : 'Sin programar'}
      </Dato>
      <Dato nombre="Origen">{c.origen === 'test_efca' ? 'Test EFCA' : 'Carga manual'}</Dato>
      <Dato nombre="Notas / Observaciones" completo>
        {c.observacion ?? 'Sin notas'}
      </Dato>
    </dl>
  )
}

function Dato({ nombre, completo, children }: { nombre: string; completo?: boolean; children: ReactNode }) {
  return (
    <div className={completo ? 'completo' : undefined}>
      <dt>{nombre}</dt>
      <dd>{children}</dd>
    </div>
  )
}

function aFormulario(c: ClienteDetalle) {
  return {
    nombre: c.nombre,
    email: c.email,
    ...separarTelefono(c.telefono),
    fenotipoId: String(c.fenotipo?.id ?? ''),
    planId: String(c.plan?.id ?? ''),
    fechaInscripcion: c.fechaInscripcion,
    fechaNacimiento: c.fechaNacimiento ?? '',
    objetivoId: String(c.objetivo?.id ?? ''),
    observacion: c.observacion ?? '',
  }
}

// Si el cliente tiene una opción dada de baja del catálogo, igual se muestra.
function conActual(lista: Opcion[], actual: Opcion | null): Opcion[] {
  return actual && !lista.some((o) => o.id === actual.id) ? [...lista, actual] : lista
}
