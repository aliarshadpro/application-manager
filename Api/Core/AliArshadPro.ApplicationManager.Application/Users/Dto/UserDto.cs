using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Application.Permissions.Dto;
using AliArshadPro.ApplicationManager.Application.Roles.Dto;
using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Dto;
using AliArshadPro.ApplicationManager.Application.Tenants.Dto;
using AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Dto;

namespace AliArshadPro.ApplicationManager.Application.Users.Dto;

public class UserDto : EntityDto
{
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

    public Guid TenantId
    {
        get => field;
        set => field = value;
    }

    [MapperIgnore]
    public TenantDto? Tenant
    {
        get => field;
        set => field = value;
    } = null!;

    public Guid? TenantSubscriptionId
    {
        get => field;
        set => field = value;
    }

    [MapperIgnore]
    public TenantSubscriptionDto? TenantSubscription
    {
        get => field;
        set => field = value;
    }

    [MapperIgnore]
    public SubscriptionPlanDto? SubscriptionPlan
    {
        get => field;
        set => field = value;
    }

    public List<PermissionDto> Permissions
    {
        get => field;
        set => field = value;
    } = [];

    public DateTime? LastLogin
    {
        get => field;
        set => field = value;
    }

    public string UserName
    {
        get => field;
        set => field = value;
    } = null!;

    public string Email
    {
        get => field;
        set => field = value;
    } = null!;

    public string PhoneNumber
    {
        get => field;
        set => field = value;
    } = null!;

    public string? ProfilePicture
    {
        get => field;
        set => field = value;
    }

    public DateTime CreatedAt
    {
        get => field;
        set => field = value;
    }

    public DateTime? UpdatedAt
    {
        get => field;
        set => field = value;
    }

    public DateTime? LastPasswordChangeDate
    {
        get => field;
        set => field = value;
    }

    public bool EmailConfirmed
    {
        get => field;
        set => field = value;
    }

    public bool PhoneNumberConfirmed
    {
        get => field;
        set => field = value;
    }

    public bool TwoFactorEnabled
    {
        get => field;
        set => field = value;
    }

    public DateTimeOffset? LockoutEnd
    {
        get => field;
        set => field = value;
    }

    public bool LockoutEnabled
    {
        get => field;
        set => field = value;
    }

    public int AccessFailedCount
    {
        get => field;
        set => field = value;
    }

    public List<RoleDto> Roles
    {
        get => field;
        set => field = value;
    } = [];
}
