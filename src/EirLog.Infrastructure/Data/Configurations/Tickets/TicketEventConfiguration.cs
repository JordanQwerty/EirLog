using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EirLog.Domain.Tickets;
namespace EirLog.Infrastructure.Data.Configurations.Tickets;

public class TicketEventConfiguration : IEntityTypeConfiguration<TicketEvent>
{
    public void Configure(EntityTypeBuilder<TicketEvent> builder)
    {
        builder.ToTable("TicketEvents");
        builder.HasKey(m => m.TicketEventId);
        builder.Property(m => m.Status)
            .HasConversion<string>()
            .HasMaxLength(20);
        builder.Property(m => m.ChangedUtc)
            .HasDefaultValueSql("getutcdate()").ValueGeneratedOnAdd();
    }
}