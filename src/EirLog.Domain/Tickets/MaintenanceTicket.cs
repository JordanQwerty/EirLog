using System;
using System.Collections.Generic;
using System.Linq;

namespace EirLog.Domain.Tickets;

public class MaintenanceTicket
{
    public int TicketId { get; set; }
    public int TenancyId { get; set; }
    public int RaisedByUserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedUtc { get; set; }

    // Maintenance ticket holds ticket events 
    public List<TicketEvent> Events { get; set; } = new();

    // Raising a Ticket logs its first Event 
    public static MaintenanceTicket RaiseTicket(int tenancyId, int raisedByUserId, string title, string description)
    {
        MaintenanceTicket newTicket = new MaintenanceTicket();

        newTicket.TenancyId = tenancyId;
        newTicket.RaisedByUserId = raisedByUserId;
        newTicket.Title = title;
        newTicket.Description = description;
        newTicket.CreatedUtc = DateTime.UtcNow;

        TicketEvent newEvent = new TicketEvent();

        newEvent.Status = TicketStatus.Opened;
        newEvent.ChangedByUserId = raisedByUserId;
        newEvent.ChangedUtc = newTicket.CreatedUtc;
        newTicket.Events.Add(newEvent);
        
        return newTicket;

    }

    public void ChangeStatus(TicketStatus newStatus, int changedByUserId)
    {
        if (Events.Count() == 0)
        {
            throw new InvalidOperationException("No Ticket Events to update status");
        }
        // find the max current status on the event
        TicketStatus currentStatus = Events.Max(e => e.Status);
        // Check is here to be secure frontend will check and won't allow also
        if (currentStatus == TicketStatus.Resolved)
            throw new InvalidOperationException("A resolved ticket cannot be changed.");

        if (newStatus <= currentStatus)
            throw new InvalidOperationException($"Cannot move a ticket from {currentStatus} to {newStatus}.");

        TicketEvent newEvent = new TicketEvent();

        newEvent.Status = newStatus;
        newEvent.ChangedByUserId = changedByUserId;
        newEvent.ChangedUtc = DateTime.UtcNow;
        Events.Add(newEvent);
    }
}