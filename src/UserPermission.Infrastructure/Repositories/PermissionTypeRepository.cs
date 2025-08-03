using Dsr.Architecture.Infrastructure.Persistence.EntityFramework;
using Microsoft.Extensions.Logging;
using UserPermission.Domain.Entities;
using UserPermission.Domain.Interfaces.Infrastructure.Repositories;

namespace UserPermission.Infrastructure.Repositories;

/// <summary>
/// Implements the <see cref="IPermissionTypeRepository"/> interface for managing permission type data in SqlLite.
/// </summary>
public class PermissionTypeRepository(AppDbContext dbContext, ILogger<PermissionTypeRepository> logger)
    : EntityFrameworkRepository<int, PermissionType>(dbContext, logger), IPermissionTypeRepository
{
}