import { request } from '../../services/api.js'

export function getProjects() {
  return request('/api/projects')
}

export function getProject(id) {
  return request(`/api/projects/${id}`)
}

export function createProject(project) {
  return request('/api/projects', {
    method: 'POST',
    body: JSON.stringify(project),
  })
}
