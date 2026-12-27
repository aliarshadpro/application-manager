using AliArshadPro.ApplicationManager.Application.Applications.Commands;
using AliArshadPro.ApplicationManager.Application.Applications.Dto;
using AliArshadPro.ApplicationManager.Application.Applications.Queries;
using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Requests;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Identity.Permissions;

namespace AliArshadPro.ApplicationManager.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public sealed class ApplicationsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = ApplicationApplicationPermissions.List)]
    [ProducesResponseType(typeof(Response<PagedResponse<ApplicationDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetApplications([FromQuery] Request pagedRequest, CancellationToken cancellationToken)
    {
        return Ok(await mediator.SendQueryAsync<GetApplicationsQuery, Response<PagedResponse<ApplicationDto>>>(new GetApplicationsQuery(pagedRequest), cancellationToken));
    }

    [HttpGet("{id}")]
    [Authorize(Policy = ApplicationApplicationPermissions.View)]
    [ProducesResponseType(typeof(Response<ApplicationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetApplication(Guid id, CancellationToken cancellationToken)
    {
        var response = await mediator.SendQueryAsync<GetApplicationQuery, Response<ApplicationDto>>(new GetApplicationQuery(id), cancellationToken);
        if (!response.IsSuccess) return NotFound(response);
        return Ok(response);
    }

    [HttpPost]
    [Authorize(Policy = ApplicationApplicationPermissions.Create)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateApplication([FromBody] CreateApplicationRequest request,
        CancellationToken cancellationToken)
    {
        return CreatedAtAction(nameof(GetApplications),
            await mediator.SendCommandAsync<CreateApplicationCommand, Response>(new CreateApplicationCommand(request), cancellationToken));
    }

    [HttpPut("{id}")]
    [Authorize(Policy = ApplicationApplicationPermissions.Edit)]
    [ProducesResponseType(typeof(Response<ApplicationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateApplication(Guid id, [FromBody] UpdateApplicationRequest request,
        CancellationToken cancellationToken)
    {
        if (id != request.Id)
        {
            return BadRequest("Id is not valid.");
        }

        return Ok(await mediator.SendCommandAsync<UpdateApplicationCommand, Response<ApplicationDto>>(new UpdateApplicationCommand(request), cancellationToken));
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = ApplicationApplicationPermissions.Delete)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteApplication(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await mediator.SendCommandAsync<DeleteApplicationCommand, Response>(new DeleteApplicationCommand(id), cancellationToken));
    }
}
