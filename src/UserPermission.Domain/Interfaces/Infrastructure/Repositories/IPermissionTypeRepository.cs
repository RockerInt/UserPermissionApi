using Dsr.Architecture.Infrastructure.Persistence.Interfaces;
using UserPermission.Domain.Entities; 

namespace UserPermission.Domain.Interfaces.Infrastructure.Repositories;

/// <summary>
/// Represents a repository for managing permission type data.
/// </summary> 
public interface IPermissionTypeRepository : IRepository<int, PermissionType>
{
}