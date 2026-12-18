import { useState } from 'react'

function ProjectForm({ onCreate, onCancel }) {
  const [project, setProject] = useState({
    name: '',
    description: '',
    startDate: '',
  })

  async function handleSubmit(event) {
    event.preventDefault()
    if (await onCreate(project)) {
      setProject({
        name: '',
        description: '',
        startDate: '',
      })
    }
  }

  return (
    <form className="form-stack" onSubmit={handleSubmit}>
      <label>
        Project name
        <input
          required
          maxLength="100"
          value={project.name}
          onChange={(event) =>
            setProject({ ...project, name: event.target.value })
          }
          placeholder="Website redesign"
        />
      </label>
      <label>
        Description
        <textarea
          maxLength="1000"
          value={project.description}
          onChange={(event) =>
            setProject({ ...project, description: event.target.value })
          }
          placeholder="What is this project about?"
          rows="3"
        />
      </label>
      <label>
        Start date
        <input
          required
          type="date"
          value={project.startDate}
          onChange={(event) =>
            setProject({ ...project, startDate: event.target.value })
          }
        />
      </label>
      <div className="form-actions">
        <button className="primary-button" type="submit">
          Create project
        </button>
        {onCancel && (
          <button className="secondary-button" type="button" onClick={onCancel}>
            Cancel
          </button>
        )}
      </div>
    </form>
  )
}

export default ProjectForm
