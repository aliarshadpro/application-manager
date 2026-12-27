using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Dto;
using AliArshadPro.ApplicationManager.Domain.Entities;

namespace AliArshadPro.ApplicationManager.Application.Mappings;

[Mapper(UseDeepCloning = true)]
public partial class SubscriptionPlanMapper
{
    [MapperIgnoreSource(nameof(SubscriptionPlan.Services))]
    [MapperIgnoreSource(nameof(SubscriptionPlan.TenantSubscriptions))]
    [MapperIgnoreSource(nameof(SubscriptionPlan.CreatedDate))]
    [MapperIgnoreSource(nameof(SubscriptionPlan.CreatedBy))]
    [MapperIgnoreSource(nameof(SubscriptionPlan.ModifiedDate))]
    [MapperIgnoreSource(nameof(SubscriptionPlan.ModifiedBy))]
    public partial SubscriptionPlanDto SubscriptionPlanToSubscriptionPlanDto(SubscriptionPlan subscriptionPlan);

    [MapperIgnoreTarget(nameof(SubscriptionPlan.Services))]
    [MapperIgnoreTarget(nameof(SubscriptionPlan.TenantSubscriptions))]
    [MapperIgnoreTarget(nameof(SubscriptionPlan.CreatedDate))]
    [MapperIgnoreTarget(nameof(SubscriptionPlan.CreatedBy))]
    [MapperIgnoreTarget(nameof(SubscriptionPlan.ModifiedDate))]
    [MapperIgnoreTarget(nameof(SubscriptionPlan.ModifiedBy))]
    public partial SubscriptionPlan SubscriptionPlanDtoToSubscriptionPlan(SubscriptionPlanDto subscriptionPlanDto);

    [MapperIgnoreTarget(nameof(SubscriptionPlan.Id))]
    [MapperIgnoreTarget(nameof(SubscriptionPlan.IsActive))]
    [MapperIgnoreTarget(nameof(SubscriptionPlan.IsDeleted))]
    [MapperIgnoreTarget(nameof(SubscriptionPlan.Services))]
    [MapperIgnoreTarget(nameof(SubscriptionPlan.TenantSubscriptions))]
    [MapperIgnoreTarget(nameof(SubscriptionPlan.CreatedDate))]
    [MapperIgnoreTarget(nameof(SubscriptionPlan.CreatedBy))]
    [MapperIgnoreTarget(nameof(SubscriptionPlan.ModifiedDate))]
    [MapperIgnoreTarget(nameof(SubscriptionPlan.ModifiedBy))]
    [MapperIgnoreSource(nameof(CreateSubscriptionPlanRequest.ServiceIds))]
    public partial SubscriptionPlan CreateSubscriptionPlanRequestToSubscriptionPlan(CreateSubscriptionPlanRequest request);

    [MapperIgnoreTarget(nameof(SubscriptionPlan.IsActive))]
    [MapperIgnoreTarget(nameof(SubscriptionPlan.IsDeleted))]
    [MapperIgnoreTarget(nameof(SubscriptionPlan.Services))]
    [MapperIgnoreTarget(nameof(SubscriptionPlan.TenantSubscriptions))]
    [MapperIgnoreTarget(nameof(SubscriptionPlan.CreatedDate))]
    [MapperIgnoreTarget(nameof(SubscriptionPlan.CreatedBy))]
    [MapperIgnoreTarget(nameof(SubscriptionPlan.ModifiedDate))]
    [MapperIgnoreTarget(nameof(SubscriptionPlan.ModifiedBy))]
    [MapperIgnoreSource(nameof(UpdateSubscriptionPlanRequest.ServiceIds))]
    public partial SubscriptionPlan UpdateSubscriptionPlanRequestToSubscriptionPlan(UpdateSubscriptionPlanRequest request);
}