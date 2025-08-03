using UserPermission.Domain.Interfaces.Infrastructure.Repositories;

namespace UserPermission.Domain.Interfaces.Infrastructure;

/// <summary>
/// Represents a Unit of Work interface for managing permissions and permission types.
/// </summary>
public interface IUnitOfWork : Dsr.Architecture.Infrastructure.Persistence.Interfaces.IUnitOfWork
{
    /// <summary>
    /// Gets the permission repository.
    /// </summary>
    IPermissionRepository PermissionRepository { get; }

    /// <summary>
    /// Gets the permission type repository.
    /// </summary>
    IPermissionTypeRepository PermissionTypeRepository { get; }
}

