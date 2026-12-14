import { lazy, Suspense, useLayoutEffect } from 'react'
import { Outlet, Route, Routes, useLocation, useNavigationType } from 'react-router-dom'
import { Encabezado } from './components/Encabezado'
import { LandingPage } from './pages/LandingPage'
import { PendientePage } from './pages/PendientePage'

// Se descargan al entrar a cada una, para que la landing cargue liviana.
const ClientesPage = lazy(() =>
  import('./portal/ClientesPage').then((m) => ({ default: m.ClientesPage })),
)
const ElegirPlanPage = lazy(() =>
  import('./pages/ElegirPlanPage').then((m) => ({ default: m.ElegirPlanPage })),
)
const IngresoPage = lazy(() =>
  import('./portal/IngresoPage').then((m) => ({ default: m.IngresoPage })),
)
const PortalLayout = lazy(() =>
  import('./portal/PortalLayout').then((m) => ({ default: m.PortalLayout })),
)
const ResultadoPage = lazy(() =>
  import('./pages/ResultadoPage').then((m) => ({ default: m.ResultadoPage })),
)
const TestEfcaPage = lazy(() =>
  import('./pages/TestEfcaPage').then((m) => ({ default: m.TestEfcaPage })),
)

function SitioPublico() {
  return (
    <>
      <Encabezado />
      <Suspense fallback={<Cargando />}>
        <Outlet />
      </Suspense>
    </>
  )
}

function Cargando() {
  return (
    <p className="pagina-mensaje" role="status">
      Cargando…
    </p>
  )
}

// Al entrar a otra pantalla se empieza desde arriba; con "atrás" decide el navegador.
function useEmpezarArriba() {
  const { pathname } = useLocation()
  const tipo = useNavigationType()

  useLayoutEffect(() => {
    if (tipo !== 'POP') window.scrollTo({ top: 0, behavior: 'instant' })
  }, [pathname, tipo])
}

function App() {
  useEmpezarArriba()

  return (
    <Suspense fallback={<Cargando />}>
      <Routes>
        <Route path="/" element={<LandingPage />} />

        <Route path="/ingreso" element={<IngresoPage />} />
        <Route path="/portal" element={<PortalLayout />}>
          <Route index element={<ClientesPage />} />
        </Route>

        <Route element={<SitioPublico />}>
          <Route path="/test" element={<TestEfcaPage />} />
          <Route path="/resultado/:token" element={<ResultadoPage />} />
          <Route path="/elegir-plan/:token" element={<ElegirPlanPage />} />
          <Route
            path="/elegir-plan"
            element={
              <PendientePage
                titulo="Elección de plan"
                texto="Esta pantalla se construye en la próxima etapa."
              />
            }
          />
          <Route
            path="*"
            element={
              <PendientePage titulo="Página no encontrada" texto="La dirección no existe." />
            }
          />
        </Route>
      </Routes>
    </Suspense>
  )
}

export default App
