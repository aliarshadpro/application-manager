using AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Dto;
using AliArshadPro.ApplicationManager.Domain.Entities;

namespace AliArshadPro.ApplicationManager.Application.Mappings;

[Mapper(UseDeepCloning = true)]
public partial class TenantSubscriptionMapper
{
    [MapperIgnoreSource(nameof(TenantSubscription.Tenant))]
    [MapperIgnoreSource(nameof(TenantSubscription.SubscriptionPlan))]
    [MapperIgnoreSource(nameof(TenantSubscription.AssignedUsers))]
    [MapperIgnoreSource(nameof(TenantSubscription.CreatedDate))]
    [MapperIgnoreSource(nameof(TenantSubscription.CreatedBy))]
    [MapperIgnoreSource(nameof(TenantSubscription.ModifiedDate))]
    [MapperIgnoreSource(nameof(TenantSubscription.ModifiedBy))]
    [MapperIgnoreTarget(nameof(TenantSubscriptionDto.AssignedSeats))]
    [MapperIgnoreTarget(nameof(TenantSubscriptionDto.RemainingSeats))]
    public partial TenantSubscriptionDto TenantSubscriptionToTenantSubscriptionDto(TenantSubscription tenantSubscription);
}
