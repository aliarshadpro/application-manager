using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Application.Services.Commands;
using AliArshadPro.ApplicationManager.Application.Services.Dto;
using AliArshadPro.ApplicationManager.Application.Services.Queries;
using AliArshadPro.ApplicationManager.Common.Models.Requests;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Identity.Permissions;

namespace AliArshadPro.ApplicationManager.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public sealed class ServicesController(IMediator mediator) : ControllerBase
{

    [HttpGet]
    [Authorize(Policy = ApplicationServicePermissions.List)]
    [ProducesResponseType(typeof(Response<PagedResponse<ServiceDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetServices([FromQuery] Request pagedRequest, CancellationToken cancellationToken)
    {
        return Ok(await mediator.SendQueryAsync<GetServicesQuery, Response<PagedResponse<ServiceDto>>>(new GetServicesQuery(pagedRequest), cancellationToken));
    }

    [HttpGet("{id}")]
    [Authorize(Policy = ApplicationServicePermissions.View)]
    [ProducesResponseType(typeof(Response<ServiceDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetService(Guid id, CancellationToken cancellationToken)
    {
        var response = await mediator.SendQueryAsync<GetServiceQuery, Response<ServiceDto>>(new GetServiceQuery(id), cancellationToken);
        if (!response.IsSuccess) return NotFound(response);
        return Ok(response);
    }

    [HttpPost]
    [Authorize(Policy = ApplicationServicePermissions.Create)]
    [ProducesResponseType(typeof(Response<ServiceDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateService([FromBody] CreateServiceRequest request,
        CancellationToken cancellationToken)
    {
        return CreatedAtAction(nameof(GetServices),
            await mediator.SendCommandAsync<CreateServiceCommand, Response>(new CreateServiceCommand(request), cancellationToken));
    }

    [HttpPut("{id}")]
    [Authorize(Policy = ApplicationServicePermissions.Edit)]
    [ProducesResponseType(typeof(Response<ServiceDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateService(Guid id, [FromBody] UpdateServiceRequest request,
        CancellationToken cancellationToken)
    {
        if (id != request.Id)
        {
            return BadRequest("Id is not valid.");
        }

        return Ok(await mediator.SendCommandAsync<UpdateServiceCommand, Response<ServiceDto>>(new UpdateServiceCommand(request), cancellationToken));
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = ApplicationServicePermissions.Delete)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteService(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await mediator.SendCommandAsync<DeleteServiceCommand, Response>(new DeleteServiceCommand(id), cancellationToken));
    }

}
