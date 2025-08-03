using Dsr.Architecture.Application.UseCases;
using Dsr.Architecture.Domain.Entities;
using UserPermission.Domain.Entities;

namespace UserPermission.Domain.Interfaces.Application.UseCases.Queries;

/// <summary>
/// Represents the use case for retrieving a list of permissions.
/// </summary>
public class GetPermissionsUseCase() : UseCase<Result<List<Permission>>>()
{
}
