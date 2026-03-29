using TodoApi.Domain.Interface;
using TodoApi.Infrastructure.Persistense;
using TodoApi.Infrastructure.Repositories;

namespace TodoApi.Infrastructure.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<ITodoRepository, TodoRepository>();
            return services;
        }
    }
}
