using Dsr.Architecture.Domain.Entities;
using Dsr.Architecture.Utilities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using UserPermission.Domain.Entities;
using UserPermission.Domain.Entities.DTOs;
using UserPermission.Domain.Interfaces.Application.UseCases.Commands;
using UserPermission.Domain.Interfaces.Infrastructure;
using UserPermission.Domain.Interfaces.Infrastructure.Messaging;
using UserPermission.Domain.Interfaces.Infrastructure.Repositories;

namespace UserPermission.Application.UseCases.Commands;

/// <summary>
/// Handles the request to create a new permission.
/// </summary>
/// <param name="unitOfWork">The unit of work for database operations.</param>
/// <param name="kafkaProducerService">The service for producing Kafka messages.</param>
/// <param name="elasticsearchRepository">The repository for Elasticsearch operations.</param>
public class RequestPermissionHandler(
    IUnitOfWork unitOfWork,
    IKafkaProducerService kafkaProducerService,
    IElasticsearchRepository elasticsearchRepository)
    : IRequestHandler<RequestPermissionUseCase, ResultSimple>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IKafkaProducerService _kafkaProducerService = kafkaProducerService;
    private readonly IElasticsearchRepository _elasticsearchRepository = elasticsearchRepository;

    /// <summary>
    /// Handles the incoming request to create a new permission.
    /// </summary>
    /// <param name="request">The request containing the permission details.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A <see cref="Result{Permission}"/> indicating the outcome of the operation, containing the created permission if successful.</returns>
    public async Task<ResultSimple> Handle(RequestPermissionUseCase request, CancellationToken cancellationToken)
    {
        if (request?.Request is null)
            return new ResultSimple(1, "Invalid request");

        var permission = request.Request.Clone()!;

        var result = await _unitOfWork.PermissionRepository.AddAsync(permission, cancellationToken);
        if (result != null && string.IsNullOrWhiteSpace(result.ErrorMessage) && result.ResultCode == 0)
        {
            await _unitOfWork.CompleteAsync(cancellationToken);
            await _elasticsearchRepository.IndexPermissionAsync(permission, "RequestPermission", cancellationToken);
            await _kafkaProducerService.ProduceMessageAsync(new KafkaOperationDto(Guid.NewGuid(), "RequestPermission"));
            return new ResultSimple();
        }
        else if (result != null)
            return new(result.ResultCode, result.ErrorMessage);

        return new ResultSimple(1, "Unknown error occurred");
    }
}
