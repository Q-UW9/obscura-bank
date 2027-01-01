import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  // NEW (E7, H1): the API serves the built client, so the build goes straight into its web root
  build: {
    outDir: '../server/Obscura.Api/wwwroot',
    // The folder is outside client/, so Vite empties it only when told to; old hashed files would pile up
    emptyOutDir: true,
    // Never turn small files into data: URLs - the CSP (img-src 'self') blocks those
    assetsInlineLimit: 0,
  },
  server: {
    proxy: {
      '/api': 'http://localhost:5203',
    },
  },
})
