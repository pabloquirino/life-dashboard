import vue from '@vitejs/plugin-vue'
import { quasar, transformAssetUrls } from '@quasar/vite-plugin'
import tailwindcss from '@tailwindcss/vite'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [
    vue({ template: { transformAssetUrls } }),
    quasar(),
    tailwindcss(),
  ],
  server: {
    // Só acessível no próprio computador.
    host: '127.0.0.1',
    port: 5173,
    // Repassa /api/* para a API .NET, removendo o prefixo: /api/health -> /health.
    // Assim o navegador vê front e API no mesmo endereço e não precisa de CORS.
    proxy: {
      '/api': {
        target: 'http://localhost:5265',
        rewrite: (path) => path.replace(/^\/api/, ''),
      },
    },
  },
})
