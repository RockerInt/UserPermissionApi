using System.Text.Json;
using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using UserPermission.Domain.Entities.DTOs;
using UserPermission.Domain.Interfaces.Infrastructure.Messaging;

namespace UserPermission.Infrastructure.Messaging;

/// <summary>
/// Provides a service for producing messages to Kafka.
/// </summary>
public class KafkaProducerService : IKafkaProducerService
{
    private readonly IProducer<Null, string> _producer;
    private readonly string? _topicName;

    /// <summary>
    /// Initializes a new instance of the <see cref="KafkaProducerService"/> class.
    /// </summary>
    /// <param name="configuration">The application configuration.</param>
    public KafkaProducerService(IConfiguration configuration)
    {
        var producerConfig = new ProducerConfig
        {
            BootstrapServers = configuration["Kafka:BootstrapServers"]
        };
        _producer = new ProducerBuilder<Null, string>(producerConfig).Build();
        _topicName = configuration["Kafka:TopicName"];
    }

    /// <summary>
    /// Produces a Kafka message asynchronously.
    /// </summary>
    /// <param name="message">The message to produce.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task ProduceMessageAsync(KafkaOperationDto message)
    {
        var serializedMessage = JsonSerializer.Serialize(message);

        await _producer.ProduceAsync(_topicName, new Message<Null, string> { Value = serializedMessage });
    }
}
