function ProjectCard({ project, onSelect }) {
  const startDate = new Date(`${project.startDate}T00:00:00`)

  return (
    <button
      className="project-card"
      type="button"
      onClick={() => onSelect(project)}
    >
      <div className="project-card-top">
        <span className="project-icon">P</span>
        <span className="count-badge">{project.taskCount} tasks</span>
      </div>
      <h3>{project.name}</h3>
      <p>{project.description || 'No description added.'}</p>
      <span className="project-card-footer">
        Started {startDate.toLocaleDateString()}
        <span>View project</span>
      </span>
    </button>
  )
}

export default ProjectCard
