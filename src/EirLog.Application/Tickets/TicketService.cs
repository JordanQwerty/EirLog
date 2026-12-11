using EirLog.Application.Db;
using EirLog.Application.User;
using EirLog.Shared.Tickets;
using EirLog.Domain.Tickets;
using Microsoft.EntityFrameworkCore;

namespace EirLog.Application.Tickets;

public class TicketService : ITicketService
{
    private IEirLogDbContext _dbContext;
    private ITempUser _tempUser;
    // get dbContext and User from infrastructure
    public TicketService(IEirLogDbContext db, ITempUser user)
    {
     _dbContext = db;
     _tempUser = user;
    }
    
    // entity to dto helper
    private MaintenanceTicketDto ToDto(MaintenanceTicket ticket)
    {
        TicketEvent latestEvent = ticket.Events
            .OrderByDescending(e => e.ChangedUtc)
            .First();
        string currentStatus = latestEvent.Status.ToString();

        // turn each TicketEvent into a TicketEventDto
        List<TicketEventDto> eventDtos = new List<TicketEventDto>();
        
        foreach (TicketEvent ticketEvent in ticket.Events)
        {
            TicketEventDto eventDto = new TicketEventDto(
                Status: ticketEvent.Status.ToString(),
                ChangedByUserId: ticketEvent.ChangedByUserId,
                ChangedUtc: ticketEvent.ChangedUtc);

            eventDtos.Add(eventDto);
        }
        
        MaintenanceTicketDto ticketDto = new MaintenanceTicketDto(
            TicketId: ticket.TicketId,
            TenancyId: ticket.TenancyId,
            RaisedByUserId: ticket.RaisedByUserId,
            Title: ticket.Title,
            Description: ticket.Description,
            CreatedUtc: ticket.CreatedUtc,
            CurrentStatus: currentStatus,
            Events: eventDtos);

        return ticketDto;
    }
    // create ticket
    public async Task<MaintenanceTicketDto> CreateTicketAsync(int tenancyId, CreateTicketRequest request)
    {
       MaintenanceTicket ticket = MaintenanceTicket.RaiseTicket( tenancyId, _tempUser.UserId, request.Title, request.Description);
       _dbContext.MaintenanceTickets.Add(ticket);
       await _dbContext.SaveChangesAsync();

       return ToDto(ticket);
    }

    public async Task<List<TicketDetailsDto>> GetTicketsAsync(int tenancyId)
    {
        return await _dbContext.MaintenanceTickets
            .Where(t => t.TenancyId == tenancyId)
            .OrderByDescending(t => t.CreatedUtc)
            .Select(t => new TicketDetailsDto(
                t.TicketId,
                t.Title,
                t.Events
                    .OrderByDescending(e => e.ChangedUtc)   
                    .Select(e => e.Status)
                    .First()                                
                    .ToString(),
                t.CreatedUtc))
            .ToListAsync();
    }

    public async Task<MaintenanceTicketDto?> GetTicketAsync(int ticketId)
    {
        MaintenanceTicket? ticket = await _dbContext.MaintenanceTickets
            .Include(t => t.Events)
            .FirstOrDefaultAsync(t => t.TicketId == ticketId);

        if (ticket is null)
        {
            return null;
        }

        return ToDto(ticket);
    }

    public async Task<MaintenanceTicketDto?> UpdateTicketStatusAsync(int ticketId, ChangeTicketStatusRequest request)
    {
        if (!_tempUser.IsLandlord)
        {
            throw new UnauthorizedAccessException("You cannot update the ticket status if you are not the landlord.");
        }
        
        MaintenanceTicket? ticket = await _dbContext.MaintenanceTickets
            .Include(t => t.Events)
            .FirstOrDefaultAsync(t => t.TicketId == ticketId);
        if (ticket is null)
        {
            return null;
        }
        TicketStatus newStatus = Enum.Parse<TicketStatus>(request.Status);
        ticket.ChangeStatus(newStatus, _tempUser.UserId);

        await _dbContext.SaveChangesAsync();   // inserts only the new event row
        return ToDto(ticket);
    }
}