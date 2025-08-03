namespace UserPermission.Domain.Entities.DTOs;

/// <summary>
/// Represents a data transfer object for ElasticSearch operations.
/// </summary>
/// <param name="ServiceName">The name of the service performing the operation.</param>
/// <param name="Permission">The permission object being indexed.</param>
public record UserPermissionElasticSearchDto(string ServiceName, Permission? Permission);