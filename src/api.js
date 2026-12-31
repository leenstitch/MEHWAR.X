const apiBase = (import.meta.env?.VITE_API_URL ?? '').replace(/\/$/, '')
const sessionKey = 'mehwar-has-session'
let session = null
let refreshRequest = null

// Ids can come from the page URL, so never let them change the API route (e.g. "../auth/logout").
export function safeId(id) {
  const value = String(id ?? '')
  if (!/^[A-Za-z0-9-]{1,64}$/.test(value)) throw new Error('رابط الإعلان غير صالح.')
  return value
}

async function request(path, { method = 'GET', body, token, signal, credentials = 'include' } = {}) {
  const headers = { Accept: 'application/json' }
  const multipart = body instanceof FormData
  if (body !== undefined && !multipart) headers['Content-Type'] = 'application/json'
  if (token) headers.Authorization = `Bearer ${token}`

  let response
  try {
    response = await fetch(`${apiBase}${path}`, {
      method, headers, signal, credentials,
      body: body === undefined || multipart ? body : JSON.stringify(body),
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
    const fallback = {
      400: 'السيرفر رفض البيانات المرسلة. راجع الحقول المطلوبة.',
      401: 'جلسة الدخول غير صالحة. سجّل دخولك من جديد.',
      403: 'حسابك ما عنده صلاحية لهالعملية.',
      404: 'العنصر أو مسار الطلب مش موجود على السيرفر.',
      409: 'حالة الإعلان تغيّرت. افتح النموذج من جديد.',
    }[response.status] ?? (response.ok ? 'السيرفر رجّع رد غير متوقع.' : `السيرفر ما قدر يكمل الطلب (رمز ${response.status}).`)
    const detail = typeof data === 'string' ? data : data?.detail || data?.title
    // Server errors may carry internal details (stack traces, SQL): show the generic text only.
    const error = new Error(response.status >= 500 ? fallback : data?.message || validation || detail || fallback)
    error.status = response.status
    error.validation = data?.errors
    error.traceId = data?.traceId || response.headers.get('x-request-id')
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
  if (!session?.accessToken || !(Date.parse(session.accessTokenExpiresAt) > Date.now())) await refreshSession()
  if (options.signal?.aborted) throw new DOMException('Aborted', 'AbortError')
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

function housingRequest(path, signal) {
  if (session || localStorage.getItem(sessionKey)) return authenticatedRequest(path, { signal })
  return request(path, { signal, credentials: 'omit' })
}

export function getFeaturedHousing(signal, take = 8) {
  return housingRequest(`/api/v1/housing/featured?take=${take}`, signal)
}

const sharedHousing = '/api/v1/shared-housing'

export function getRoommates(page, mine, signal) {
  const path = `${sharedHousing}${mine ? '/mine' : ''}?page=${page}&pageSize=12`
  return mine || session ? authenticatedRequest(path, { signal }) : request(path, { signal })
}

export function getRoommate(id, signal) {
  const path = `${sharedHousing}/${encodeURIComponent(id)}`
  return session ? authenticatedRequest(path, { signal }) : request(path, { signal })
}

export async function getRoommateDraft(signal) {
  try {
    return await authenticatedRequest(`${sharedHousing}/draft`, { signal })
  } catch (error) {
    if (error.status === 404) return null
    throw error
  }
}

export function saveRoommateDraft(body) {
  return authenticatedRequest(`${sharedHousing}/draft`, { method: 'PUT', body })
}

export function publishRoommate() {
  return authenticatedRequest(`${sharedHousing}/draft/publish`, { method: 'POST' })
}

export function editRoommate(id, body) {
  return authenticatedRequest(`${sharedHousing}/${id}`, { method: 'PUT', body })
}

export function hideRoommate(id, value) {
  return authenticatedRequest(`${sharedHousing}/${id}/hidden`, { method: 'PATCH', body: { value } })
}

export function includedHousingAmenities(item) {
  return [
    [item.includesBills, 'فواتير'], [item.includesInternet, 'إنترنت'],
    [item.includesWater, 'مي'], [item.includesHeating, 'تدفئة'],
  ].filter(([included]) => included).map(([, name]) => name)
}

export async function getHousingCatalog(signal) {
  const getPage = (page) => {
    const path = `/api/v1/housing?page=${page}&pageSize=50`
    return housingRequest(path, signal)
  }
  const first = await getPage(1)
  const items = [...first.items]
  for (let page = 2; page <= first.totalPages; page++) {
    items.push(...(await getPage(page)).items)
  }
  return items.map((item) => ({
    ...item, amenities: includedHousingAmenities(item),
  }))
}

export async function getHousingDetails(id, signal) {
  const path = `/api/v1/housing/${safeId(id)}`
  return housingRequest(path, signal)
}

export async function getMyHousing(signal) {
  const items = await authenticatedRequest('/api/v1/housing/mine', { signal })
  return items.map((item) => ({ ...item, amenities: includedHousingAmenities(item) }))
}

export async function setHousingVisibility(id, isVisible) {
  return authenticatedRequest(`/api/v1/housing/${safeId(id)}/visibility`, { method: 'PATCH', body: { isVisible } })
}

export async function setRoomAvailability(id, roomId, availableSpots, isReservedAsWhole) {
  return authenticatedRequest(`/api/v1/housing/${safeId(id)}/rooms/${safeId(roomId)}/availability`, {
    method: 'PUT', body: { availableSpots, isReservedAsWhole },
  })
}

export function housingAvailability(item) {
  if (!item.availableSpots) return 'مكتمل'
  const date = item.availableFrom?.slice(0, 10)
  return date && date > new Date().toISOString().slice(0, 10) ? `متاح من ${date}` : 'متاح هلأ'
}

export function housingWhatsAppNumber(phone) {
  const digits = phone?.replace(/\D/g, '') ?? ''
  return /^0?5\d{8}$/.test(digits) ? `970${digits.replace(/^0/, '')}` : digits.replace(/^00/, '')
}

export function getFeaturedServices(categoryId, signal) {
  const query = new URLSearchParams({ take: '8' })
  if (categoryId !== null) query.set('categoryId', categoryId)
  return request(`/api/services/featured?${query}`, { signal, credentials: 'omit' })
}

export function getFeaturedServiceCategories(signal) {
  return request('/api/services/categories', { signal, credentials: 'omit' })
}
