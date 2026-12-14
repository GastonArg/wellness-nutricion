import { StrictMode } from 'react'
import { createRoot, hydrateRoot } from 'react-dom/client'
import { BrowserRouter } from 'react-router-dom'
import './index.css'
import App from './App.tsx'

const raiz = document.getElementById('root')!
const app = (
  <StrictMode>
    <BrowserRouter>
      <App />
    </BrowserRouter>
  </StrictMode>
)

// La landing ya viene escrita en el HTML (scripts/prerender.mjs): React la continúa.
if (raiz.hasChildNodes() && window.location.pathname === '/') {
  hydrateRoot(raiz, app)
} else {
  createRoot(raiz).render(app)
}
