using EirLog.Application.Db;
using EirLog.Application.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using EirLog.Infrastructure.Data;
using EirLog.Infrastructure.Users;
namespace EirLog.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<EirLogDbContext>(options => options.UseSqlServer(connectionString));
        // whenever app needs DbContext give it (scoped)
        services.AddScoped<IEirLogDbContext>(provider => provider.GetService<EirLogDbContext>() ?? throw new InvalidOperationException());
        services.AddScoped<ITempUser, TempUser>();
        return services;
    }
}