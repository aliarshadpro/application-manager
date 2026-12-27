using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Application.Roles.Dto;
using AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Dto;
using AliArshadPro.ApplicationManager.Application.Users.Dto;

namespace AliArshadPro.ApplicationManager.Application.Tenants.Dto;

public class TenantDto : EntityDto
{
    public string OrganizationName
    {
        get => field;
        set => field = value;
    } = null!;

    public string Url
    {
        get => field;
        set => field = value;
    } = null!;

    public Dictionary<object, object> Configurations
    {
        get => field;
        set => field = value;
    } = new();

    public virtual ICollection<UserDto> Users
    {
        get => field;
        set => field = value;
    } = new List<UserDto>();

    public virtual ICollection<RoleDto> Roles
    {
        get => field;
        set => field = value;
    } = new List<RoleDto>();

    public virtual ICollection<TenantSubscriptionDto> TenantSubscriptions
    {
        get => field;
        set => field = value;
    } = new List<TenantSubscriptionDto>();
}
