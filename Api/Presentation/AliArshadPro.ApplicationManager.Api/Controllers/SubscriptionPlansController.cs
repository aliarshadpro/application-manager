using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Commands;
using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Dto;
using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Queries;
using AliArshadPro.ApplicationManager.Common.Models.Requests;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Identity.Permissions;

namespace AliArshadPro.ApplicationManager.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public sealed class SubscriptionPlansController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = ApplicationSubscriptionPlanPermissions.List)]
    [ProducesResponseType(typeof(Response<PagedResponse<SubscriptionPlanDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSubscriptionPlans([FromQuery] Request pagedRequest, CancellationToken cancellationToken)
    {
        return Ok(await mediator.SendQueryAsync<GetSubscriptionPlansQuery, Response<PagedResponse<SubscriptionPlanDto>>>(new GetSubscriptionPlansQuery(pagedRequest), cancellationToken));
    }

    [HttpGet("{id}")]
    [Authorize(Policy = ApplicationSubscriptionPlanPermissions.View)]
    [ProducesResponseType(typeof(Response<SubscriptionPlanDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSubscriptionPlan(Guid id, CancellationToken cancellationToken)
    {
        var response = await mediator.SendQueryAsync<GetSubscriptionPlanQuery, Response<SubscriptionPlanDto>>(new GetSubscriptionPlanQuery(id), cancellationToken);
        if (!response.IsSuccess) return NotFound(response);
        return Ok(response);
    }

    [HttpPost]
    [Authorize(Policy = ApplicationSubscriptionPlanPermissions.Create)]
    [ProducesResponseType(typeof(Response<SubscriptionPlanDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateSubscriptionPlan([FromBody] CreateSubscriptionPlanRequest request,
        CancellationToken cancellationToken)
    {
        return CreatedAtAction(nameof(GetSubscriptionPlans),
            await mediator.SendCommandAsync<CreateSubscriptionPlanCommand, Response<SubscriptionPlanDto>>(new CreateSubscriptionPlanCommand(request), cancellationToken));
    }

    [HttpPut("{id}")]
    [Authorize(Policy = ApplicationSubscriptionPlanPermissions.Edit)]
    [ProducesResponseType(typeof(Response<SubscriptionPlanDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateSubscriptionPlan(Guid id, [FromBody] UpdateSubscriptionPlanRequest request,
        CancellationToken cancellationToken)
    {
        if (id != request.Id)
        {
            return BadRequest("Id is not valid.");
        }

        return Ok(await mediator.SendCommandAsync<UpdateSubscriptionPlanCommand, Response<SubscriptionPlanDto>>(new UpdateSubscriptionPlanCommand(request), cancellationToken));
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = ApplicationSubscriptionPlanPermissions.Delete)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteSubscriptionPlan(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await mediator.SendCommandAsync<DeleteSubscriptionPlanCommand, Response>(new DeleteSubscriptionPlanCommand(id), cancellationToken));
    }
}
