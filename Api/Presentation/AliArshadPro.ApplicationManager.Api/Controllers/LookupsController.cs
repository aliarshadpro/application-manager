using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Application.Common.Queries;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Identity.Permissions;

namespace AliArshadPro.ApplicationManager.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public sealed class LookupsController(IMediator mediator) : ControllerBase
{
    [HttpGet("tenants")]
    [Authorize(Policy = ApplicationLookupPermissions.Tenants)]
    [ProducesResponseType(typeof(Response<List<LookupDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTenants(CancellationToken cancellationToken)
    {
        return Ok(await mediator.SendQueryAsync<GetTenantsLookupQuery, Response<List<LookupDto>>>(new GetTenantsLookupQuery(), cancellationToken));
    }

    [HttpGet("roles")]
    [Authorize(Policy = ApplicationLookupPermissions.Roles)]
    [ProducesResponseType(typeof(Response<List<LookupDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRoles([FromQuery] Guid? tenantId, CancellationToken cancellationToken)
    {
        return Ok(await mediator.SendQueryAsync<GetRolesLookupQuery, Response<List<LookupDto>>>(new GetRolesLookupQuery(tenantId), cancellationToken));
    }

    [HttpGet("permissions")]
    [Authorize(Policy = ApplicationLookupPermissions.Permissions)]
    [ProducesResponseType(typeof(Response<List<LookupDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPermissions([FromQuery] Guid? serviceId, CancellationToken cancellationToken)
    {
        return Ok(await mediator.SendQueryAsync<GetPermissionsLookupQuery, Response<List<LookupDto>>>(new GetPermissionsLookupQuery(serviceId), cancellationToken));
    }

    [HttpGet("applications")]
    [Authorize(Policy = ApplicationLookupPermissions.Applications)]
    [ProducesResponseType(typeof(Response<List<LookupDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetApplications(CancellationToken cancellationToken)
    {
        return Ok(await mediator.SendQueryAsync<GetApplicationsLookupQuery, Response<List<LookupDto>>>(new GetApplicationsLookupQuery(), cancellationToken));
    }

    [HttpGet("services")]
    [Authorize(Policy = ApplicationLookupPermissions.Services)]
    [ProducesResponseType(typeof(Response<List<LookupDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetServices([FromQuery] Guid? applicationId, CancellationToken cancellationToken)
    {
        return Ok(await mediator.SendQueryAsync<GetServicesLookupQuery, Response<List<LookupDto>>>(new GetServicesLookupQuery(applicationId), cancellationToken));
    }

    [HttpGet("subscription-plans")]
    [Authorize(Policy = ApplicationLookupPermissions.SubscriptionPlans)]
    [ProducesResponseType(typeof(Response<List<LookupDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSubscriptionPlans(CancellationToken cancellationToken)
    {
        return Ok(await mediator.SendQueryAsync<GetSubscriptionPlansLookupQuery, Response<List<LookupDto>>>(new GetSubscriptionPlansLookupQuery(), cancellationToken));
    }

    [HttpGet("tenant-subscriptions")]
    [Authorize(Policy = ApplicationLookupPermissions.TenantSubscriptions)]
    [ProducesResponseType(typeof(Response<List<LookupDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTenantSubscriptions(CancellationToken cancellationToken)
    {
        return Ok(await mediator.SendQueryAsync<GetTenantSubscriptionsLookupQuery, Response<List<LookupDto>>>(new GetTenantSubscriptionsLookupQuery(), cancellationToken));
    }

    [HttpGet("permissions/grouped")]
    [Authorize(Policy = ApplicationLookupPermissions.PermissionsGrouped)]
    [ProducesResponseType(typeof(Response<List<GroupedPermissionsLookupDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetGroupedPermissions([FromQuery] bool shouldIncludeManager, CancellationToken cancellationToken)
    {
        return Ok(await mediator.SendQueryAsync<GetGroupedPermissionsLookupQuery, Response<List<GroupedPermissionsLookupDto>>>(new GetGroupedPermissionsLookupQuery(shouldIncludeManager), cancellationToken));
    }

    [HttpGet("services/grouped")]
    [Authorize(Policy = ApplicationLookupPermissions.ServicesGrouped)]
    [ProducesResponseType(typeof(Response<List<GroupedServicesLookupDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetGroupedServices(CancellationToken cancellationToken)
    {
        return Ok(await mediator.SendQueryAsync<GetGroupedServicesLookupQuery, Response<List<GroupedServicesLookupDto>>>(new GetGroupedServicesLookupQuery(), cancellationToken));
    }
}
