using MediatR;
using Ticketing.Application.DTOs.Tickets;

namespace Ticketing.Application.Queries.Tickets.GetTicketDetails;

public sealed record GetTicketDetailsQuery(
    Guid TicketId
) : IRequest<TicketDetailDto>;
