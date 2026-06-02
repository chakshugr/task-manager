
  using Microsoft.EntityFrameworkCore;
  using task_manager_api.Models;

  namespace task_manager_api.Data
  {
      public class AppDbContext : DbContext
      {
          public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

          public DbSet<TaskItem> Tasks { get; set; }
      }
  }
