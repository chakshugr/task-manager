 import TaskCard from './TaskCard'

  function TaskColumn({ title, status, tasks, onUpdate, onDelete }) {
    return (
      <div className="column">
        <h2>{title} ({tasks.length})</h2>
        <div className="task-list">don
          {tasks.map(task => (
            <TaskCard
              key={task.id}
              task={task}
              onUpdate={onUpdate}
              onDelete={onDelete}
            />
          ))}
        </div>
      </div>
    )
  }

  export default TaskColumn