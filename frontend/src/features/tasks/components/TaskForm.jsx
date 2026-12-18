import { useState } from 'react'

function TaskForm({ onCreate }) {
  const [task, setTask] = useState({
    title: '',
    assignedTo: '',
    priority: 'Medium',
    status: 'To Do',
  })

  async function handleSubmit(event) {
    event.preventDefault()
    if (await onCreate(task)) {
      setTask({
        title: '',
        assignedTo: '',
        priority: 'Medium',
        status: 'To Do',
      })
    }
  }

  return (
    <form className="task-form" onSubmit={handleSubmit}>
      <label>
        Task
        <input
          required
          maxLength="150"
          value={task.title}
          onChange={(event) => setTask({ ...task, title: event.target.value })}
          placeholder="Write a task title"
        />
      </label>
      <label>
        Assigned to
        <input
          required
          maxLength="100"
          value={task.assignedTo}
          onChange={(event) =>
            setTask({ ...task, assignedTo: event.target.value })
          }
          placeholder="Name"
        />
      </label>
      <label>
        Priority
        <select
          value={task.priority}
          onChange={(event) =>
            setTask({ ...task, priority: event.target.value })
          }
        >
          <option>Low</option>
          <option>Medium</option>
          <option>High</option>
        </select>
      </label>
      <button className="primary-button" type="submit">
        Add task
      </button>
    </form>
  )
}

export default TaskForm
