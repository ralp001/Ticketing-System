using MediatR;
using Ticketing.Application.Abstractions.Repositories;
using Ticketing.Application.DTOs.Tickets;

namespace Ticketing.Application.Queries.Tickets.GetUserTickets;

public sealed class GetUserTicketsQueryHandler
    : IRequestHandler<GetUserTicketsQuery, List<TicketSummaryDto>>
{
    private readonly ITicketRepository _ticketRepository;

    public GetUserTicketsQueryHandler(
        ITicketRepository ticketRepository)
    {
        _ticketRepository = ticketRepository;
    }

    public async Task<List<TicketSummaryDto>> Handle(
        GetUserTicketsQuery request,
        CancellationToken cancellationToken)
    {
        var tickets = await _ticketRepository
            .GetByUserIdAsync(request.UserId, cancellationToken);

        return tickets.Select(t => new TicketSummaryDto
        {
            Id = t.Id,
            TicketSubject = t.TicketSubject,
            Status = t.Status.ToString(),
            CreatedAt = t.CreatedAt
        }).ToList();
    }
}
