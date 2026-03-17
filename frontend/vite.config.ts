import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import { VitePWA } from 'vite-plugin-pwa'
import path from 'path'

export default defineConfig({
  plugins: [
    react(),
    VitePWA({
      registerType: 'autoUpdate',
      includeAssets: ['favicon.ico', 'apple-touch-icon.png', 'masked-icon.svg'],
      manifest: {
        name: 'Construction MRP',
        short_name: 'MRP',
        description: 'Material Requirements Planning for Indian Construction',
        theme_color: '#1e40af',
        background_color: '#0f172a',
        display: 'standalone',
        icons: [
          { src: 'pwa-192x192.png', sizes: '192x192', type: 'image/png' },
          { src: 'pwa-512x512.png', sizes: '512x512', type: 'image/png' }
        ]
      },
      workbox: {
        runtimeCaching: [
          {
            urlPattern: /\/api\/v1\/sync\/lookup-data/,
            handler: 'NetworkFirst',
            options: { cacheName: 'lookup-data', expiration: { maxAgeSeconds: 1800 } }
          },
          {
            urlPattern: /\/api\/v1\/projects/,
            handler: 'NetworkFirst',
            options: { cacheName: 'projects-cache', expiration: { maxAgeSeconds: 300 } }
          }
        ],
        globPatterns: ['**/*.{js,css,html,ico,png,svg}']
      }
    })
  ],
  resolve: {
    alias: {
      '@': path.resolve(__dirname, './src')
    }
  },
  server: {
    port: 5173,
    proxy: {
      '/api': { target: 'http://localhost:5049', changeOrigin: true },
      '/hubs': { target: 'http://localhost:5049', ws: true, changeOrigin: true }
    }
  }
})
