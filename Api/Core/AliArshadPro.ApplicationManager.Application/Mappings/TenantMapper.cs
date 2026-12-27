using AliArshadPro.ApplicationManager.Application.Tenants.Dto;
using AliArshadPro.ApplicationManager.Domain.Entities;

namespace AliArshadPro.ApplicationManager.Application.Mappings;

[Mapper(UseDeepCloning = true)]
public partial class TenantMapper
{
    [UseMapper]
    private readonly UserMapper _userMapper = new();

    [UseMapper]
    private readonly RoleMapper _roleMapper = new();

    [UseMapper]
    private readonly TenantSubscriptionMapper _tenantSubscriptionMapper = new();

    [MapperIgnoreSource(nameof(Tenant.CreatedDate))]
    [MapperIgnoreSource(nameof(Tenant.CreatedBy))]
    [MapperIgnoreSource(nameof(Tenant.ModifiedDate))]
    [MapperIgnoreSource(nameof(Tenant.ModifiedBy))]
    public partial TenantDto TenantToTenantDto(Tenant tenant);

    [MapperIgnoreTarget(nameof(Tenant.CreatedDate))]
    [MapperIgnoreTarget(nameof(Tenant.CreatedBy))]
    [MapperIgnoreTarget(nameof(Tenant.ModifiedDate))]
    [MapperIgnoreTarget(nameof(Tenant.ModifiedBy))]
    [MapperIgnoreTarget(nameof(Tenant.Users))]
    [MapperIgnoreTarget(nameof(Tenant.Roles))]
    [MapperIgnoreTarget(nameof(Tenant.TenantSubscriptions))]
    [MapperIgnoreSource(nameof(TenantDto.Users))]
    [MapperIgnoreSource(nameof(TenantDto.Roles))]
    [MapperIgnoreSource(nameof(TenantDto.TenantSubscriptions))]
    public partial Tenant TenantDtoToTenant(TenantDto tenantDto);

    [MapperIgnoreTarget(nameof(Tenant.Id))]
    [MapperIgnoreTarget(nameof(Tenant.IsActive))]
    [MapperIgnoreTarget(nameof(Tenant.IsDeleted))]
    [MapperIgnoreTarget(nameof(Tenant.Configurations))]
    [MapperIgnoreTarget(nameof(Tenant.Users))]
    [MapperIgnoreTarget(nameof(Tenant.Roles))]
    [MapperIgnoreTarget(nameof(Tenant.TenantSubscriptions))]
    [MapperIgnoreTarget(nameof(Tenant.CreatedDate))]
    [MapperIgnoreTarget(nameof(Tenant.CreatedBy))]
    [MapperIgnoreTarget(nameof(Tenant.ModifiedDate))]
    [MapperIgnoreTarget(nameof(Tenant.ModifiedBy))]
    public partial Tenant CreateTenantRequestToTenant(CreateTenantRequest createTenantRequest);

    [MapperIgnoreTarget(nameof(Tenant.IsActive))]
    [MapperIgnoreTarget(nameof(Tenant.IsDeleted))]
    [MapperIgnoreTarget(nameof(Tenant.Configurations))]
    [MapperIgnoreTarget(nameof(Tenant.Users))]
    [MapperIgnoreTarget(nameof(Tenant.Roles))]
    [MapperIgnoreTarget(nameof(Tenant.TenantSubscriptions))]
    [MapperIgnoreTarget(nameof(Tenant.CreatedDate))]
    [MapperIgnoreTarget(nameof(Tenant.CreatedBy))]
    [MapperIgnoreTarget(nameof(Tenant.ModifiedDate))]
    [MapperIgnoreTarget(nameof(Tenant.ModifiedBy))]
    public partial Tenant UpdateTenantRequestToTenant(UpdateTenantRequest updateTenantRequest);
}
