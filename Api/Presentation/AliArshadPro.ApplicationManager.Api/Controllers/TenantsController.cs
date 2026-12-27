using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Application.Tenants.Commands;
using AliArshadPro.ApplicationManager.Application.Tenants.Dto;
using AliArshadPro.ApplicationManager.Application.Tenants.Queries;
using AliArshadPro.ApplicationManager.Common.Models.Requests;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Identity.Permissions;

namespace AliArshadPro.ApplicationManager.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public sealed class TenantsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = ApplicationTenantPermissions.List)]
    [ProducesResponseType(typeof(Response<PagedResponse<TenantDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTenants([FromQuery] Request pagedRequest, CancellationToken cancellationToken)
    {
        return Ok(await mediator.SendQueryAsync<GetTenantsQuery, Response<PagedResponse<TenantDto>>>(new GetTenantsQuery(pagedRequest), cancellationToken));
    }
    
    [HttpGet("{id}")]
    [Authorize(Policy = ApplicationTenantPermissions.View)]
    [ProducesResponseType(typeof(Response<TenantDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTenant(Guid id, CancellationToken cancellationToken)
    {
        var response = await mediator.SendQueryAsync<GetTenantQuery, Response<TenantDto>>(new GetTenantQuery(id), cancellationToken);
        if (!response.IsSuccess) return NotFound(response);
        return Ok(response);
    }

    [HttpPost]
    [Authorize(Policy = ApplicationTenantPermissions.Create)]
    [ProducesResponseType(typeof(Response<TenantDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateTenant([FromBody] CreateTenantRequest request,
        CancellationToken cancellationToken)
    {
        return CreatedAtAction(nameof(GetTenants),
            await mediator.SendCommandAsync<CreateTenantCommand, Response>(new CreateTenantCommand(request), cancellationToken));
    }

    [HttpPut("{id}")]
    [Authorize(Policy = ApplicationTenantPermissions.Edit)]
    [ProducesResponseType(typeof(Response<TenantDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateTenant(Guid id, [FromBody] UpdateTenantRequest request,
        CancellationToken cancellationToken)
    {
        if (id != request.Id)
        {
            return BadRequest("Id is not valid.");
        }

        return Ok(await mediator.SendCommandAsync<UpdateTenantCommand, Response<TenantDto>>(new UpdateTenantCommand(request), cancellationToken));
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = ApplicationTenantPermissions.Delete)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTenant(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await mediator.SendCommandAsync<DeleteTenantCommand, Response>(new DeleteTenantCommand(id), cancellationToken));
    }
}

