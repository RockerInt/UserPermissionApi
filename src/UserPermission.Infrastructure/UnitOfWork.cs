using Dsr.Architecture.Infrastructure.Persistence;
using Dsr.Architecture.Utilities.TryCatch;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using UserPermission.Domain.Interfaces.Infrastructure;
using UserPermission.Domain.Interfaces.Infrastructure.Repositories;
using UserPermission.Infrastructure.Repositories;

namespace UserPermission.Infrastructure;

/// <summary>
/// Unit of Work implementation for managing multiple repositories in SqlLite.
/// This class encapsulates the repositories for permission and permission type data.
/// </summary>
/// <param name="dbContext">The application's database context.</param>
/// <param name="provider">The service provider for dependency injection.</param>
/// <param name="logger">The logger instance.</param>
public class UnitOfWork(
    AppDbContext dbContext,
    ILogger<PermissionRepository> permissionRepositoryLogger,
    ILogger<PermissionTypeRepository> permissionTypeRepositoryLogger,
    ILogger<UnitOfWork> logger) : UnitOfWorkBase(dbContext), IUnitOfWork
{
    private readonly ILogger<UnitOfWork> _logger = logger;
    public IPermissionRepository PermissionRepository { get; }
        = new PermissionRepository(dbContext, permissionRepositoryLogger);
    public IPermissionTypeRepository PermissionTypeRepository { get; }
        = new PermissionTypeRepository(dbContext, permissionTypeRepositoryLogger);

    /// <summary>
    /// Completes the unit of work by saving changes to the database.
    /// This method is wrapped in a try-catch block to handle any exceptions that may occur
    /// during the save operation. If an error occurs, it logs the error and rethrows it for further handling.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of state entries written to the database.</returns>
    public new Task<int> CompleteAsync(CancellationToken cancellationToken = default)
        => this.Try(async () => await base.CompleteAsync(cancellationToken))
        .Catch((error) =>
        {
            _logger.LogError(error, "An error occurred while completing the unit of work.");
            throw error;
        })
        .Apply();
}
