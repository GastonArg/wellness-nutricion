import { useState } from 'react'
import { crearCliente, type Catalogos } from '../api/clientes'
import { fechaDeHoy } from '../lib/validaciones'
import { Campo, Opciones } from '../components/Campo'
import { DialogoPortal } from './DialogoPortal'
import { FormularioCliente } from './FormularioCliente'

interface Props {
  catalogos: Catalogos
  onCerrar: () => void
  onGuardado: (nombre: string) => void
  onVerExistente: (id: string) => void
  onSesionVencida: () => void
}

// "+ Agregar persona" (HU-04).
export function AltaClienteDialogo({ catalogos, onCerrar, onGuardado, ...acciones }: Props) {
  const [estadoId, setEstadoId] = useState(String(catalogos.estados[0]?.id ?? ''))
  const [inicial] = useState(() => ({
    nombre: '',
    email: '',
    codigoArea: '',
    numeroTelefono: '',
    fenotipoId: '',
    planId: '',
    fechaInscripcion: fechaDeHoy(),
    fechaNacimiento: '',
    objetivoId: '',
    observacion: '',
  }))

  return (
    <DialogoPortal titulo="Agregar persona" onCerrar={onCerrar}>
      <FormularioCliente
        {...acciones}
        inicial={inicial}
        catalogos={catalogos}
        campoEstado={
          <Campo id="estadoId" etiqueta="Estado inicial">
            <select id="estadoId" value={estadoId} onChange={(e) => setEstadoId(e.target.value)}>
              <Opciones lista={catalogos.estados} />
            </select>
          </Campo>
        }
        onCancelar={onCerrar}
        onEnviar={async (datos) => {
          await crearCliente({ ...datos, estadoId: Number(estadoId) })
          onGuardado(datos.nombre)
        }}
      />
    </DialogoPortal>
  )
}
