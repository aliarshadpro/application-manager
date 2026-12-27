using AliArshadPro.ApplicationManager.Application.Roles.Dto;
using AliArshadPro.ApplicationManager.Domain.Entities;

namespace AliArshadPro.ApplicationManager.Application.Mappings;

[Mapper(UseDeepCloning = true)]
public partial class RoleMapper
{
    [UseMapper]
    private readonly PermissionMapper _permissionMapper = new();

    [MapperIgnoreSource(nameof(ApplicationRole.Tenant))]
    [MapperIgnoreSource(nameof(ApplicationRole.CreatedDate))]
    [MapperIgnoreSource(nameof(ApplicationRole.CreatedBy))]
    [MapperIgnoreSource(nameof(ApplicationRole.ModifiedDate))]
    [MapperIgnoreSource(nameof(ApplicationRole.ModifiedBy))]
    [MapperIgnoreSource(nameof(ApplicationRole.NormalizedName))]
    [MapperIgnoreSource(nameof(ApplicationRole.ConcurrencyStamp))]
    public partial RoleDto ApplicationRoleToRoleDto(ApplicationRole applicationRole);

    [MapperIgnoreTarget(nameof(ApplicationRole.Tenant))]
    [MapperIgnoreTarget(nameof(ApplicationRole.CreatedDate))]
    [MapperIgnoreTarget(nameof(ApplicationRole.CreatedBy))]
    [MapperIgnoreTarget(nameof(ApplicationRole.ModifiedDate))]
    [MapperIgnoreTarget(nameof(ApplicationRole.ModifiedBy))]
    [MapperIgnoreTarget(nameof(ApplicationRole.NormalizedName))]
    [MapperIgnoreTarget(nameof(ApplicationRole.ConcurrencyStamp))]
    public partial ApplicationRole RoleDtoToApplicationRole(RoleDto roleDto);

    [MapperIgnoreTarget(nameof(ApplicationRole.Permissions))]
    [MapperIgnoreTarget(nameof(ApplicationRole.Tenant))]
    [MapperIgnoreTarget(nameof(ApplicationRole.Id))]
    [MapperIgnoreTarget(nameof(ApplicationRole.IsActive))]
    [MapperIgnoreTarget(nameof(ApplicationRole.IsDeleted))]
    [MapperIgnoreTarget(nameof(ApplicationRole.CreatedDate))]
    [MapperIgnoreTarget(nameof(ApplicationRole.CreatedBy))]
    [MapperIgnoreTarget(nameof(ApplicationRole.ModifiedDate))]
    [MapperIgnoreTarget(nameof(ApplicationRole.ModifiedBy))]
    [MapperIgnoreTarget(nameof(ApplicationRole.NormalizedName))]
    [MapperIgnoreTarget(nameof(ApplicationRole.ConcurrencyStamp))]
    [MapperIgnoreSource(nameof(CreateRoleRequest.PermissionIds))]
    public partial ApplicationRole CreateRoleRequestToApplicationRole(CreateRoleRequest createRoleRequest);

    [MapperIgnoreSource(nameof(UpdateRoleRequest.PermissionIds))]
    [MapperIgnoreTarget(nameof(ApplicationRole.Permissions))]
    [MapperIgnoreTarget(nameof(ApplicationRole.Tenant))]
    [MapperIgnoreTarget(nameof(ApplicationRole.IsActive))]
    [MapperIgnoreTarget(nameof(ApplicationRole.IsDeleted))]
    [MapperIgnoreTarget(nameof(ApplicationRole.CreatedDate))]
    [MapperIgnoreTarget(nameof(ApplicationRole.CreatedBy))]
    [MapperIgnoreTarget(nameof(ApplicationRole.ModifiedDate))]
    [MapperIgnoreTarget(nameof(ApplicationRole.ModifiedBy))]
    [MapperIgnoreTarget(nameof(ApplicationRole.NormalizedName))]
    [MapperIgnoreTarget(nameof(ApplicationRole.ConcurrencyStamp))]
    public partial ApplicationRole UpdateRoleRequestToApplicationRole(UpdateRoleRequest updateRoleRequest);
}
