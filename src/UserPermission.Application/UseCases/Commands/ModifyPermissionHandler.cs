using Dsr.Architecture.Domain.Entities;
using MediatR;

using UserPermission.Domain.Entities;
using UserPermission.Domain.Entities.DTOs;
using UserPermission.Domain.Interfaces.Application.UseCases.Commands;
using UserPermission.Domain.Interfaces.Infrastructure;
using UserPermission.Domain.Interfaces.Infrastructure.Messaging;
using UserPermission.Domain.Interfaces.Infrastructure.Repositories;

namespace UserPermission.Application.UseCases.Commands;

/// <summary>
/// Handles the modification of a permission.
/// </summary>
/// <param name="unitOfWork">The unit of work for database operations.</param>
/// <param name="kafkaProducerService">The service for producing Kafka messages.</param>
/// <param name="elasticsearchRepository">The repository for Elasticsearch operations.</param>
public class ModifyPermissionHandler(
    IUnitOfWork unitOfWork,
    IKafkaProducerService kafkaProducerService,
    IElasticsearchRepository elasticsearchRepository)
    : IRequestHandler<ModifyPermissionUseCase, ResultSimple>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IKafkaProducerService _kafkaProducerService = kafkaProducerService;
    private readonly IElasticsearchRepository _elasticsearchRepository = elasticsearchRepository;


    /// <summary>
    /// Handles the incoming request to modify a permission.
    /// </summary>
    /// <param name="request">The request containing permission modification details.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A <see cref="ResultSimple"/> indicating the outcome of the operation.</returns>
    public async Task<ResultSimple> Handle(ModifyPermissionUseCase request, CancellationToken cancellationToken)
    {
        if (request?.Request is null)
            return new ResultSimple(1, "Invalid request");

        var result = await _unitOfWork.PermissionRepository.UpdateAsync(request.Request, cancellationToken);

        if (result != null && string.IsNullOrWhiteSpace(result.ErrorMessage) && result.ResultCode == 0)
        {
            await _unitOfWork.CompleteAsync(cancellationToken);
            await _elasticsearchRepository.IndexPermissionAsync(request.Request, "ModifyPermission", cancellationToken);
            await _kafkaProducerService.ProduceMessageAsync(new KafkaOperationDto(Guid.NewGuid(), "ModifyPermission"));
        }
        else if (result != null)
            return result;

        return new ResultSimple();
    }
}
