using System.Collections.Immutable;
using System.Security.Claims;
using System.Text.RegularExpressions;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace AliArshadPro.ApplicationManager.Api.Controllers;

[ApiController]
public class AuthorizationController(
    IOpenIddictApplicationManager applicationManager,
    SignInManager<ApplicationUser> signInManager,
    UserManager<ApplicationUser> userManager,
    ApplicationDbContext dbContext)
    : ControllerBase
{
    [HttpPost("~/connect/token"), Produces("application/json")]
    [IgnoreAntiforgeryToken]
    [AllowAnonymous]
    public async Task<IActionResult> Exchange()
    {
        var request = HttpContext.GetOpenIddictServerRequest();
        if (request == null)
        {
            return BadRequest("Invalid OpenIddict request.");
        }

        if (request.IsClientCredentialsGrantType())
        {
            if (string.IsNullOrWhiteSpace(request.ClientId))
            {
                return BadRequest("ClientId is required.");
            }

            var application = await applicationManager.FindByClientIdAsync(request.ClientId) ??
                              throw new InvalidOperationException("The application cannot be found.");

            var identity = new ClaimsIdentity(
                TokenValidationParameters.DefaultAuthenticationType,
                Claims.Name,
                Claims.Role);

            identity.SetClaim(Claims.Subject, await applicationManager.GetClientIdAsync(application) ?? string.Empty);
            identity.SetClaim(Claims.Name, await applicationManager.GetDisplayNameAsync(application) ?? string.Empty);

            identity.SetDestinations(static claim => claim.Type switch
            {
                Claims.Name when (claim.Subject?.HasScope(Scopes.Profile) ?? false)
                    => new[] { Destinations.AccessToken, Destinations.IdentityToken },
                _ => new[] { Destinations.AccessToken }
            });

            return SignIn(new ClaimsPrincipal(identity), OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        }

        if (request.IsPasswordGrantType())
        {
            var userName = request.Username ?? string.Empty;
            var user = Regex.IsMatch(userName,
                @"\A(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)\Z",
                RegexOptions.IgnoreCase)
                ? await userManager.FindByEmailAsync(userName)
                : await userManager.FindByNameAsync(userName);

            if (user == null)
            {
            var properties = new AuthenticationProperties(new Dictionary<string, string?>
            {
                [OpenIddictServerAspNetCoreConstants.Properties.Error] = Errors.InvalidGrant,
                [OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] =
                    "The username/password couple is invalid."
            });

                return Forbid(properties, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
            }

            if (request.Password == null)
            {
                var properties = new AuthenticationProperties(new Dictionary<string, string?>
                {
                    [OpenIddictServerAspNetCoreConstants.Properties.Error] = Errors.InvalidGrant,
                    [OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] =
                        "The username/password couple is invalid."
                });

                return Forbid(properties, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
            }

            var result = await signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
            if (!result.Succeeded)
            {
                var properties = new AuthenticationProperties(new Dictionary<string, string?>
                {
                    [OpenIddictServerAspNetCoreConstants.Properties.Error] = Errors.InvalidGrant,
                    [OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] =
                        "The username/password couple is invalid."
                });

                return Forbid(properties, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
            }

            var identity = new ClaimsIdentity(
                authenticationType: TokenValidationParameters.DefaultAuthenticationType,
                nameType: Claims.Name,
                roleType: Claims.Role);

            // Add standard claims
            identity.SetClaim(Claims.Subject, await userManager.GetUserIdAsync(user) ?? string.Empty)
                    .SetClaim(Claims.Email, await userManager.GetEmailAsync(user) ?? string.Empty)
                    .SetClaim(Claims.Name, await userManager.GetUserNameAsync(user) ?? string.Empty)
                    .SetClaim(Claims.PreferredUsername, await userManager.GetUserNameAsync(user) ?? string.Empty)
                    .SetClaim(ClaimTypes.NameIdentifier, await userManager.GetUserIdAsync(user) ?? string.Empty);

            // Add roles
            var roles = await userManager.GetRolesAsync(user);
            identity.SetClaims(Claims.Role, [.. roles]);

            //// CRITICAL: Fetch and add permissions
            //var permissions = await GetAllUserPermissionsAsync(user);

            //// Add each permission as a separate "permission" claim
            //foreach (var permission in permissions)
            //{
            //    identity.AddClaim(new Claim("permission", permission));
            //}

            identity.SetClaims("permissions", [.. await GetAllUserPermissionsAsync(user)], Destinations.AccessToken);

            // Set scopes
            identity.SetScopes(request.GetScopes());
            identity.SetResources("resource"); // Audience

            // Set destinations for all claims
            identity.SetDestinations(GetDestinations);

            // Update last login
            await UpdateLastLogin(user);

            return SignIn(new ClaimsPrincipal(identity), OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        }

        if (request.IsRefreshTokenGrantType())
        {
            var result = await HttpContext.AuthenticateAsync(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
            if (result.Principal == null)
            {
                var properties = new AuthenticationProperties(new Dictionary<string, string?>
                {
                    [OpenIddictServerAspNetCoreConstants.Properties.Error] = Errors.InvalidGrant,
                    [OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] =
                        "The refresh token is no longer valid."
                });

                return Forbid(properties, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
            }

            var subject = result.Principal.GetClaim(Claims.Subject);
            if (string.IsNullOrWhiteSpace(subject))
            {
                var properties = new AuthenticationProperties(new Dictionary<string, string?>
                {
                    [OpenIddictServerAspNetCoreConstants.Properties.Error] = Errors.InvalidGrant,
                    [OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] =
                        "The refresh token is no longer valid."
                });

                return Forbid(properties, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
            }

            var user = await userManager.FindByIdAsync(subject);
            if (user == null)
            {
                var properties = new AuthenticationProperties(new Dictionary<string, string?>
                {
                    [OpenIddictServerAspNetCoreConstants.Properties.Error] = Errors.InvalidGrant,
                    [OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] =
                        "The refresh token is no longer valid."
                });

                return Forbid(properties, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
            }

            if (!await signInManager.CanSignInAsync(user))
            {
                var properties = new AuthenticationProperties(new Dictionary<string, string?>
                {
                    [OpenIddictServerAspNetCoreConstants.Properties.Error] = Errors.InvalidGrant,
                    [OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] =
                        "The user is no longer allowed to sign in."
                });

                return Forbid(properties, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
            }

            var identity = new ClaimsIdentity(result.Principal.Claims,
                authenticationType: TokenValidationParameters.DefaultAuthenticationType,
                nameType: Claims.Name,
                roleType: Claims.Role);

            // Update claims
            identity.SetClaim(Claims.Subject, await userManager.GetUserIdAsync(user) ?? string.Empty)
                    .SetClaim(Claims.Email, await userManager.GetEmailAsync(user) ?? string.Empty)
                    .SetClaim(Claims.Name, await userManager.GetUserNameAsync(user) ?? string.Empty)
                    .SetClaim(ClaimTypes.NameIdentifier, await userManager.GetUserIdAsync(user) ?? string.Empty);

            // Update roles
            var roles = await userManager.GetRolesAsync(user);
            identity.SetClaims(Claims.Role, roles.ToImmutableArray());

            // CRITICAL: Refresh permissions
            var permissions = await GetAllUserPermissionsAsync(user);

            // Remove old permission claims
            var oldPermissionClaims = identity.Claims
                .Where(c => c.Type == "permission")
                .ToList();
            foreach (var claim in oldPermissionClaims)
            {
                identity.RemoveClaim(claim);
            }

            // Add updated permissions
            foreach (var permission in permissions)
            {
                identity.AddClaim(new Claim("permission", permission));
            }

            identity.SetDestinations(GetDestinations);

            await UpdateLastLogin(user);

            return SignIn(new ClaimsPrincipal(identity), OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        }

        throw new NotImplementedException("The specified grant type is not implemented.");
    }

    private static IEnumerable<string> GetDestinations(Claim claim)
    {
        var subject = claim.Subject;
        if (subject == null)
        {
            yield return Destinations.AccessToken;
            yield break;
        }

        switch (claim.Type)
        {
            case Claims.Name:
            case ClaimTypes.Name:
                yield return Destinations.AccessToken;
                if (subject.HasScope(Scopes.Profile))
                    yield return Destinations.IdentityToken;
                yield break;

            case Claims.Email:
                yield return Destinations.AccessToken;
                if (subject.HasScope(Scopes.Email))
                    yield return Destinations.IdentityToken;
                yield break;

            case Claims.Role:
                yield return Destinations.AccessToken;
                if (subject.HasScope(Scopes.Roles))
                    yield return Destinations.IdentityToken;
                yield break;

            case "permission":
            case "permissions":
                // Always include permissions in access token
                yield return Destinations.AccessToken;
                yield break;

            case Claims.Subject:
            case ClaimTypes.NameIdentifier:
                yield return Destinations.AccessToken;
                yield return Destinations.IdentityToken;
                yield break;

            // Never include the security stamp
            case "AspNet.Identity.SecurityStamp":
                yield break;

            default:
                yield return Destinations.AccessToken;
                yield break;
        }
    }

    private async Task UpdateLastLogin(ApplicationUser user)
    {
        user.LastLogin = DateTime.UtcNow;
        await userManager.UpdateAsync(user);
    }

    /// <summary>
    /// Gets all permissions for a user - combines role permissions and direct user permissions
    /// </summary>
    private async Task<List<string>> GetAllUserPermissionsAsync(ApplicationUser user)
    {
        var allPermissions = new HashSet<string>();

        // Load user with permissions
        await dbContext.Entry(user)
            .Collection(u => u.Permissions)
            .LoadAsync();

        // Get direct user permissions
        foreach (var permission in user.Permissions)
        {
            allPermissions.Add(permission.Value);
        }

        // Get permissions from user roles
        var userRoles = await userManager.GetRolesAsync(user);
        if (userRoles.Any())
        {
            var rolePermissions = await dbContext.Roles
                .Where(r => userRoles.Contains(r.Name!) && r.TenantId == user.TenantId)
                .Include(r => r.Permissions)
                .SelectMany(r => r.Permissions)
                .Select(p => p.Value)
                .ToListAsync();

            foreach (var permission in rolePermissions)
            {
                allPermissions.Add(permission);
            }
        }

        return allPermissions.ToList();
    }
}
