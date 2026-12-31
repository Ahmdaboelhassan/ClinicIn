import react, { reactCompilerPreset } from '@vitejs/plugin-react'
import babel from '@rolldown/plugin-babel'
import { defineConfig } from 'vite'
import tailwindcss from '@tailwindcss/vite'

// The backend (ClinicIn.HttpApi.Host) during development.
const backend = { target: 'https://localhost:44358', changeOrigin: true, secure: false }

// https://vite.dev/config/
export default defineConfig({
  server: {
    proxy: { '/api': backend, '/connect': backend },
  },
  plugins: [
    react(),
    tailwindcss(),
    babel({ presets: [reactCompilerPreset()] })
  ],
})
