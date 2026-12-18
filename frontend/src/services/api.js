export async function request(path, options = {}) {
  const token = localStorage.getItem('accessToken')
  const response = await fetch(path, {
    ...options,
    headers: {
      ...(options.body ? { 'Content-Type': 'application/json' } : {}),
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...options.headers,
    },
  })

  if (response.status === 204) {
    return null
  }

  const text = await response.text()
  let data
  try {
    data = text ? JSON.parse(text) : null
  } catch {
    data = { message: text }
  }

  if (response.status === 401 && token) {
    localStorage.removeItem('accessToken')
    window.dispatchEvent(new Event('auth:expired'))
  }

  if (!response.ok) {
    throw new Error(data?.message || data?.title || 'The request failed.')
  }

  return data
}
