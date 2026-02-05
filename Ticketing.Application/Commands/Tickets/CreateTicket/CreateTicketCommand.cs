using MediatR;

namespace Ticketing.Application.Commands.Tickets.CreateTicket;

public sealed record CreateTicketCommand(
    Guid CreatedByUserId, // Add this back so the Handler can use it
    Guid ProductId,
    Guid CategoryId,
    Guid SubCategoryId,
    string Subject,
    string Description) : IRequest<Guid>;