import { useEffect, useRef, useState } from 'react'
import ProjectCard from '../components/ProjectCard.jsx'
import ProjectForm from '../components/ProjectForm.jsx'
import { createProject, getProjects } from '../projectService.js'
import TasksPage from '../../tasks/pages/TasksPage.jsx'

function ProjectsPage({ onLogout }) {
  const [projects, setProjects] = useState([])
  const [selectedProject, setSelectedProject] = useState(null)
  const [isCreateModalOpen, setIsCreateModalOpen] = useState(false)
  const dialogRef = useRef(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  useEffect(() => {
    let active = true

    getProjects()
      .then((data) => {
        if (active) setProjects(data)
      })
      .catch((requestError) => {
        if (active) setError(requestError.message)
      })
      .finally(() => {
        if (active) setLoading(false)
      })

    return () => {
      active = false
    }
  }, [])

  useEffect(() => {
    if (isCreateModalOpen && !dialogRef.current?.open) {
      dialogRef.current?.showModal()
    }
  }, [isCreateModalOpen])

  async function handleCreateProject(project) {
    setError('')
    try {
      const createdProject = await createProject(project)
      setProjects((current) => [...current, createdProject])
      setIsCreateModalOpen(false)
      return true
    } catch (requestError) {
      setError(requestError.message)
      return false
    }
  }

  function handleTaskCountChange(projectId, change) {
    setProjects((current) =>
      current.map((project) =>
        project.id === projectId
          ? { ...project, taskCount: project.taskCount + change }
          : project,
      ),
    )
  }

  if (selectedProject) {
    return (
      <TasksPage
        project={selectedProject}
        onBack={() => setSelectedProject(null)}
        onTaskCountChange={handleTaskCountChange}
        onLogout={onLogout}
      />
    )
  }

  return (
    <main className="dashboard">
      <header className="page-header">
        <div>
          <p className="eyebrow">WORKSPACE</p>
          <h1>Projects</h1>
          <p className="subtitle">Organize work and keep every task moving.</p>
        </div>
        <div className="header-actions">
          {!loading && projects.length > 0 && (
            <button
              className="primary-button header-button"
              type="button"
              onClick={() => setIsCreateModalOpen(true)}
            >
              New project
            </button>
          )}
          <button
            className="secondary-button"
            type="button"
            onClick={onLogout}
          >
            Sign out
          </button>
        </div>
      </header>

      {error && <div className="error-banner">{error}</div>}
      {loading && <p className="notice">Loading projects...</p>}

      {!loading && projects.length === 0 && (
        <section className="empty-project-screen">
          <div className="empty-project-card">
            <span className="empty-icon">+</span>
            <h2>Create your first project</h2>
            <p className="muted">
              Start with a project, then add tasks and track their progress.
            </p>
            <ProjectForm onCreate={handleCreateProject} />
          </div>
        </section>
      )}

      {!loading && projects.length > 0 && (
        <section className="projects-overview">
          <div className="section-heading">
            <h2>Your projects</h2>
            <p className="muted">Select a project to view its tasks.</p>
          </div>
          <div className="project-cards">
            {projects.map((project) => (
              <ProjectCard
                key={project.id}
                project={project}
                onSelect={setSelectedProject}
              />
            ))}
          </div>
        </section>
      )}

      {!loading && projects.length > 0 && (
        <footer className="page-footer">
          <span>Mini Project &amp; Task Management System</span>
          <span>{projects.length} projects</span>
        </footer>
      )}

      {!loading && projects.length > 0 && isCreateModalOpen && (
        <dialog
          ref={dialogRef}
          className="project-modal"
          aria-labelledby="new-project-title"
          onCancel={(event) => {
            event.preventDefault()
            setIsCreateModalOpen(false)
          }}
          onClick={(event) => {
            if (event.target === event.currentTarget) {
              setIsCreateModalOpen(false)
            }
          }}
        >
          <div className="modal-heading">
            <div>
              <h2 id="new-project-title">New project</h2>
              <p className="muted">Add a project to your workspace.</p>
            </div>
            <button
              className="modal-close"
              type="button"
              aria-label="Close dialog"
              onClick={() => setIsCreateModalOpen(false)}
            >
              ×
            </button>
          </div>
          <ProjectForm
            onCreate={handleCreateProject}
            onCancel={() => setIsCreateModalOpen(false)}
          />
        </dialog>
      )}
    </main>
  )
}

export default ProjectsPage
