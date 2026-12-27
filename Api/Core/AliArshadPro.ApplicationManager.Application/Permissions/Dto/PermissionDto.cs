using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Application.Roles.Dto;
using AliArshadPro.ApplicationManager.Application.Services.Dto;
using AliArshadPro.ApplicationManager.Application.Users.Dto;
using AliArshadPro.ApplicationManager.Common.Enums;

namespace AliArshadPro.ApplicationManager.Application.Permissions.Dto;

public class PermissionDto : EntityDto
{
    public string Name
    {
        get => field;
        set => field = value;
    } = null!;

    public Guid ServiceId
    {
        get => field;
        set => field = value;
    }

    [MapperIgnore]
    public ServiceDto Service
    {
        get => field;
        set => field = value;
    } = null!;

    public string Value
    {
        get => field;
        set => field = value;
    } = null!;

    public string ApiEndpoint
    {
        get => field;
        set => field = value;
    } = null!;

    public HttpVerbs HttpVerb
    {
        get => field;
        set => field = value;
    }

    public virtual ICollection<RoleDto> RolePermissions
    {
        get => field;
        set => field = value;
    } = new HashSet<RoleDto>();

    public virtual ICollection<UserDto> UserPermissions
    {
        get => field;
        set => field = value;
    } = new HashSet<UserDto>();
}