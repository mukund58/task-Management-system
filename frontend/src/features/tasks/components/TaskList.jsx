function TaskList({ tasks, loading, status, onStatusChange, onDelete }) {
  if (loading) {
    return <p className="notice">Loading tasks...</p>
  }

  if (tasks.length === 0) {
    return (
      <div className="empty-state">
        <span className="empty-icon">✓</span>
        <h3>{status === 'All' ? 'No tasks yet' : 'No matching tasks'}</h3>
        <p>Add a task or choose a different status filter.</p>
      </div>
    )
  }

  return tasks.map((task) => (
    <article className="task-row" key={task.id}>
      <div className="task-copy">
        <h3>{task.title}</h3>
        <p>
          {task.assignedTo}
          <span className={`priority priority-${task.priority.toLowerCase()}`}>
            {task.priority}
          </span>
        </p>
      </div>
      <div className="task-actions">
        <select
          aria-label={`Status for ${task.title}`}
          value={task.status}
          onChange={(event) => onStatusChange(task, event.target.value)}
        >
          <option>To Do</option>
          <option>In Progress</option>
          <option>Done</option>
        </select>
        <button
          className="delete-button"
          type="button"
          onClick={() => onDelete(task)}
          aria-label={`Delete ${task.title}`}
        >
          Delete
        </button>
      </div>
    </article>
  ))
}

export default TaskList
