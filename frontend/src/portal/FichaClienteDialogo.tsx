import { useEffect, useState, type ReactNode } from 'react'
import {
  editarCliente,
  ErrorClienteInexistente,
  obtenerCliente,
  type Catalogos,
  type ClienteDetalle,
  type Opcion,
} from '../api/clientes'
import { ErrorSinSesion } from '../api/sesion'
import { formatearFecha } from '../lib/formato'
import { enlaceWhatsApp, formatearTelefono, separarTelefono } from '../lib/telefono'
import { DialogoPortal } from './DialogoPortal'
import { FormularioCliente } from './FormularioCliente'

export type ModoFicha = 'ver' | 'editar'

interface Props {
  id: string
  modoInicial: ModoFicha
  catalogos: Catalogos
  onCerrar: () => void
  onGuardado: (nombre: string) => void
  onVerExistente: (id: string) => void
  onSesionVencida: () => void
}

// Ficha del cliente: detalle en solo lectura y edición (HU-05).
export function FichaClienteDialogo({
  id,
  modoInicial,
  catalogos,
  onCerrar,
  onGuardado,
  onVerExistente,
  onSesionVencida,
}: Props) {
  const [modo, setModo] = useState(modoInicial)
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

  return (
    <DialogoPortal titulo={cliente?.nombre ?? 'Ficha del cliente'} onCerrar={onCerrar}>
      {/* La solapa Historial se habilita con HU-10. */}
      <div className="solapas" role="tablist">
        <button type="button" role="tab" id="solapa-principal" aria-selected aria-controls="panel-principal">
          Principal
        </button>
        <button type="button" role="tab" aria-selected={false} disabled>
          Historial
        </button>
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

      {cliente && modo === 'ver' && (
        <>
          <div
            className="dialogo-cuerpo"
            role="tabpanel"
            id="panel-principal"
            aria-labelledby="solapa-principal"
          >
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

      {cliente && modo === 'editar' && (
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
          onSesionVencida={onSesionVencida}
          seguimiento={{
            pago: { recibido: cliente.pagoRecibido, fecha: cliente.fechaPago ?? '' },
            estadoId: cliente.estadoId,
            estados: catalogos.estados,
            transiciones: catalogos.transiciones,
            proxima: {
              accionId: String(cliente.proximaAccion?.id ?? ''),
              fecha: cliente.proximaAccion?.fecha ?? '',
            },
            acciones: conActual(catalogos.acciones, cliente.proximaAccion),
          }}
          onEnviar={async (datos, { pago, proxima, ...opciones }) => {
            await editarCliente(id, {
              ...datos,
              ...opciones,
              pagoRecibido: pago.recibido,
              fechaPago: pago.fecha || null,
              proximaAccionId: proxima.accionId ? Number(proxima.accionId) : null,
              fechaProgramada: proxima.fecha || null,
              version: cliente.version,
            })
            onGuardado(datos.nombre)
          }}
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
      <Dato nombre="Próxima acción">
        {c.proximaAccion
          ? `${c.proximaAccion.descripcion}${c.proximaAccion.fecha ? `, el ${formatearFecha(c.proximaAccion.fecha)}` : ''}`
          : 'Sin programar'}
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
