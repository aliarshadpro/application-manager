using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Application.Roles.Commands;
using AliArshadPro.ApplicationManager.Application.Roles.Dto;
using AliArshadPro.ApplicationManager.Application.Roles.Queries;
using AliArshadPro.ApplicationManager.Common.Models.Requests;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Identity.Permissions;

namespace AliArshadPro.ApplicationManager.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public sealed class RolesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = ApplicationRolePermissions.List)]
    [ProducesResponseType<Response<PagedResponse<RoleDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRoles([FromQuery] Request pagedRequest, CancellationToken cancellationToken)
    {
        return Ok(await mediator.SendQueryAsync<GetRolesQuery, Response<PagedResponse<RoleDto>>>(new GetRolesQuery(pagedRequest), cancellationToken));
    }

    [HttpGet("{id}")]
    [Authorize(Policy = ApplicationRolePermissions.View)]
    [ProducesResponseType(typeof(Response<RoleDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetRole(Guid id, CancellationToken cancellationToken)
    {
        var response = await mediator.SendQueryAsync<GetRoleQuery, Response<RoleDto>>(new GetRoleQuery(id), cancellationToken);
        if (!response.IsSuccess) return NotFound(response);
        return Ok(response);
    }

    [HttpPost]
    [Authorize(Policy = ApplicationRolePermissions.Create)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateRole(CreateRoleRequest createRoleRequest, CancellationToken cancellationToken)
    {
        return Ok(await mediator.SendCommandAsync<CreateRoleCommandWithRollback, Response>(new CreateRoleCommandWithRollback(createRoleRequest), cancellationToken));
    }

    [HttpPut("{id}")]
    [Authorize(Policy = ApplicationRolePermissions.Edit)]
    [ProducesResponseType(typeof(Response<RoleDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateRole(Guid id, UpdateRoleRequest updateRoleRequest, CancellationToken cancellationToken)
    {
        if (id != updateRoleRequest.Id)
            return BadRequest("Id is not valid.");

        return Ok(await mediator.SendCommandAsync<UpdateRoleCommandWithRollback, Response<RoleDto>>(new UpdateRoleCommandWithRollback(updateRoleRequest), cancellationToken));
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = ApplicationRolePermissions.Delete)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteRole(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await mediator.SendCommandAsync<DeleteRoleCommandWithRollback, Response>(new DeleteRoleCommandWithRollback(id), cancellationToken));
    }
}
