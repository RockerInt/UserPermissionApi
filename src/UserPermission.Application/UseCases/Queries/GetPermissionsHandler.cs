using Dsr.Architecture.Domain.Entities;
using MediatR;
using UserPermission.Domain.Entities;
using UserPermission.Domain.Entities.DTOs;
using UserPermission.Domain.Interfaces.Application.UseCases.Queries;
using UserPermission.Domain.Interfaces.Infrastructure.Messaging;
using UserPermission.Domain.Interfaces.Infrastructure.Repositories;

namespace UserPermission.Application.UseCases.Queries;

/// <summary>
/// Handles the retrieval of permissions data.
/// </summary>
/// <param name="permissionRepository">The repository for permission data.</param>
/// <param name="kafkaProducerService">The service for producing Kafka messages.</param>
/// <param name="elasticsearchRepository">The repository for Elasticsearch operations.</param>
public class GetPermissionsHandler(
    IPermissionRepository permissionRepository,
    IKafkaProducerService kafkaProducerService,
    IElasticsearchRepository elasticsearchRepository)
    : IRequestHandler<GetPermissionsUseCase, Result<List<Permission>>>
{
    private readonly IPermissionRepository _permissionRepository = permissionRepository;
    private readonly IKafkaProducerService _kafkaProducerService = kafkaProducerService;
    private readonly IElasticsearchRepository _elasticsearchRepository = elasticsearchRepository;


    /// <summary>
    /// Handles the incoming request to get all permissions.
    /// </summary>
    /// <param name="request">The request to get permissions.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A <see cref="Result{T}"/> containing a list of permissions or an error message.</returns>
    public async Task<Result<List<Permission>>> Handle(GetPermissionsUseCase request, CancellationToken cancellationToken)
    {
        List<Permission> permissions = [];

        var result = await _permissionRepository.GetAllAsync(cancellationToken);

        if (result != null && result.Content != null && result.ResultCode == 0)
            permissions = [.. result.Content];
        else if (result != null && result.ResultCode > 0)
            return new(null, result.ResultCode, result.ErrorMessage);

        await _elasticsearchRepository.IndexPermissionAsync(permissions.FirstOrDefault(), "GetPermissions", cancellationToken);
        await _kafkaProducerService.ProduceMessageAsync(new KafkaOperationDto(Guid.NewGuid(), "GetPermissions"));

        if (permissions is not null && permissions.Count > 0)
            return new Result<List<Permission>>(permissions);
        else
            return new Result<List<Permission>>([], 1, "No permissions found.");

    }
}