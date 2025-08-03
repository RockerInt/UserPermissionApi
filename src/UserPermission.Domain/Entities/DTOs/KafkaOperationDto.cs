namespace UserPermission.Domain.Entities.DTOs;

/// <summary>
/// Represents a data transfer object for Kafka operations.
/// </summary>
/// <param name="Id">The unique identifier of the operation.</param>
/// <param name="NameOperation">The name of the operation performed.</param>
public record KafkaOperationDto(Guid Id, string NameOperation);