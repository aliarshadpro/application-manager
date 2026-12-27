using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Commands;
using AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Dto;
using AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Queries;
using AliArshadPro.ApplicationManager.Common.Models.Requests;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Identity.Permissions;

namespace AliArshadPro.ApplicationManager.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public sealed class TenantSubscriptionsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = ApplicationTenantSubscriptionPermissions.List)]
    [ProducesResponseType(typeof(Response<PagedResponse<TenantSubscriptionDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTenantSubscriptions([FromQuery] Request pagedRequest, CancellationToken cancellationToken)
    {
        return Ok(await mediator.SendQueryAsync<GetTenantSubscriptionsQuery, Response<PagedResponse<TenantSubscriptionDto>>>(
            new GetTenantSubscriptionsQuery(pagedRequest), cancellationToken));
    }

    [HttpGet("{id}")]
    [Authorize(Policy = ApplicationTenantSubscriptionPermissions.View)]
    [ProducesResponseType(typeof(Response<TenantSubscriptionDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTenantSubscription(Guid id, CancellationToken cancellationToken)
    {
        var response = await mediator.SendQueryAsync<GetTenantSubscriptionQuery, Response<TenantSubscriptionDto>>(
            new GetTenantSubscriptionQuery(id), cancellationToken);
        if (!response.IsSuccess) return NotFound(response);
        return Ok(response);
    }

    [HttpPost]
    [Authorize(Policy = ApplicationTenantSubscriptionPermissions.Create)]
    [ProducesResponseType(typeof(Response<TenantSubscriptionDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateTenantSubscription([FromBody] CreateTenantSubscriptionRequest request, CancellationToken cancellationToken)
    {
        return CreatedAtAction(nameof(GetTenantSubscriptions),
            await mediator.SendCommandAsync<CreateTenantSubscriptionCommand, Response<TenantSubscriptionDto>>(
                new CreateTenantSubscriptionCommand(request), cancellationToken));
    }

    [HttpPut("{id}")]
    [Authorize(Policy = ApplicationTenantSubscriptionPermissions.Edit)]
    [ProducesResponseType(typeof(Response<TenantSubscriptionDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateTenantSubscription(Guid id, [FromBody] UpdateTenantSubscriptionRequest request, CancellationToken cancellationToken)
    {
        if (id != request.Id)
        {
            return BadRequest("Id is not valid.");
        }

        return Ok(await mediator.SendCommandAsync<UpdateTenantSubscriptionCommand, Response<TenantSubscriptionDto>>(
            new UpdateTenantSubscriptionCommand(request), cancellationToken));
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = ApplicationTenantSubscriptionPermissions.Delete)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTenantSubscription(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await mediator.SendCommandAsync<DeleteTenantSubscriptionCommand, Response>(
            new DeleteTenantSubscriptionCommand(id), cancellationToken));
    }
}
