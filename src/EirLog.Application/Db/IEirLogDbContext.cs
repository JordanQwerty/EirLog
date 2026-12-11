using EirLog.Domain.Tickets;
using Microsoft.EntityFrameworkCore;
namespace EirLog.Application.Db;

public interface IEirLogDbContext
{
    DbSet<MaintenanceTicket> MaintenanceTickets { get; }
    DbSet<TicketEvent> TicketEvents { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}