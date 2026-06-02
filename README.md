# Task Manager App

A full-stack web application that lets you manage your tasks using a simple board with three columns — **To Do**, **In Progress**, and **Done**. You can add tasks, move them between columns, and delete them.

---

## What Does This App Do?

Imagine a sticky-note board on your wall. You have three sections:
- **To Do** — tasks you haven't started yet
- **In Progress** — tasks you're currently working on
- **Done** — tasks you've completed

This app is a digital version of that board. You can:
- Type in a task title and description and add it to the board
- Move tasks from one column to another as you make progress
- Delete tasks you no longer need
- All tasks are **saved permanently** — if you close and reopen the app, everything is still there

---

## How Was It Built?

This app has two separate parts that work together:

### 1. The Backend (the "brain") — built with C#
The backend is like the engine running behind the scenes. It handles:
- **Storing tasks** in a database so they're saved permanently
- **Responding to requests** from the frontend (e.g. "give me all tasks", "add this task", "delete that task")

**Tools used:**
- **C# with ASP.NET Core** — a programming language and framework commonly used to build APIs and web applications. Great for building reliable, fast backends.
- **Entity Framework** — a tool that lets us work with the database using C# code instead of writing complex database queries manually
- **SQLite** — a lightweight database that stores everything in a single file called `tasks.db`. Perfect for small projects because it requires zero setup.

### 2. The Frontend (what you see) — built with React
The frontend is everything the user sees and interacts with in the browser. It handles:
- Displaying the three columns and task cards
- Sending requests to the backend when you add, move, or delete a task
- Updating the screen instantly when something changes

**Tools used:**
- **React** — a popular JavaScript library for building user interfaces. It breaks the UI into small reusable pieces called components (like TaskCard, TaskColumn etc.)
- **Vite** — a tool that helps run and build React apps quickly during development
- **Vanilla JavaScript** — plain JavaScript (no extra libraries) used for things like form handling and interactions

---

## How Do the Two Parts Talk to Each Other?

The frontend and backend communicate through something called an **API** (Application Programming Interface). Think of it like a waiter in a restaurant:

```
You (React frontend) → Waiter (API) → Kitchen (C# backend + Database)
```

- When you open the app → React asks the API "give me all tasks" → C# fetches them from the database → React displays them
- When you add a task → React sends the task details to the API → C# saves it to the database → React shows the new task on screen
- When you move or delete a task → same process, just different instructions

---

## Project Structure

```
personal-projects/
│
├── task-manager-api/          ← C# Backend
│   ├── Models/
│   │   └── Task.cs            ← Blueprint for what a task looks like (id, title, description, status)
│   ├── Data/
│   │   └── AppDbContext.cs    ← Connects the app to the database
│   ├── Controllers/
│   │   └── TasksController.cs ← Handles all API requests (get, add, update, delete)
│   └── Program.cs             ← Starts the app and sets everything up
│
└── task-manager-ui/           ← React Frontend
    └── src/
        ├── components/
        │   ├── TaskColumn.jsx  ← One column (To Do / In Progress / Done)
        │   ├── TaskCard.jsx    ← One individual task card
        │   └── AddTaskForm.jsx ← The form to add a new task
        ├── App.jsx             ← Main component, manages all the data and logic
        └── App.css             ← All the styling
```

---

## Why These Tools?

| Tool | Why We Used It |
|------|---------------|
| C# / ASP.NET Core | Industry standard for building backends, widely used in companies |
| Entity Framework | Makes database work much simpler — no need to write raw SQL |
| SQLite | Zero setup required, perfect for learning and small projects |
| React | Most popular frontend library, used by companies everywhere |
| Vite | Fast and simple way to run React during development |

---

## How to Run the App

You need two terminals open at the same time — one for the backend, one for the frontend.

**Terminal 1 — Start the backend:**
```
cd task-manager-api
dotnet run
```
The backend will start at `http://localhost:5053`

**Terminal 2 — Start the frontend:**
```
cd task-manager-ui
npm run dev
```
The frontend will start at `http://localhost:5173`

Then open your browser and go to `http://localhost:5173` to use the app.

---

## What I Learned Building This

- How to build a REST API in C# that handles real data
- How React components work and how they pass data to each other
- How a frontend and backend communicate through API calls
- How to store data permanently in a database
- How to structure a full-stack project professionally
