import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    // En desarrollo, las llamadas a /api van a la API de .NET (perfil "http").
    proxy: {
      '/api': 'http://localhost:5165',
    },
  },
})
