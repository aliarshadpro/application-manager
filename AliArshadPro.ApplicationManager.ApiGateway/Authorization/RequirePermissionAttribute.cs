using Microsoft.AspNetCore.Authorization;

namespace AliArshadPro.ApplicationManager.ApiGateway.Authorization;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public class RequirePermissionAttribute(string permission) : AuthorizeAttribute("authenticated")
{
    public string Permission { get; } = permission ?? throw new ArgumentNullException(nameof(permission));
}