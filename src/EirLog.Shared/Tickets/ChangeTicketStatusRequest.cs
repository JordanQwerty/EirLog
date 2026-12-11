using System.ComponentModel.DataAnnotations;

namespace EirLog.Shared.Tickets;

public record ChangeTicketStatusRequest(
    // Open never needed
    [Required, AllowedValues("Acknowledged", "InProgress", "Resolved")]
    string Status);