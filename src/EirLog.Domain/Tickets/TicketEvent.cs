using System;

namespace EirLog.Domain.Tickets;

public class TicketEvent
{
    public int TicketEventId { get; set; }
    public int TicketId { get; set; }
    public TicketStatus Status { get; set; }
    public int ChangedByUserId { get; set; }
    public DateTime ChangedUtc { get; set; }
    
}