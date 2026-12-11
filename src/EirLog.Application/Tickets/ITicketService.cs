using EirLog.Shared.Tickets;
namespace EirLog.Application.Tickets;

public interface ITicketService
{
   // write up new ticket to tenancy
   Task<MaintenanceTicketDto> CreateTicketAsync(int tenancyId, CreateTicketRequest request);
   // get tickets for a tenancy 
   Task<List<TicketDetailsDto>> GetTicketsAsync(int tenancyId);
   // get single tickets details
   Task<MaintenanceTicketDto?> GetTicketAsync(int ticketId);
   // update status request
   Task<MaintenanceTicketDto?> UpdateTicketStatusAsync(int ticketId, ChangeTicketStatusRequest request);
   
   
}