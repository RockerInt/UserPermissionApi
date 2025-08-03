using Dsr.Architecture.Utilities.TryCatch;
using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using UserPermission.Domain.Entities;
using UserPermission.Domain.Entities.DTOs;
using UserPermission.Domain.Interfaces.Infrastructure.Repositories;

namespace UserPermission.Infrastructure.Repositories;

/// <summary>
/// Represents a repository for interacting with Elasticsearch.
/// </summary>
public class ElasticsearchRepository : IElasticsearchRepository
{
    /// <summary>
    /// Gets or sets the Elasticsearch client.
    /// </summary>
    public ElasticsearchClient Client { get; set; }
    private readonly ILogger<ElasticsearchRepository> Logger;


    /// <summary>
    /// Initializes a new instance of the <see cref="ElasticsearchRepository"/> class.
    /// </summary>
    /// <param name="configuration">The configuration properties.</param>
    /// <param name="logger">The logger instance.</param>
    public ElasticsearchRepository(IConfiguration configuration, ILogger<ElasticsearchRepository> logger)
    {
        var connectionString = configuration.GetConnectionString("ElasticsearchConnectionString");
        var settings = new ElasticsearchClientSettings(new Uri(connectionString ?? "http://localhost:9200"));
        settings.DefaultMappingFor<UserPermissionElasticSearchDto>(m => m.IndexName("userpermissions"));
        Client = new(settings);
        Logger = logger;
    }

    /// <summary>
    /// Indexes a permission document in Elasticsearch asynchronously.
    /// </summary>
    /// <param name="permission">The permission to index.</param>
    /// <param name="serviceName">The name of the service performing the operation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task IndexPermissionAsync(Permission? permission, string serviceName, CancellationToken cancellationToken = default)
        => await this.Try(async () =>
            await Client.IndexAsync(new UserPermissionElasticSearchDto(serviceName, permission), cancellationToken)
        ).Catch(async (error) =>
            {
                await Task.Run(() => Logger.LogError(error, "An error occurred while indexing the permission."));
                return new();
            }
        ).Apply();
}
