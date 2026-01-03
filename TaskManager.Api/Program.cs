using Microsoft.EntityFrameworkCore;
using TaskManager.Application.Interfaces;
using TaskManager.Application.Services;
using TaskManager.Infrastructure.Persistence;
using TaskManager.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// ------------------------------------------------------------
// Database (EF Core)
// ------------------------------------------------------------
var connectionString =
    builder.Configuration.GetConnectionString("TaskDbConnectionString")
        ?? throw new InvalidOperationException("Connection string"
        + "'TaskDbConnectionString' not found.");

builder.Services.AddDbContext<TaskDbContext>(options =>
    options.UseSqlServer(connectionString)
);

builder.Services.AddSwaggerGen();

// ------------------------------------------------------------
// AutoMapper (manual registration, no deprecated packages)
// ------------------------------------------------------------
builder.Services.AddAutoMapper(cfg => { }, typeof(Program));

// ------------------------------------------------------------
// Repositories (Infrastructure)
// ------------------------------------------------------------
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITeamRepository, TeamRepository>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<ICommentRepository, CommentRepository>();
builder.Services.AddScoped<ITaskHistoryRepository, TaskHistoryRepository>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();

// ------------------------------------------------------------
// Application Services (Use Cases)
// ------------------------------------------------------------
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<TeamService>();
builder.Services.AddScoped<ProjectService>();
builder.Services.AddScoped<TaskService>();
builder.Services.AddScoped<NotificationService>();

// ------------------------------------------------------------
// Controllers + Swagger
// ------------------------------------------------------------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ------------------------------------------------------------
// Optional: CORS (useful for frontend apps)
// ------------------------------------------------------------
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// ------------------------------------------------------------
// Middleware Pipeline
// ------------------------------------------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
