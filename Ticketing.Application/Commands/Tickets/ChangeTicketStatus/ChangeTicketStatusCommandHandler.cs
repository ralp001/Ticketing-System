using MediatR;
using Ticketing.Application.Abstractions;
using Ticketing.Application.Abstractions.Repositories;

namespace Ticketing.Application.Commands.Tickets.ChangeTicketStatus;

public sealed class ChangeTicketStatusCommandHandler
    : IRequestHandler<ChangeTicketStatusCommand>
{
    private readonly ITicketRepository _repository;

    public ChangeTicketStatusCommandHandler(ITicketRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(
        ChangeTicketStatusCommand request,
        CancellationToken cancellationToken)
    {
        await _repository.UpdateStatusAsync(
            request.TicketId,
            request.Status,
            cancellationToken);
    }
}
