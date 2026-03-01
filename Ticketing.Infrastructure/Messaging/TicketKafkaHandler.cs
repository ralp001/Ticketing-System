using MediatR;
using Ticketing.Application.Abstractions;
using Ticketing.Events;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration; // Add this for Configuration access

namespace Ticketing.Infrastructure.Messaging.Handlers;

public class TicketKafkaHandler :
    INotificationHandler<TicketCreatedEvent>,
    INotificationHandler<SchemaDiscoveryEvent>
{
    private readonly IMessageProducer _producer;
    private readonly ILogger<TicketKafkaHandler> _logger;
    private readonly IConfiguration _configuration; // Added configuration

    public TicketKafkaHandler(
        IMessageProducer producer,
        ILogger<TicketKafkaHandler> logger,
        IConfiguration configuration) // Inject configuration here
    {
        _producer = producer;
        _logger = logger;
        _configuration = configuration;
    }

    public async Task Handle(TicketCreatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("📡 Broadcasting TicketCreatedEvent to Kafka topic: ticketing.created");
        await _producer.PublishAsync("ticketing.created", notification);
    }

    public async Task Handle(SchemaDiscoveryEvent notification, CancellationToken cancellationToken)
    {
        // LOOK HERE: This reads KAFKA_ENROLLMENT_TOPIC from .env, 
        // and defaults to "api-data-types" if not found.
        var topic = _configuration["KAFKA_ENROLLMENT_TOPIC"] ?? "api-data-types";

        _logger.LogInformation("🚀 EMITTING Schema Discovery for {ApiName} to Kafka topic: {Topic}",
            notification.api_name, topic);

        await _producer.PublishAsync(topic, notification);

        _logger.LogInformation("✅ Schema Discovery event sent successfully for {ApiName} to {Topic}.",
            notification.api_name, topic);
    }
}