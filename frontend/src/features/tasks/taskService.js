import { request } from '../../services/api.js'

export function getTasks({ projectId, status }) {
  const params = new URLSearchParams({ projectId, pageSize: '100' })
  if (status && status !== 'All') {
    params.set('status', status)
  }

  return request(`/api/tasks?${params}`)
}

export function createTask(task) {
  return request('/api/tasks', {
    method: 'POST',
    body: JSON.stringify(task),
  })
}

export function updateTask(id, task) {
  return request(`/api/tasks/${id}`, {
    method: 'PUT',
    body: JSON.stringify(task),
  })
}

export function deleteTask(id) {
  return request(`/api/tasks/${id}`, { method: 'DELETE' })
}
