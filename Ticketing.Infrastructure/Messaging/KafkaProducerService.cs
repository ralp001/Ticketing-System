using Confluent.Kafka;
using Newtonsoft.Json;
using Microsoft.Extensions.Configuration;
using Ticketing.Application.Abstractions;

namespace Ticketing.Infrastructure.Messaging;

public class KafkaProducerService : IMessageProducer
{
    private readonly ProducerConfig _config;

    public KafkaProducerService(IConfiguration configuration)
    {
        _config = new ProducerConfig
        {
            // Pulls Chibuikem's IP (34.70.122.249:9092) from the VM .env
            BootstrapServers = configuration["KAFKA_BOOTSTRAP_SERVERS"] ?? "34.70.122.249:9092",
            Acks = Acks.All,
            SocketTimeoutMs = 5000
        };
    }

    public async Task PublishAsync<T>(string topic, T @event) where T : class
    {
        try
        {
            using var producer = new ProducerBuilder<string, string>(_config).Build();
            var value = JsonConvert.SerializeObject(@event);

            var result = await producer.ProduceAsync(topic, new Message<string, string>
            {
                Key = Guid.NewGuid().ToString(),
                Value = value
            });

            Console.WriteLine($"KAFKA SUCCESS (Ticketing): Delivered to {result.TopicPartitionOffset}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("********************************");
            Console.WriteLine($"KAFKA ERROR (Ticketing): {ex.Message}");
            Console.WriteLine("********************************");
            throw;
        }
    }
}