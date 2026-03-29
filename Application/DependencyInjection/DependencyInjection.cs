using TodoApi.Application.Service;
using TodoApi.Domain.Interface;

namespace TodoApi.Application.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<ITodoService, TodoService>();

            return services;
        }
    }
}
