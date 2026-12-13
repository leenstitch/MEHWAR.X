import { defineConfig, loadEnv } from 'vite'
import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'

export default defineConfig(({ mode }) => {
  const { API_PROXY_TARGET, HOME_API_PROXY_TARGET, VITE_API_URL } = loadEnv(mode, process.cwd(), '')

  const homeTarget = HOME_API_PROXY_TARGET || API_PROXY_TARGET || 'http://mehwarx.runasp.net'
  const homeProxy = { target: homeTarget, changeOrigin: true }

  return {
    plugins: [react(), tailwindcss()],
    server: {
      proxy: VITE_API_URL ? undefined : {
        '/api/v1/housing/featured': homeProxy,
        '/api/services/featured': homeProxy,
        '/api/services/categories': homeProxy,
        '/api': { target: API_PROXY_TARGET || 'http://localhost:5150', changeOrigin: true },
      },
    },
  }
})
