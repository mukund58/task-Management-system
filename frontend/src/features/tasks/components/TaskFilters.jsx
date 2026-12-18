function TaskFilters({ status, onChange }) {
  return (
    <label className="filter-control">
      Filter
      <select value={status} onChange={(event) => onChange(event.target.value)}>
        <option>All</option>
        <option>To Do</option>
        <option>In Progress</option>
        <option>Done</option>
      </select>
    </label>
  )
}

export default TaskFilters
