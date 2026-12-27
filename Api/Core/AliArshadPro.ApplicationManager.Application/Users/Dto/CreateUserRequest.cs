using System.ComponentModel.DataAnnotations;

namespace AliArshadPro.ApplicationManager.Application.Users.Dto;

public class CreateUserRequest
{
    [EmailAddress]
    public string Email
    {
        get => field;
        set => field = value;
    } = null!;

    public string UserName
    {
        get => field;
        set => field = value;
    } = null!;

    public string? Password
    {
        get => field;
        set => field = value;
    }

    public string? FirstName
    {
        get => field;
        set => field = value;
    }

    public string? LastName
    {
        get => field;
        set => field = value;
    }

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

    public Guid? TenantSubscriptionId
    {
        get => field;
        set => field = value;
    }

    public string? PhoneNumber
    {
        get => field;
        set => field = value;
    }

    public bool EmailConfirmed
    {
        get => field;
        set => field = value;
    } = true;

    public List<Guid> RolesId
    {
        get => field;
        set => field = value;
    } = [];

    public List<Guid>? PermissionIds
    {
        get => field;
        set => field = value;
    }
}
