// Botón "Ingresar con Google" (Google Identity Services).

interface GoogleIdentity {
  initialize(opciones: {
    client_id: string
    callback: (respuesta: { credential: string }) => void
  }): void
  renderButton(contenedor: HTMLElement, opciones: Record<string, string | number>): void
}

declare global {
  interface Window {
    google?: { accounts: { id: GoogleIdentity } }
  }
}

let carga: Promise<GoogleIdentity> | null = null

export function cargarGoogle(): Promise<GoogleIdentity> {
  carga ??= new Promise<GoogleIdentity>((resolver, rechazar) => {
    const script = document.createElement('script')
    script.src = 'https://accounts.google.com/gsi/client'
    script.async = true
    script.onload = () => {
      if (window.google) {
        resolver(window.google.accounts.id)
      } else {
        rechazar(new Error('Google no respondió.'))
      }
    }
    script.onerror = () => {
      script.remove()
      rechazar(new Error('No se pudo cargar el ingreso con Google.'))
    }
    document.head.append(script)
  }).catch((error: unknown) => {
    carga = null // Permite reintentar.
    throw error
  })
  return carga
}
