using UserPermission.Domain.Entities;

namespace UserPermission.Domain.Interfaces.Infrastructure.Repositories;

/// <summary>
/// Represents a repository for managing permission data.
/// </summary>
public interface IElasticsearchRepository
{
    /// <summary>
    /// Indexes a permission in Elasticsearch.
    /// </summary>
    /// <param name="permission">The permission to be indexed.</param>
    /// <param name="serviceName">The name of the service performing the indexing.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task IndexPermissionAsync(Permission? permission, string serviceName, CancellationToken cancellationToken = default);
}
