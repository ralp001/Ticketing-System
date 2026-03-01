using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ticketing.Application.Commands.Tickets.ChangeTicketStatus;
using Ticketing.Application.Commands.Tickets.CloseTicket;
using Ticketing.Application.Queries.Tickets.GetAllTickets;

//[Authorize(Roles = "Support")]
[AllowAnonymous]
[ApiController]
[Route("ticketing/api/v1/support-management")]
[Tags("3. Ticket Management & Resolution (Support Role)")]
public sealed class AdminTicketsController(IMediator mediator) : ControllerBase
{
    [HttpGet("tickets")]
    public async Task<IActionResult> GetAllTickets([FromQuery] TicketStatus? status)
        => Ok(await mediator.Send(new GetAllTicketsQuery(status)));

    [HttpPatch("tickets/{id}/status")]
    public async Task<IActionResult> ChangeStatus(Guid id, ChangeTicketStatusCommand command)
    {
        await mediator.Send(command with { TicketId = id });
        return Ok();
    }

    [HttpPost("tickets/{id}/close")]
    public async Task<IActionResult> CloseTicket(Guid id)
    {
        await mediator.Send(new CloseTicketCommand(id));
        return Ok();
    }
}