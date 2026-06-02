using Microsoft.EntityFrameworkCore;
  using task_manager_api.Data;

  var builder = WebApplication.CreateBuilder(args);

  builder.Services.AddOpenApi();
  builder.Services.AddControllers();
  builder.Services.AddDbContext<AppDbContext>(options =>
      options.UseSqlite("Data Source=tasks.db"));

  builder.Services.AddCors(options =>
  {
      options.AddPolicy("AllowReactApp", policy =>
          policy.WithOrigins("http://localhost:5173")
                .AllowAnyMethod()
                .AllowAnyHeader());
  });

  var app = builder.Build();

  using (var scope = app.Services.CreateScope())
  {
      var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
      db.Database.EnsureCreated();
  }

  if (app.Environment.IsDevelopment())
  {
      app.MapOpenApi();
  }

  app.UseCors("AllowReactApp");
  app.MapControllers();

  app.Run();
