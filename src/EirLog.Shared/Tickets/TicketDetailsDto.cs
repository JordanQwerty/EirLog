namespace EirLog.Shared.Tickets;
// When user opens ticket page tickets will display the following a short summary
public record TicketDetailsDto(
    int TicketId,
    string Title,
    string CurrentStatus,
    DateTime CreatedUtc);