using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MediatR;
using StackExchange.Redis;
using Ticketing.Events;
using Ticketing.Domain.Entities;
using Ticketing.Application.Abstractions;

namespace Ticketing.Infrastructure.BackgroundServices;

public class SchemaRegistryBackgroundService : BackgroundService
{
    private readonly IMediator _mediator;
    private readonly ILogger<SchemaRegistryBackgroundService> _logger;
    private readonly IConnectionMultiplexer _redis;
    private readonly ISchemaDiscoveryService _discoveryService;

    public SchemaRegistryBackgroundService(
        IMediator mediator,
        ILogger<SchemaRegistryBackgroundService> _logger,
        IConnectionMultiplexer redis,
        ISchemaDiscoveryService discoveryService)
    {
        _mediator = mediator;
        this._logger = _logger;
        _redis = redis;
        _discoveryService = discoveryService;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // 1. Startup delay to ensure network and migrations are ready
        await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);

        if (stoppingToken.IsCancellationRequested) return;

        try
        {
            _logger.LogInformation("🚀 Ticketing Schema Discovery Service is starting...");

            var db = _redis.GetDatabase();
            string redisKey = "data_type_hash:ticketing-api";

            var entitiesToInspect = new List<Type>
            {
                typeof(AuditLog),
                typeof(Product),
                typeof(Ticket),
                typeof(TicketAttachment),
                typeof(TicketCategory),
                typeof(TicketMessage),
                typeof(TicketSubCategory),
                typeof(User)
            };

            // Map C# types to the schema format
            var (tables, currentHash) = _discoveryService.DiscoverSchema(entitiesToInspect);

            // 2. Change Detection
            var savedHash = await db.StringGetAsync(redisKey);

            if (savedHash.HasValue && savedHash.ToString() == currentHash)
            {
                _logger.LogInformation("✅ Ticketing Schema matches Redis. No emission needed.");
                return;
            }

            _logger.LogInformation("--> [Discovery] New Ticketing schema version detected. Emitting to Kafka...");

            // 3. Prepare the Event
            var discoveryEvent = new SchemaDiscoveryEvent
            {
                api_name = "ticketing-api",
                tables = tables,
                hash = currentHash
            };

            // 4. Publish via Mediator
            // This triggers the KafkaProducerHandler in your Infrastructure
            await _mediator.Publish(discoveryEvent, stoppingToken);

            // 5. Update Redis state
            await db.StringSetAsync(redisKey, currentHash);

            _logger.LogInformation("✅ [Discovery] Ticketing Schema successfully emitted and state saved.");
        }
        catch (Exception ex)
        {
            _logger.LogError($"🛑 [Discovery] Background Service error: {ex.Message}");
        }
    }
}