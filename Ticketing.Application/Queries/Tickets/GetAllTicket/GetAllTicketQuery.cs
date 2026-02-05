using MediatR;
using Ticketing.Application.DTOs.Tickets;

namespace Ticketing.Application.Queries.Tickets.GetAllTickets;

public sealed record GetAllTicketsQuery(
    TicketStatus? Status
) : IRequest<IReadOnlyList<TicketDto>>;
