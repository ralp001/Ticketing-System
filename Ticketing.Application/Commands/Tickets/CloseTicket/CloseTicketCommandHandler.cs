using MediatR;
using Ticketing.Application.Abstractions.Repositories;

namespace Ticketing.Application.Commands.Tickets.CloseTicket;

public sealed class CloseTicketCommandHandler
    : IRequestHandler<CloseTicketCommand>
{
    private readonly ITicketRepository _repository;

    public CloseTicketCommandHandler(ITicketRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(
        CloseTicketCommand request,
        CancellationToken cancellationToken)
    {
        var ticket = await _repository.GetByIdAsync(
            request.TicketId, cancellationToken);

        if (ticket == null)
            throw new InvalidOperationException("Ticket not found.");

        ticket.Status = TicketStatus.Closed;

        await _repository.UpdateStatusAsync(
    request.TicketId,
    TicketStatus.Closed,
    cancellationToken);

    }
}
