using EirLog.Application.Tickets;
using Microsoft.Extensions.DependencyInjection;

namespace EirLog.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ITicketService, TicketService>();
        return services;
    }
}