import { defineConfig, loadEnv } from 'vite'
import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'

// Added to the production build only: the dev server needs inline scripts for hot reload.
function contentSecurityPolicy(apiUrl) {
  const api = apiUrl ? ` ${new URL(apiUrl).origin}` : ''
  const policy = [
    "default-src 'self'",
    "script-src 'self'",
    "style-src 'self' https://fonts.googleapis.com",
    "font-src 'self' data: https://fonts.gstatic.com",
    "img-src 'self' data: blob: https:",
    `connect-src 'self'${api}`,
    "object-src 'none'",
    "base-uri 'none'",
    "form-action 'self'",
  ].join('; ')
  return {
    name: 'mehwar-csp',
    apply: 'build',
    transformIndexHtml: () => [
      { tag: 'meta', attrs: { 'http-equiv': 'Content-Security-Policy', content: policy }, injectTo: 'head-prepend' },
    ],
  }
}

export default defineConfig(({ mode, command }) => {
  const { API_PROXY_TARGET, HOME_API_PROXY_TARGET, VITE_API_URL } = loadEnv(mode, process.cwd(), '')

  const homeTarget = HOME_API_PROXY_TARGET || API_PROXY_TARGET || 'https://mehwarx.runasp.net'
  const homeProxy = { target: homeTarget, changeOrigin: true }

  // Passwords and tokens must never leave over plain HTTP.
  if (command === 'build' && /^http:\/\/(?!localhost|127\.0\.0\.1)/i.test(VITE_API_URL ?? '')) {
    throw new Error('VITE_API_URL must use https:// in production builds.')
  }

  return {
    plugins: [react(), tailwindcss(), contentSecurityPolicy(VITE_API_URL)],
    build: { sourcemap: false },
    server: {
      proxy: VITE_API_URL ? undefined : {
        '/api/v1/housing/featured': homeProxy,
        '/api/services/featured': homeProxy,
        '/api/services/categories': homeProxy,
        '/api': { target: API_PROXY_TARGET || homeTarget, changeOrigin: true },
      },
    },
  }
})
