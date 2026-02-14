using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Ticketing.Application.Abstractions.Repositories;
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
    private readonly ILogService _logService;

    public TicketsController(IMediator mediator, ILogService logService)
    {
        _mediator = mediator;
        _logService = logService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTicketRequest request)
    {
        // Get the ID safely from the token
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null) return Unauthorized();

        var userId = Guid.Parse(userIdClaim.Value);

        try
        {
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

            // PHASE 4 LOGGING: Success
            await _logService.LogAsync(userId, "CreateTicket", "Success", $"Ticket Created: {ticketId}");

            return Ok(ticketId);
        }
        catch (Exception ex)
        {
            // PHASE 4 LOGGING: Error
            await _logService.LogAsync(userId, "CreateTicket", "Error", ex.Message);
            return BadRequest(ex.Message);
        }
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

// Keep this outside the class but inside the namespace to avoid CS0246
public record CreateTicketRequest(
    Guid ProductId,
    Guid CategoryId,
    Guid SubCategoryId,
    string Subject,
    string Description);