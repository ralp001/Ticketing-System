using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ticketing.Application.Commands.Tickets.ChangeTicketStatus;
using Ticketing.Application.Commands.Tickets.CloseTicket;
using Ticketing.Application.Queries.Tickets.GetAllTickets;

namespace Ticketing.API.Controllers;

[Authorize(Roles = "Support")]
[ApiController]
[Route("api/v1/Support/tickets")]
public sealed class AdminTicketsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminTicketsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] TicketStatus? status)
    {
        var tickets = await _mediator.Send(
            new GetAllTicketsQuery(status));

        return Ok(tickets);
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> ChangeStatus(
        Guid id,
        ChangeTicketStatusCommand command)
    {
        await _mediator.Send(command with { TicketId = id });
        return Ok();
    }


    [HttpPost("{id}/close")]
    public async Task<IActionResult> CloseTicket(Guid id)
    {
        await _mediator.Send(new CloseTicketCommand(id));
        return Ok();
    }
}
