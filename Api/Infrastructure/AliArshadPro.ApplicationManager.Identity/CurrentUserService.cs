using System.Security.Claims;
using AliArshadPro.ApplicationManager.Common.Interfaces.Authentication;
using Microsoft.AspNetCore.Http;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace AliArshadPro.ApplicationManager.Identity;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    private string UserIdentifier =>
        httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier) ??
        httpContextAccessor.HttpContext?.User?.FindFirstValue(Claims.Subject) ??
        string.Empty;
    public Guid UserId => string.IsNullOrWhiteSpace(UserIdentifier) ? Guid.Empty : Guid.Parse(UserIdentifier);
    public bool IsAuthenticated => !string.IsNullOrWhiteSpace(UserIdentifier);
}
