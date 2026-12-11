using System.ComponentModel.DataAnnotations;

namespace EirLog.Shared.Tickets;

public record CreateTicketRequest(
    [Required, MaxLength(120)]
    string Title,
    [Required, MaxLength(2000)]
    string Description);