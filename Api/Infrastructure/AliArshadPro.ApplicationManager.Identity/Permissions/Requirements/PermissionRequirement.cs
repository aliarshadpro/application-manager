using Microsoft.AspNetCore.Authorization;

namespace AliArshadPro.ApplicationManager.Identity.Permissions.Requirements;

public class PermissionRequirement(string permission) : IAuthorizationRequirement
{
    public string Permission { get; private set; } = permission;
}