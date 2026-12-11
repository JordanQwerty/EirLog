namespace EirLog.Shared.Tickets;

public record TicketEventDto(
    string Status,
    int ChangedByUserId,
    DateTime ChangedUtc
    );