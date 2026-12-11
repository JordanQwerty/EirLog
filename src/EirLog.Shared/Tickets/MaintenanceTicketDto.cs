namespace EirLog.Shared.Tickets;

public record MaintenanceTicketDto(
    int TicketId,
    int TenancyId,
    int RaisedByUserId,
    string Title,
    string Description,
    DateTime CreatedUtc,
    string CurrentStatus,
    List<TicketEventDto> Events
    );