using Confluent.Kafka;
using Newtonsoft.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Ticketing.Application.Abstractions;

namespace Ticketing.Infrastructure.Messaging;

public class KafkaProducerService : IMessageProducer, IDisposable
{
    private readonly IProducer<string, string> _producer;
    private readonly ILogger<KafkaProducerService> _logger;

    public KafkaProducerService(IConfiguration configuration, ILogger<KafkaProducerService> logger)
    {
        _logger = logger;

        var config = new ProducerConfig
        {
            // Pulls Chibuikem's IP from the VM config
            BootstrapServers = configuration["KAFKA_BOOTSTRAP_SERVERS"] ?? "34.70.122.249:9092",
            Acks = Acks.All,
            // Optimization for VM reliability
            MessageTimeoutMs = 5000,
            RequestTimeoutMs = 5000
        };

        // Create the producer once and reuse it for the lifetime of the service
        _producer = new ProducerBuilder<string, string>(config).Build();
    }

    public async Task PublishAsync<T>(string topic, T @event) where T : class
    {
        try
        {
            var value = JsonConvert.SerializeObject(@event);

            var result = await _producer.ProduceAsync(topic, new Message<string, string>
            {
                Key = Guid.NewGuid().ToString(),
                Value = value
            });

            _logger.LogInformation($"✅ KAFKA SUCCESS (Ticketing): Delivered to {result.TopicPartitionOffset}");
        }
        catch (ProduceException<string, string> ex)
        {
            _logger.LogError($"🛑 KAFKA ERROR (Ticketing): {ex.Error.Reason}");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError($"🛑 UNEXPECTED ERROR: {ex.Message}");
            throw;
        }
    }

    public void Dispose()
    {
        // Flush and dispose the producer gracefully
        _producer?.Flush(TimeSpan.FromSeconds(10));
        _producer?.Dispose();
    }
}