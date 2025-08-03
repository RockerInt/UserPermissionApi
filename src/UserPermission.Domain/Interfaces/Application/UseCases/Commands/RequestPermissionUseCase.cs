using Dsr.Architecture.Application.UseCases;
using Dsr.Architecture.Domain.Entities;
using UserPermission.Domain.Entities;

namespace UserPermission.Domain.Interfaces.Application.UseCases.Commands;

/// <summary>
/// Represents the use case for request a permission.
/// </summary>
public class RequestPermissionUseCase(Permission? request) : UseCase<Permission, ResultSimple>(request)
{
}
