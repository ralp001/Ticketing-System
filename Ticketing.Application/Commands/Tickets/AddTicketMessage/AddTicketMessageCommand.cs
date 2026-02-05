using MediatR;

namespace Ticketing.Application.Commands.Tickets.AddTicketMessage;

public sealed record AddTicketMessageCommand(
    Guid TicketId,
    Guid SenderUserId,
    string Message
) : IRequest;
