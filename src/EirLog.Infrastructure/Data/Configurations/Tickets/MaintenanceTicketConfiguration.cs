using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EirLog.Domain.Tickets;
namespace EirLog.Infrastructure.Data.Configurations.Tickets;

public class MaintenanceTicketConfiguration : IEntityTypeConfiguration<MaintenanceTicket>
{
    public void Configure(EntityTypeBuilder<MaintenanceTicket> builder)
    {
        builder.ToTable("MaintenanceTickets");
        builder.HasKey(m => m.TicketId);
        builder.HasMany(m => m.Events) // builds one-to-many relationship
            .WithOne()
            .HasForeignKey(m => m.TicketId);
        builder.Property(m => m.Title)
            .IsRequired()
            .HasMaxLength(120);
        builder.Property(m => m.Description)
            .IsRequired()
            .HasMaxLength(2000);
        builder.Property(m => m.CreatedUtc)
            .HasDefaultValueSql("getutcdate()")
            .ValueGeneratedOnAdd();
    }
}