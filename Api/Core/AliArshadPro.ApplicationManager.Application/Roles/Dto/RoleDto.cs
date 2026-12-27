using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Application.Permissions.Dto;
using AliArshadPro.ApplicationManager.Application.Tenants.Dto;

namespace AliArshadPro.ApplicationManager.Application.Roles.Dto;

public class RoleDto : EntityDto
{
    public string Name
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

    public ICollection<PermissionDto> Permissions
    {
        get => field;
        set => field = value;
    } = new HashSet<PermissionDto>();
}