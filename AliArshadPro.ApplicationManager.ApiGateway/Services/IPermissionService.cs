using AliArshadPro.ApplicationManager.Common.Enums;
using AliArshadPro.ApplicationManager.Domain.Entities;

namespace AliArshadPro.ApplicationManager.ApiGateway.Services;

public interface IPermissionService
{
    Task<Dictionary<string, Permission>> GetPermissionsByNamesAsync(IEnumerable<string> permissionNames);

    /// <summary>
    /// Active permissions mapped to an API endpoint for this HTTP verb. Throws on database errors so
    /// callers can fail closed.
    /// </summary>
    Task<IReadOnlyList<Permission>> GetMappedPermissionsAsync(HttpVerbs httpVerb);
}