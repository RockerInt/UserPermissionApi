using Dsr.Architecture.Domain.Entities;
using Dsr.Architecture.Utilities.TryCatch;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using UserPermission.Domain.Entities;
using UserPermission.Domain.Interfaces.Application.UseCases.Commands;
using UserPermission.Domain.Interfaces.Application.UseCases.Queries;

namespace UserPermission.Api.Controllers;

/// <summary>
/// API controller for managing permissions-related operations.
/// </summary>
[ApiController]
[Route("[controller]")]
public class PermissionsController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    /// <summary>
    /// Retrieves a list of all permissions.
    /// </summary>
    /// <returns>An <see cref="IActionResult"/> containing a list of permissions or an error message.</returns>
    [HttpGet]
    [Route("Get")]
    [ProducesResponseType(typeof(Result<List<Permission>>), (int)HttpStatusCode.OK)]
    public async Task<IActionResult?> Get() =>
        await this.Try<IActionResult>(
            async () => Ok(await _mediator.Send(new GetPermissionsUseCase()))
        ).Catch(HttpErrorHandler).Apply();

    /// <summary>
    /// Request a new permission.
    /// </summary>
    /// <param name="request">The request containing the permission details.</param>
    /// <returns>An <see cref="IActionResult"/> indicating the result of the operation.</returns>
    [HttpPost]
    [Route("Request")]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ResultSimple), (int)HttpStatusCode.Created)]
    public async Task<IActionResult?> RequestPermission([FromBody] Permission request)
        => await this.Try<IActionResult>(
                async () => ModelState.IsValid ?
                StatusCode((int)HttpStatusCode.Created, await _mediator.Send(new RequestPermissionUseCase(request)))
                : BadRequest()
            ).Catch(HttpErrorHandler).Apply();

    /// <summary>
    /// Modify a permission.
    /// </summary>
    /// <param name="request">The request containing the permission details.</param>
    /// <returns>An <see cref="IActionResult"/> indicating the result of the operation.</returns>
    [HttpPut]
    [Route("Modify")]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ResultSimple), (int)HttpStatusCode.OK)]
    public async Task<IActionResult?> Modify([FromBody] Permission request)
        => await this.Try<IActionResult>(
                async () => ModelState.IsValid ?
                Ok(await _mediator.Send(new ModifyPermissionUseCase(request)))
                : BadRequest()
            ).Catch(HttpErrorHandler).Apply();


    private async Task<IActionResult?> HttpErrorHandler(Exception e) => await Task.FromResult(StatusCode((int)HttpStatusCode.InternalServerError, $"An error has occurred, contact the administrator! {e}"));

}

