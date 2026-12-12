const apiBase = (import.meta.env?.VITE_API_URL ?? '').replace(/\/$/, '')
const sessionKey = 'mehwar-has-session'
let session = null
let refreshRequest = null

async function request(path, { method = 'GET', body, token, signal, credentials = 'include' } = {}) {
  const headers = { Accept: 'application/json' }
  if (body !== undefined) headers['Content-Type'] = 'application/json'
  if (token) headers.Authorization = `Bearer ${token}`

  let response
  try {
    response = await fetch(`${apiBase}${path}`, {
      method, headers, signal, credentials,
      body: body === undefined ? undefined : JSON.stringify(body),
    })
  } catch (error) {
    if (error.name === 'AbortError') throw error
    throw new Error('تعذّر الاتصال بالسيرفر. جرّب مرة تانية.')
  }

  if (response.status === 204) return null
  const isJson = (response.headers.get('content-type') ?? '').includes('json')
  const data = isJson ? await response.json() : null
  if (!response.ok || !isJson) {
    const validation = Object.values(data?.errors ?? {}).flat()[0]
    const error = new Error(data?.message || validation || 'تعذّر إكمال الطلب. جرّب مرة تانية.')
    error.status = response.status
    throw error
  }
  return data
}

function saveSession({ accessToken, accessTokenExpiresAt, userId, fullName, role }) {
  session = { accessToken, accessTokenExpiresAt, user: { userId, fullName, role } }
  localStorage.setItem(sessionKey, '1')
  return session.user
}

function endSession() {
  session = null
  localStorage.removeItem(sessionKey)
}

export async function login(fields) {
  return saveSession(await request('/api/auth/login', { method: 'POST', body: fields }))
}

export async function register(role, fields) {
  return saveSession(await request(`/api/auth/register/${role}`, { method: 'POST', body: fields }))
}

async function refreshSession() {
  if (!refreshRequest) {
    refreshRequest = request('/api/auth/refresh', { method: 'POST' })
      .then(saveSession)
      .catch((error) => {
        if (error.status === 401 || error.status === 403) {
          endSession()
          if (window.location.pathname !== '/login') window.location.replace('/login?session=expired')
        }
        throw error
      })
      .finally(() => { refreshRequest = null })
  }
  return refreshRequest
}

export async function restoreSession() {
  if (session) return session.user
  if (localStorage.getItem(sessionKey)) return refreshSession()
  return null
}

export async function authenticatedRequest(path, options = {}) {
  if (!session || Date.parse(session.accessTokenExpiresAt) <= Date.now()) await refreshSession()
  const token = session.accessToken
  try {
    return await request(path, { ...options, token })
  } catch (error) {
    if (error.status !== 401) throw error
    if (session?.accessToken === token) await refreshSession()
    return request(path, { ...options, token: session?.accessToken })
  }
}

export async function logout() {
  await authenticatedRequest('/api/auth/logout', { method: 'POST' })
  endSession()
}

export function getOptions(endpoint, idField, signal) {
  return request(`/api/v1/${endpoint}`, { signal }).then((items) =>
    items.map((item) => ({ id: item[idField], name: item.name })),
  )
}

export function getFeaturedHousing(signal, take = 8) {
  return request(`/api/v1/housing/featured?take=${take}`, { signal, credentials: 'omit' })
}

export function getFeaturedServices(categoryId, signal) {
  const query = new URLSearchParams({ take: '8' })
  if (categoryId !== null) query.set('categoryId', categoryId)
  return request(`/api/services/featured?${query}`, { signal, credentials: 'omit' })
}

export function getFeaturedServiceCategories(signal) {
  return request('/api/services/categories', { signal, credentials: 'omit' })
}
