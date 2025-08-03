using Dsr.Architecture.Infrastructure.Persistence.Interfaces;
using UserPermission.Domain.Entities;

namespace UserPermission.Domain.Interfaces.Infrastructure.Repositories;

/// <summary>
/// Represents a repository for managing permission data.
/// </summary>
public interface IPermissionRepository : IRepository<int, Permission>
{
}

