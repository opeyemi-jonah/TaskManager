using Microsoft.Extensions.Configuration;
using TaskManager.Application.Interfaces;
using TaskManager.Infrastructure.Persistence;
using TaskManager.Infrastructure.Repositories;
using TaskManager.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using Microsoft.Extensions.DependencyInjection;



namespace TaskManager.Infrastructure
{
    public static class InfrastructureServiceRegistration { 
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration) 
        { 
            services.AddDbContext
                <TaskDbContext>(options => 
                options.UseSqlServer( 
                    configuration.GetConnectionString("TaskDbConnectionString")));
            services.AddScoped<IUserRepository, UserRepository>(); 
            services.AddScoped<ITeamRepository, TeamRepository>(); 
            services.AddScoped<IProjectRepository, ProjectRepository>(); 
            services.AddScoped<ITaskRepository, TaskRepository>(); 
            services.AddScoped<INotificationRepository, InAppNotificationService>(); 
            return services; 
        } 
    }
}
