using MediatR;
using Ticketing.Application.Abstractions;
using Ticketing.Events;
using Microsoft.Extensions.Logging;

namespace Ticketing.Infrastructure.Messaging.Handlers;

public class TicketKafkaHandler : INotificationHandler<TicketCreatedEvent>
{
    private readonly IMessageProducer _producer;
    private readonly ILogger<TicketKafkaHandler> _logger;

    public TicketKafkaHandler(IMessageProducer producer, ILogger<TicketKafkaHandler> logger)
    {
        _producer = producer;
        _logger = logger;
    }

    public async Task Handle(TicketCreatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Broadcasting TicketCreatedEvent to remote Kafka topic: ticketing.created");

        // This sends the full schema to Mr. Christian's VM (10.128.0.3)
        await _producer.PublishAsync("ticketing.created", notification);
    }
}