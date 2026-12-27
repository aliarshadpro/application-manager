using AliArshadPro.ApplicationManager.Application.Proxy.Commands;
using AliArshadPro.ApplicationManager.Application.Proxy.Dto;
using AliArshadPro.ApplicationManager.Application.Proxy.Queries;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Identity.Permissions;

namespace AliArshadPro.ApplicationManager.Api.Controllers.Admin;

[ApiController]
[Route("api/v1/proxy/routes")]
[Authorize(Policy = ApplicationProxyPermissions.RouteList)]
public sealed class ProxyRoutesController(
    IMediator mediator,
    Services.IProxyRefreshNotifier refreshNotifier) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(Response<List<ProxyRouteDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRoutes(CancellationToken cancellationToken)
        => Ok(await mediator.SendQueryAsync<GetProxyRoutesQuery, Response<List<ProxyRouteDto>>>(new GetProxyRoutesQuery(), cancellationToken));

    [HttpGet("{id:guid}")]
    [Authorize(Policy = ApplicationProxyPermissions.RouteView)]
    [ProducesResponseType(typeof(Response<ProxyRouteDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetRoute(Guid id, CancellationToken cancellationToken)
    {
        var response = await mediator.SendQueryAsync<GetProxyRouteQuery, Response<ProxyRouteDto>>(new GetProxyRouteQuery(id), cancellationToken);
        if (!response.IsSuccess) return NotFound(response);
        return Ok(response);
    }

    [HttpPost]
    [Authorize(Policy = ApplicationProxyPermissions.RouteCreate)]
    [ProducesResponseType(typeof(Response<ProxyRouteDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateRoute(
        [FromBody] CreateProxyRouteRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }
        var created = await mediator.SendCommandAsync<CreateProxyRouteCommand, Response<ProxyRouteDto>>(new CreateProxyRouteCommand(new CreateProxyRouteRequest
        {
            RouteKey = request.RouteKey,
            ClusterId = request.ClusterId,
            MatchPath = request.MatchPath,
            Methods = request.Methods,
            PathPrefixToRemove = request.PathPrefixToRemove,
            Order = request.Order,
            IsPublished = request.IsPublished
        }), cancellationToken);
        if (!created.IsSuccess) return ValidationProblem(title: created.Message);
        await refreshNotifier.NotifyRefreshAsync(cancellationToken);
        return CreatedAtAction(nameof(GetRoute), new { id = created.Result!.Id }, created);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = ApplicationProxyPermissions.RouteEdit)]
    [ProducesResponseType(typeof(Response<ProxyRouteDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateRoute(
        Guid id,
        [FromBody] UpdateProxyRouteRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }
        var updated = await mediator.SendCommandAsync<UpdateProxyRouteCommand, Response<ProxyRouteDto>>(new UpdateProxyRouteCommand(id, new UpdateProxyRouteRequest
        {
            RouteKey = request.RouteKey,
            ServiceId = request.ServiceId,
            ClusterId = request.ClusterId,
            MatchPath = request.MatchPath,
            Methods = request.Methods,
            PathPrefixToRemove = request.PathPrefixToRemove,
            Order = request.Order,
            IsPublished = request.IsPublished
        }), cancellationToken);
        if (!updated.IsSuccess) return Ok(updated);
        await refreshNotifier.NotifyRefreshAsync(cancellationToken);
        return Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = ApplicationProxyPermissions.RouteDelete)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
    public async Task<IActionResult> DeleteRoute(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await mediator.SendCommandAsync<DeleteProxyRouteCommand, Response>(new DeleteProxyRouteCommand(id), cancellationToken);
        if (deleted.IsSuccess)
        {
            await refreshNotifier.NotifyRefreshAsync(cancellationToken);
        }
        return Ok(deleted);
    }
}
