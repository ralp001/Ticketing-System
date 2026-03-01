using Confluent.Kafka;
using Ticketing.Events;
using Ticketing.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Ticketing.Domain.Entities;

namespace Ticketing.Infrastructure.Messaging;

public class IdentitySyncConsumer : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<IdentitySyncConsumer> _logger;
    private readonly ConsumerConfig _config;
    private readonly string _topic;

    public IdentitySyncConsumer(
        IServiceProvider serviceProvider,
        IConfiguration configuration,
        ILogger<IdentitySyncConsumer> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;

        // 1. Pull Topic from Environment (Sync with Product API style)
        _topic = Environment.GetEnvironmentVariable("KAFKA_USER_EVENTS_TOPIC")
                 ?? configuration["KAFKA_USER_EVENTS_TOPIC"]
                 ?? "identity.permissions.changed";

        // 2. Build Config prioritizing the .env file
        _config = new ConsumerConfig
        {
            BootstrapServers = Environment.GetEnvironmentVariable("KAFKA_BOOTSTRAP_SERVERS")
                               ?? configuration["KAFKA_BOOTSTRAP_SERVERS"]
                               ?? "34.70.122.249:9092",

            GroupId = Environment.GetEnvironmentVariable("KAFKA_GROUP_ID")
                      ?? "ticketing-identity-sync-group",

            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = true,
            // Added to handle connection issues gracefully
            SocketTimeoutMs = 60000,
            SessionTimeoutMs = 30000
        };
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Wait briefly for infrastructure to warm up
        await Task.Delay(5000, stoppingToken);

        using var consumer = new ConsumerBuilder<string, string>(_config).Build();
        consumer.Subscribe(_topic);

        _logger.LogInformation($"📡 Identity Sync Consumer started. Listening on topic: {_topic}");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var result = consumer.Consume(stoppingToken);
                if (result?.Message?.Value == null) continue;

                var @event = JsonConvert.DeserializeObject<UserPermissionUpdatedEvent>(result.Message.Value);

                if (@event != null)
                {
                    using var scope = _serviceProvider.CreateScope();
                    var dbContext = scope.ServiceProvider.GetRequiredService<TicketingDbContext>();

                    var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Id == @event.UserId, stoppingToken);

                    if (user != null)
                    {
                        if (Enum.TryParse<UserRole>(@event.NewRole, true, out var parsedRole))
                        {
                            user.Role = parsedRole;
                            await dbContext.SaveChangesAsync(stoppingToken);
                            _logger.LogInformation($"✅ User {user.Id} role updated to {user.Role} via Kafka.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"🛑 Identity Sync Consumer Error: {ex.Message}");
                await Task.Delay(10000, stoppingToken); // Wait 10s before retry
            }
        }

        consumer.Close();
    }
}