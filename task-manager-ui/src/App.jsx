import { useState, useEffect } from 'react'
import TaskColumn from './components/TaskColumn'
import AddTaskForm from './components/AddTaskForm'
import './App.css'

const API_URL = 'http://localhost:5053/api/tasks'

function App() {
  const [tasks, setTasks] = useState([])

  useEffect(() => {
    fetchTasks()
  }, [])

  const fetchTasks = async () => {
    const response = await fetch(API_URL)
    const data = await response.json()
    setTasks(data)
  }

  const addTask = async (title, description) => {
    const response = await fetch(API_URL, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ title, description, status: 'todo' })
    })
    const newTask = await response.json()
    setTasks([...tasks, newTask])
  }

  const updateTask = async (id, status) => {
    const task = tasks.find(t => t.id === id)
    const response = await fetch(`${API_URL}/${id}`, {
      method: 'PUT',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ ...task, status })
    })
    const updated = await response.json()
    setTasks(tasks.map(t => t.id === id ? updated : t))
  }

  const deleteTask = async (id) => {
    await fetch(`${API_URL}/${id}`, { method: 'DELETE' })
    setTasks(tasks.filter(t => t.id !== id))
  }

  return (
    <div className="app">
      <h1>Task Manager</h1>
      <AddTaskForm onAdd={addTask} />
      <div className="board">
        <TaskColumn title="To Do" status="todo" tasks={tasks.filter(t => t.status === 'todo')} onUpdate={updateTask} onDelete={deleteTask} />
        <TaskColumn title="In Progress" status="inprogress" tasks={tasks.filter(t => t.status === 'inprogress')} onUpdate={updateTask} onDelete={deleteTask} />
        <TaskColumn title="Done" status="done" tasks={tasks.filter(t => t.status === 'done')} onUpdate={updateTask} onDelete={deleteTask} />
      </div>
    </div>
  )
}

export default App
