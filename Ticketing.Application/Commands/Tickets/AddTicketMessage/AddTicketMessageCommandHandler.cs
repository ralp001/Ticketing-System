using MediatR;
using Ticketing.Application.Abstractions.Repositories;
using Ticketing.Domain.Entities;

namespace Ticketing.Application.Commands.Tickets.AddTicketMessage;

public sealed class AddTicketMessageCommandHandler
    : IRequestHandler<AddTicketMessageCommand>
{
    private readonly ITicketMessageRepository _messageRepository;

    public AddTicketMessageCommandHandler(
        ITicketMessageRepository messageRepository)
    {
        _messageRepository = messageRepository;
    }

    public async Task Handle(
        AddTicketMessageCommand request,
        CancellationToken cancellationToken)
    {
        var message = new TicketMessage
        {
            Id = Guid.NewGuid(),
            TicketId = request.TicketId,
            SenderUserId = request.SenderUserId,
            TicketMessageContent = request.Message,
            CreatedAt = DateTime.UtcNow
        };

        await _messageRepository.AddAsync(message, cancellationToken);
    }
}
