import { Navigate, Outlet, Route, Routes } from 'react-router-dom'
import { Encabezado } from './components/Encabezado'
import { PendientePage } from './pages/PendientePage'
import { ResultadoPage } from './pages/ResultadoPage'
import { TestEfcaPage } from './pages/TestEfcaPage'
import { ClientesPage } from './portal/ClientesPage'
import { IngresoPage } from './portal/IngresoPage'
import { PortalLayout } from './portal/PortalLayout'

function SitioPublico() {
  return (
    <>
      <Encabezado />
      <Outlet />
    </>
  )
}

function App() {
  return (
    <Routes>
      <Route path="/ingreso" element={<IngresoPage />} />
      <Route path="/portal" element={<PortalLayout />}>
        <Route index element={<ClientesPage />} />
      </Route>

      <Route element={<SitioPublico />}>
        {/* La landing llega en la etapa 3; mientras tanto el inicio lleva al test. */}
        <Route path="/" element={<Navigate to="/test" replace />} />
        <Route path="/test" element={<TestEfcaPage />} />
        <Route path="/resultado/:token" element={<ResultadoPage />} />
        <Route
          path="/elegir-plan/:token"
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
  )
}

export default App
