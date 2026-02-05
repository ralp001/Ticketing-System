using MediatR;
using Ticketing.Application.Abstractions;
using Ticketing.Application.Abstractions.Repositories;
using Ticketing.Application.DTOs;
using Ticketing.Application.DTOs.Tickets;

namespace Ticketing.Application.Queries.Tickets.GetAllTickets;

public sealed class GetAllTicketsQueryHandler
    : IRequestHandler<GetAllTicketsQuery, IReadOnlyList<TicketDto>>
{
    private readonly ITicketRepository _repository;

    public GetAllTicketsQueryHandler(ITicketRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<TicketDto>> Handle(
        GetAllTicketsQuery request,
        CancellationToken cancellationToken)
    {
        return await _repository.GetAllAsync(cancellationToken);
    }
}
