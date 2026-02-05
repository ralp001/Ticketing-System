using MediatR;
using Ticketing.Application.DTOs.Tickets;

namespace Ticketing.Application.Queries.Tickets.GetUserTickets;

public sealed record GetUserTicketsQuery(
    Guid UserId
) : IRequest<List<TicketSummaryDto>>;
