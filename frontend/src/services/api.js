export async function request(path, options = {}) {
  const response = await fetch(path, {
    ...options,
    credentials: 'include',
    headers: {
      ...(options.body ? { 'Content-Type': 'application/json' } : {}),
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

  if (response.status === 401 && path !== '/api/auth/login') {
    window.dispatchEvent(new Event('auth:expired'))
  }

  if (!response.ok) {
    throw new Error(data?.message || data?.title || 'The request failed.')
  }

  return data
}
