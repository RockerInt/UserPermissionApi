using Dsr.Architecture.Infrastructure.Persistence.EntityFramework;
using Microsoft.Extensions.Logging;
using UserPermission.Domain.Entities;
using UserPermission.Domain.Interfaces.Infrastructure.Repositories;

namespace UserPermission.Infrastructure.Repositories;

/// <summary>
/// Implements the <see cref="IPermissionRepository"/> interface for managing permission data in SqlLite.
/// </summary>
public class PermissionRepository(AppDbContext dbContext, ILogger<PermissionRepository> logger)
    : EntityFrameworkRepository<int, Permission>(dbContext, logger), IPermissionRepository
{
}

