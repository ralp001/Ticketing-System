using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ticketing.Application.Commands.Tickets.AddTicketAttachment;
using Ticketing.Application.Commands.Tickets.AddTicketMessage;
using Ticketing.Application.Commands.Tickets.CreateTicket;
using Ticketing.Application.Queries.Tickets.GetTicketDetails;
using Ticketing.Application.Queries.Tickets.GetUserTickets;

namespace Ticketing.API.Controllers;

[Authorize(Roles = "Customer")]
[ApiController]
[Route("api/v1/tickets")]
public sealed class TicketsController : ControllerBase
{
    private readonly IMediator _mediator;

    public TicketsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTicketRequest request)
    {
        // Get the ID safely from the token
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
        if (userIdClaim == null) return Unauthorized();

        var userId = Guid.Parse(userIdClaim.Value);

        // Map the Request (from Swagger) to the Command (for MediatR)
        var command = new CreateTicketCommand(
            userId,
            request.ProductId,
            request.CategoryId,
            request.SubCategoryId,
            request.Subject,
            request.Description
        );

        var ticketId = await _mediator.Send(command);
        return Ok(ticketId);
    }

    [HttpGet("my")]
    public async Task<IActionResult> MyTickets()
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var tickets = await _mediator.Send(new GetUserTicketsQuery(userId));

        return Ok(tickets);
    }

    [HttpPost("{id}/messages")]
    public async Task<IActionResult> AddMessage(Guid id, AddTicketMessageCommand command)
    {
        await _mediator.Send(command with { TicketId = id });
        return Ok();
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetDetails(Guid id)
    {
        var ticket = await _mediator.Send(new GetTicketDetailsQuery(id));
        return Ok(ticket);
    }

    [HttpPost("{id}/attachments")]
    public async Task<IActionResult> AddAttachment(Guid id, AddTicketAttachmentCommand command)
    {
        await _mediator.Send(command with { TicketId = id });
        return Ok();
    }
}

// This DTO acts as the blueprint for the JSON body in Swagger
// It excludes the UserId so the customer doesn't have to provide it.
public record CreateTicketRequest(
    Guid ProductId,
    Guid CategoryId,
    Guid SubCategoryId,
    string Subject,
    string Description);