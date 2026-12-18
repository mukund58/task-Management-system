import { useEffect, useState } from 'react'
import TaskFilters from '../components/TaskFilters.jsx'
import TaskForm from '../components/TaskForm.jsx'
import TaskList from '../components/TaskList.jsx'
import { getProject } from '../../projects/projectService.js'
import {
  createTask,
  deleteTask,
  getTasks,
  updateTask,
} from '../taskService.js'

function TasksPage({ project, onBack, onTaskCountChange, onLogout }) {
  const [details, setDetails] = useState(project)
  const [tasks, setTasks] = useState([])
  const [taskCount, setTaskCount] = useState(project.taskCount)
  const [status, setStatus] = useState('All')
  const [loadingProject, setLoadingProject] = useState(true)
  const [loadingTasks, setLoadingTasks] = useState(true)
  const [error, setError] = useState('')

  useEffect(() => {
    let active = true

    getProject(project.id)
      .then((data) => {
        if (active) setDetails(data)
      })
      .catch((requestError) => {
        if (active) setError(requestError.message)
      })
      .finally(() => {
        if (active) setLoadingProject(false)
      })

    return () => {
      active = false
    }
  }, [project.id])

  useEffect(() => {
    let active = true

    getTasks({ projectId: project.id, status })
      .then((data) => {
        if (active) setTasks(data.items)
      })
      .catch((requestError) => {
        if (active) setError(requestError.message)
      })
      .finally(() => {
        if (active) setLoadingTasks(false)
      })

    return () => {
      active = false
    }
  }, [project.id, status])

  async function handleCreateTask(task) {
    setError('')
    try {
      const createdTask = await createTask({ ...task, projectId: project.id })
      if (status === 'All' || status === createdTask.status) {
        setTasks((current) => [createdTask, ...current])
      }
      setTaskCount((current) => current + 1)
      onTaskCountChange(project.id, 1)
      return true
    } catch (requestError) {
      setError(requestError.message)
      return false
    }
  }

  async function handleStatusChange(task, nextStatus) {
    setError('')
    try {
      const updatedTask = await updateTask(task.id, {
        title: task.title,
        assignedTo: task.assignedTo,
        priority: task.priority,
        status: nextStatus,
      })
      setTasks((current) =>
        status === 'All' || nextStatus === status
          ? current.map((item) => (item.id === task.id ? updatedTask : item))
          : current.filter((item) => item.id !== task.id),
      )
    } catch (requestError) {
      setError(requestError.message)
    }
  }

  async function handleDeleteTask(task) {
    setError('')
    try {
      await deleteTask(task.id)
      setTasks((current) => current.filter((item) => item.id !== task.id))
      setTaskCount((current) => current - 1)
      onTaskCountChange(project.id, -1)
    } catch (requestError) {
      setError(requestError.message)
    }
  }

  function handleFilterChange(nextStatus) {
    setLoadingTasks(true)
    setStatus(nextStatus)
  }

  return (
    <main className="dashboard">
      <div className="task-page-actions">
        <button className="back-button" type="button" onClick={onBack}>
          ← Back to projects
        </button>
        <button className="secondary-button" type="button" onClick={onLogout}>
          Sign out
        </button>
      </div>

      <section className="project-detail">
        <header className="page-header">
          <div>
            <p className="eyebrow">PROJECT DETAILS</p>
            <h1>{details.name}</h1>
            <p className="subtitle">{details.description}</p>
            <p className="project-start-date">
              {loadingProject
                ? 'Loading project...'
                : `Started ${new Date(`${details.startDate}T00:00:00`).toLocaleDateString()}`}
            </p>
          </div>
        </header>

        {error && <div className="error-banner">{error}</div>}

        <section className="panel tasks-panel">
          <div className="panel-heading task-heading">
            <div>
              <p className="eyebrow">PROJECT WORK</p>
              <h2>Tasks</h2>
              <p className="muted">Create tasks, assign owners, and update status.</p>
            </div>
            <TaskFilters status={status} onChange={handleFilterChange} />
          </div>

          <TaskForm onCreate={handleCreateTask} />

          <div className="task-list">
            <TaskList
              tasks={tasks}
              loading={loadingTasks}
              status={status}
              onStatusChange={handleStatusChange}
              onDelete={handleDeleteTask}
            />
          </div>
        </section>
      </section>

      <footer className="page-footer">
        <span>Mini Project &amp; Task Management System</span>
        <span>{taskCount} total tasks</span>
      </footer>
    </main>
  )
}

export default TasksPage
