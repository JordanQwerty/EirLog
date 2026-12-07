using EirLog.Application.Tickets;
using EirLog.Shared.Tickets;
using Microsoft.AspNetCore.Mvc;

namespace EirLog.Api.Controllers;

[ApiController]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;

    // ITicketService is supplied AddApplication
    public TicketsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    
    [HttpGet("api/tenancies/{tenancyId:int}/tickets")]
    public async Task<ActionResult<List<TicketDetailsDto>>> GetTickets(int tenancyId)
    {
        List<TicketDetailsDto> tickets = await _ticketService.GetTicketsAsync(tenancyId);
        return Ok(tickets);
    }

   // Raising a Ticket
    [HttpPost("api/tenancies/{tenancyId:int}/tickets")]
    public async Task<ActionResult<MaintenanceTicketDto>> CreateTicket(int tenancyId, CreateTicketRequest request)
    {
        MaintenanceTicketDto ticket = await _ticketService.CreateTicketAsync(tenancyId, request);
        return CreatedAtAction(nameof(GetTicket), new { ticketId = ticket.TicketId }, ticket);
    }
    // get Ticket detailed 
    [HttpGet("api/tickets/{ticketId:int}")]
    public async Task<ActionResult<MaintenanceTicketDto>> GetTicket(int ticketId)
    {
        MaintenanceTicketDto? ticket = await _ticketService.GetTicketAsync(ticketId);

        if (ticket is null)
        {
            return NotFound();
        }

        return Ok(ticket);
    }

    
    [HttpPost("api/tickets/{ticketId:int}/events")]
    public async Task<ActionResult<MaintenanceTicketDto>> UpdateTicketStatus(int ticketId, ChangeTicketStatusRequest request)
    {
        
        MaintenanceTicketDto? ticket = await _ticketService.UpdateTicketStatusAsync(ticketId, request);
        if (ticket is null)
        {
            return NotFound();
        }
        return Ok(ticket);
    }
}