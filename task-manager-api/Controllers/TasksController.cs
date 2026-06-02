using Microsoft.AspNetCore.Mvc;
  using Microsoft.EntityFrameworkCore;
  using task_manager_api.Data;
  using task_manager_api.Models;

  namespace task_manager_api.Controllers
  {
      [ApiController]
      [Route("api/[controller]")]
      public class TasksController : ControllerBase
      {
          private readonly AppDbContext _context;

          public TasksController(AppDbContext context)
          {
              _context = context;
          }

          // GET /api/tasks
          [HttpGet]
          public async Task<IActionResult> GetTasks()
          {
              var tasks = await _context.Tasks.ToListAsync();
              return Ok(tasks);
          }

          // POST /api/tasks
          [HttpPost]
          public async Task<IActionResult> CreateTask(TaskItem task)
          {
              _context.Tasks.Add(task);
              await _context.SaveChangesAsync();
              return Ok(task);
          }

          // PUT /api/tasks/{id}
          [HttpPut("{id}")]
          public async Task<IActionResult> UpdateTask(int id, TaskItem updated)
          {
              var task = await _context.Tasks.FindAsync(id);
              if (task == null) return NotFound();

              task.Title = updated.Title;
              task.Description = updated.Description;
              task.Status = updated.Status;

              await _context.SaveChangesAsync();
              return Ok(task);
          }

          // DELETE /api/tasks/{id}
          [HttpDelete("{id}")]
          public async Task<IActionResult> DeleteTask(int id)
          {
              var task = await _context.Tasks.FindAsync(id);
              if (task == null) return NotFound();

              _context.Tasks.Remove(task);
              await _context.SaveChangesAsync();
              return Ok();
          }
      }
  }
