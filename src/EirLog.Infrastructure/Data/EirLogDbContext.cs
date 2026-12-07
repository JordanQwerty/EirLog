using EirLog.Application.Db;
using EirLog.Domain.Tickets;
using Microsoft.EntityFrameworkCore;

namespace EirLog.Infrastructure.Data;

public class EirLogDbContext : DbContext, IEirLogDbContext
{
    public DbSet<MaintenanceTicket> MaintenanceTickets { get; set; }
    public DbSet<TicketEvent> TicketEvents { get; set; }
   public EirLogDbContext(DbContextOptions<EirLogDbContext> options) : base(options){}

   protected override void OnModelCreating(ModelBuilder builder)
   {
      builder.ApplyConfigurationsFromAssembly(typeof(EirLogDbContext).Assembly);
       
   }
    
    
}