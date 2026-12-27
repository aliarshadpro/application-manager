using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Application.Permissions.Commands;
using AliArshadPro.ApplicationManager.Application.Permissions.Dto;
using AliArshadPro.ApplicationManager.Application.Permissions.Queries;
using AliArshadPro.ApplicationManager.Common.Models.Requests;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[AllowAnonymous]
public sealed class PermissionsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(Response<PagedResponse<PermissionDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPermissions([FromQuery] Request pagedRequest, CancellationToken cancellationToken)
    {
        return Ok(await mediator.SendQueryAsync<GetPermissionsQuery, Response<PagedResponse<PermissionDto>>>(new GetPermissionsQuery(pagedRequest), cancellationToken));
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Response<PermissionDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPermission(Guid id, CancellationToken cancellationToken)
    {
        var response = await mediator.SendQueryAsync<GetPermissionQuery, Response<PermissionDto>>(new GetPermissionQuery(id), cancellationToken);
        if (!response.IsSuccess) return NotFound(response);
        return Ok(response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Response), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreatePermission([FromBody] CreatePermissionRequest request,
        CancellationToken cancellationToken)
    {
        return CreatedAtAction(nameof(GetPermissions),
            await mediator.SendCommandAsync<CreatePermissionCommand, Response>(new CreatePermissionCommand(request), cancellationToken));
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(Response<PermissionDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdatePermission(Guid id, [FromBody] UpdatePermissionRequest request,
        CancellationToken cancellationToken)
    {
        if (id != request.Id)
        {
            return BadRequest("Id is not valid.");
        }

        return Ok(await mediator.SendCommandAsync<UpdatePermissionCommand, Response<PermissionDto>>(new UpdatePermissionCommand(request), cancellationToken));
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeletePermission(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await mediator.SendCommandAsync<DeletePermissionCommand, Response>(new DeletePermissionCommand(id), cancellationToken));
    }
}
