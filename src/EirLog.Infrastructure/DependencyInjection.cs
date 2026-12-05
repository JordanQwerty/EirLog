using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using EirLog.Infrastructure.Data;
namespace EirLog.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<EirLogDbContext>(options => options.UseSqlServer(connectionString));
        return services;
    }
}