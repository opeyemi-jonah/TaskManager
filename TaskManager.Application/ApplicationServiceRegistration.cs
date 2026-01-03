using TaskManager.Application.Services;
using Microsoft.Extensions.DependencyInjection;


namespace TaskManager.Application
{
    public static class ApplicationServiceRegistration { 
        public static IServiceCollection AddApplicationServices(this IServiceCollection services) 
        { 
            services.AddScoped<CreateTaskService>(); 
            services.AddScoped<AssignTaskService>(); 
            services.AddScoped<ChangeTaskStatusService>(); 
            services.AddScoped<AddCommentService>(); 
            services.AddScoped<GetProjectTasksService>(); 
            return services; 
        } 
    }
}
