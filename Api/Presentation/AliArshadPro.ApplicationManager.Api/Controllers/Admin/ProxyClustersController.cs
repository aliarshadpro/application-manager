using AliArshadPro.ApplicationManager.Application.Proxy.Commands;
using AliArshadPro.ApplicationManager.Application.Proxy.Dto;
using AliArshadPro.ApplicationManager.Application.Proxy.Queries;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Identity.Permissions;

namespace AliArshadPro.ApplicationManager.Api.Controllers.Admin;

[ApiController]
[Route("api/v1/proxy/clusters")]
[Authorize(Policy = ApplicationProxyPermissions.ClusterList)]
public sealed class ProxyClustersController(
    IMediator mediator,
    Services.IProxyRefreshNotifier refreshNotifier) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(Response<List<ClusterDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetClusters(CancellationToken cancellationToken)
        => Ok(await mediator.SendQueryAsync<GetProxyClustersQuery, Response<List<ClusterDto>>>(new GetProxyClustersQuery(), cancellationToken));

    [HttpGet("{id:guid}")]
    [Authorize(Policy = ApplicationProxyPermissions.ClusterView)]
    [ProducesResponseType(typeof(Response<ClusterDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCluster(Guid id, CancellationToken cancellationToken)
    {
        var response = await mediator.SendQueryAsync<GetProxyClusterQuery, Response<ClusterDto>>(new GetProxyClusterQuery(id), cancellationToken);
        if (!response.IsSuccess) return NotFound(response);
        return Ok(response);
    }

    [HttpPost]
    [Authorize(Policy = ApplicationProxyPermissions.ClusterCreate)]
    [ProducesResponseType(typeof(Response<ClusterDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateCluster(
        [FromBody] CreateClusterRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }
        var created = await mediator.SendCommandAsync<CreateProxyClusterCommand, Response<ClusterDto>>(new CreateProxyClusterCommand(new CreateClusterRequest
        {
            Name = request.Name,
            DestinationAddress = request.DestinationAddress,
            SwaggerPrefixPath = request.SwaggerPrefixPath,
            SwaggerMetadataPath = request.SwaggerMetadataPath,
            ExposeSwagger = request.ExposeSwagger
        }), cancellationToken);
        if (!created.IsSuccess) return ValidationProblem(title: created.Message);
        await refreshNotifier.NotifyRefreshAsync(cancellationToken);
        return CreatedAtAction(nameof(GetCluster), new { id = created.Result!.Id }, created);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = ApplicationProxyPermissions.ClusterEdit)]
    [ProducesResponseType(typeof(Response<ClusterDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateCluster(
        Guid id,
        [FromBody] UpdateClusterRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }
        var updated = await mediator.SendCommandAsync<UpdateProxyClusterCommand, Response<ClusterDto>>(new UpdateProxyClusterCommand(id, new UpdateClusterRequest
        {
            Name = request.Name,
            DestinationAddress = request.DestinationAddress,
            SwaggerPrefixPath = request.SwaggerPrefixPath,
            SwaggerMetadataPath = request.SwaggerMetadataPath,
            ExposeSwagger = request.ExposeSwagger
        }), cancellationToken);
        if (!updated.IsSuccess) return Ok(updated);
        await refreshNotifier.NotifyRefreshAsync(cancellationToken);
        return Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = ApplicationProxyPermissions.ClusterDelete)]
    [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
    public async Task<IActionResult> DeleteCluster(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await mediator.SendCommandAsync<DeleteProxyClusterCommand, Response>(new DeleteProxyClusterCommand(id), cancellationToken);
        if (deleted.IsSuccess)
        {
            await refreshNotifier.NotifyRefreshAsync(cancellationToken);
        }
        return Ok(deleted);
    }
}
