using UserPermission.Domain.Entities.DTOs;

namespace UserPermission.Domain.Interfaces.Infrastructure.Messaging;

/// <summary>
/// Represents a Kafka producer service interface.
/// </summary>
public interface IKafkaProducerService
{
    /// <summary>
    /// Sends a message to a Kafka topic.
    /// </summary>
    /// <param name="message">The message to be sent.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task ProduceMessageAsync(KafkaOperationDto message);
}
