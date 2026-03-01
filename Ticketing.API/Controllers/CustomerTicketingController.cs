using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Ticketing.Application.Abstractions.Repositories;
using Ticketing.Application.Commands.Tickets.AddTicketAttachment;
using Ticketing.Application.Commands.Tickets.AddTicketMessage;
using Ticketing.Application.Commands.Tickets.CreateTicket;
using Ticketing.Application.Queries.Tickets.GetUserTickets;

namespace Ticketing.API.Controllers;

//[Authorize(Roles = "Customer")]
[AllowAnonymous]
[ApiController]
[Route("ticketing/api/v1/tickets")]
[Tags("2. Customer Support Portal (Customer Role)")]
public sealed class TicketsController(IMediator mediator, ILogService logService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTicketRequest request)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdClaim)) return Unauthorized();

        var userId = Guid.Parse(userIdClaim);
        try
        {
            // Maps to your: CreateTicketCommand(Guid CreatedByUserId, Guid ProductId...)
            var ticketId = await mediator.Send(new CreateTicketCommand(
                userId,
                request.ProductId,
                request.CategoryId,
                request.SubCategoryId,
                request.TicketSubject,
                request.TicketDescription));

            await logService.LogAsync(userId, "CreateTicket", "Success", $"ID: {ticketId}");
            return Ok(ticketId);
        }
        catch (Exception ex)
        {
            await logService.LogAsync(userId, "CreateTicket", "Error", ex.Message);
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("my-tickets")]
    public async Task<IActionResult> MyTickets()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdClaim)) return Unauthorized();

        var result = await mediator.Send(new GetUserTicketsQuery(Guid.Parse(userIdClaim)));
        return Ok(result);
    }

    [HttpPost("{id}/messages")]
    public async Task<IActionResult> AddMessage(Guid id, [FromBody] AddTicketMessageCommand command)
    {
        // FIX FOR CS1503: We await the task first because it returns 'void' (Unit)
        await mediator.Send(command with { TicketId = id });
        return Ok(new { message = "Message added successfully" });
    }

    [HttpPost("{id}/attachments")]
    public async Task<IActionResult> AddAttachment(Guid id, [FromBody] AddTicketAttachmentCommand command)
    {
        // FIX FOR CS1503: We await the task first because it returns 'void' (Unit)
        await mediator.Send(command with { TicketId = id });
        return Ok(new { message = "Attachment uploaded successfully" });
    }
}

// NOTE: If you get a "Duplicate" error on this line, it means you have
// another file in your project that also defines 'CreateTicketRequest'.
// You must find that file and delete the duplicate definition.
public record CreateTicketRequest(
    Guid ProductId,
    Guid CategoryId,
    Guid SubCategoryId,
    string TicketSubject,
    string TicketDescription);