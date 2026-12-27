using AliArshadPro.ApplicationManager.Application.Roles.Dto;
using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Dto;
using AliArshadPro.ApplicationManager.Application.Tenants.Dto;
using AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Dto;

namespace AliArshadPro.ApplicationManager.Application.Users.Dto;

public class CurrentUserDto
{
    public Guid Id
    {
        get => field;
        set => field = value;
    } = Guid.Empty!;

    public string? FirstName
    {
        get => field;
        set => field = value;
    } = null!;

    public string? LastName
    {
        get => field;
        set => field = value;
    } = null!;

    public string DisplayName
    {
        get => field;
        set => field = value;
    } = null!;

    public string? PhoneNumber
    {
        get => field;
        set => field = value;
    }

    public string Username
    {
        get => field;
        set => field = value;
    } = null!;

    public string Email
    {
        get => field;
        set => field = value;
    } = null!;

    public DateTime LastLogin
    {
        get => field;
        set => field = value;
    }

    public DateTime DateJoined
    {
        get => field;
        set => field = value;
    }

    public Guid TenantId
    {
        get => field;
        set => field = value;
    }

    public TenantDto Tenant
    {
        get => field;
        set => field = value;
    } = null!;

    public Guid? TenantSubscriptionId
    {
        get => field;
        set => field = value;
    }

    public TenantSubscriptionDto? TenantSubscription
    {
        get => field;
        set => field = value;
    }

    public SubscriptionPlanDto? SubscriptionPlan
    {
        get => field;
        set => field = value;
    }

    public ICollection<RoleDto> Roles
    {
        get => field;
        set => field = value;
    } = new HashSet<RoleDto>();

    public ICollection<string> Permissions
    {
        get => field;
        set => field = value;
    } = new HashSet<string>();

    public virtual bool EmailConfirmed
    {
        get => field;
        set => field = value;
    }

    public virtual bool TwoFactorEnabled
    {
        get => field;
        set => field = value;
    }

    public virtual DateTimeOffset? LockoutEnd
    {
        get => field;
        set => field = value;
    }

    public virtual bool LockoutEnabled
    {
        get => field;
        set => field = value;
    }

    public virtual int AccessFailedCount
    {
        get => field;
        set => field = value;
    }
}
