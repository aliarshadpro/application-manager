using AliArshadPro.ApplicationManager.Application.Permissions.Dto;
using AliArshadPro.ApplicationManager.Domain.Entities;

namespace AliArshadPro.ApplicationManager.Application.Mappings;

[Mapper(UseDeepCloning = true)]
public partial class PermissionMapper
{
    [MapperIgnoreSource(nameof(Permission.Service))]
    [MapperIgnoreSource(nameof(Permission.CreatedDate))]
    [MapperIgnoreSource(nameof(Permission.CreatedBy))]
    [MapperIgnoreSource(nameof(Permission.ModifiedDate))]
    [MapperIgnoreSource(nameof(Permission.ModifiedBy))]
    [MapperIgnoreSource(nameof(Permission.RolePermissions))]
    [MapperIgnoreSource(nameof(Permission.UserPermissions))]
    [MapperIgnoreTarget(nameof(PermissionDto.RolePermissions))]
    [MapperIgnoreTarget(nameof(PermissionDto.UserPermissions))]
    public partial PermissionDto PermissionToPermissionDto(Permission permission);

    [MapperIgnoreTarget(nameof(Permission.Service))]
    [MapperIgnoreTarget(nameof(Permission.RolePermissions))]
    [MapperIgnoreTarget(nameof(Permission.UserPermissions))]
    [MapperIgnoreTarget(nameof(Permission.CreatedDate))]
    [MapperIgnoreTarget(nameof(Permission.CreatedBy))]
    [MapperIgnoreTarget(nameof(Permission.ModifiedDate))]
    [MapperIgnoreTarget(nameof(Permission.ModifiedBy))]
    [MapperIgnoreSource(nameof(PermissionDto.RolePermissions))]
    [MapperIgnoreSource(nameof(PermissionDto.UserPermissions))]
    public partial Permission PermissionDtoToPermission(PermissionDto permissionDto);

    [MapperIgnoreTarget(nameof(Permission.Id))]
    [MapperIgnoreTarget(nameof(Permission.IsActive))]
    [MapperIgnoreTarget(nameof(Permission.IsDeleted))]
    [MapperIgnoreTarget(nameof(Permission.Service))]
    [MapperIgnoreTarget(nameof(Permission.RolePermissions))]
    [MapperIgnoreTarget(nameof(Permission.UserPermissions))]
    [MapperIgnoreTarget(nameof(Permission.CreatedDate))]
    [MapperIgnoreTarget(nameof(Permission.CreatedBy))]
    [MapperIgnoreTarget(nameof(Permission.ModifiedDate))]
    [MapperIgnoreTarget(nameof(Permission.ModifiedBy))]
    public partial Permission CreatePermissionRequestToPermission(CreatePermissionRequest createPermissionRequest);

    [MapperIgnoreTarget(nameof(Permission.IsActive))]
    [MapperIgnoreTarget(nameof(Permission.IsDeleted))]
    [MapperIgnoreTarget(nameof(Permission.Service))]
    [MapperIgnoreTarget(nameof(Permission.RolePermissions))]
    [MapperIgnoreTarget(nameof(Permission.UserPermissions))]
    [MapperIgnoreTarget(nameof(Permission.CreatedDate))]
    [MapperIgnoreTarget(nameof(Permission.CreatedBy))]
    [MapperIgnoreTarget(nameof(Permission.ModifiedDate))]
    [MapperIgnoreTarget(nameof(Permission.ModifiedBy))]
    public partial Permission UpdatePermissionRequestToPermission(UpdatePermissionRequest updatePermissionRequest);
}
