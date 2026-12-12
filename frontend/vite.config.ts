import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    // Lo pide Google para su botón de ingreso cuando la página es http://localhost.
    headers: { 'Referrer-Policy': 'no-referrer-when-downgrade' },
    // En desarrollo, las llamadas a /api van a la API de .NET (perfil "http").
    proxy: {
      '/api': 'http://localhost:5165',
    },
  },
})
