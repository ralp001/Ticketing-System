using MediatR;

namespace Ticketing.Application.Commands.Tickets.CloseTicket;

public sealed record CloseTicketCommand(Guid TicketId) : IRequest;
