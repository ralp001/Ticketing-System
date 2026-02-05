using MediatR;

namespace Ticketing.Application.Commands.Tickets.ChangeTicketStatus;

public sealed record ChangeTicketStatusCommand(
    Guid TicketId,
    TicketStatus Status
) : IRequest;
