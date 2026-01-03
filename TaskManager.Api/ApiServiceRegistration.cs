using TaskManager.Application;
using TaskManager.Infrastructure;

namespace TaskManager.API
{
    public static class ApiServiceRegistration
    {
        public static IServiceCollection AddApiServices(this IServiceCollection services)
        {
            // Register API-specific services here if needed in the future
            services.AddApplicationServices().AddInfrastructureServices(services.BuildServiceProvider().GetRequiredService<IConfiguration>());
            return services;
        }

    }
}
