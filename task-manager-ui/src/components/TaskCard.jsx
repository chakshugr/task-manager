 function TaskCard({ task, onUpdate, onDelete }) {
    const moveOptions = {
      todo: ['inprogress'],
      inprogress: ['todo', 'done'],
      done: ['inprogress']
    }

    const statusLabels = {
      todo: 'To Do',
      inprogress: 'In Progress',
      done: 'Done'
    }

    return (
      <div className="card">
        <h3>{task.title}</h3>
        <p>{task.description}</p>
        <div className="card-actions">
          {moveOptions[task.status].map(newStatus => (
            <button
              key={newStatus}
              onClick={() => onUpdate(task.id, newStatus)}
            >
              Move to {statusLabels[newStatus]}
            </button>
          ))}
          <button className="delete" onClick={() => onDelete(task.id)}>
            Delete
          </button>
        </div>
      </div>
    )
  }

  export default TaskCard