using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Application.Services.Dto;
using AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Dto;

namespace AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Dto;

public class SubscriptionPlanDto : EntityDto
{
    public string Title
    {
        get => field;
        set => field = value;
    } = null!;

    [MapperIgnore]
    public virtual ICollection<ServiceDto> Services
    {
        get => field;
        set => field = value;
    } = new HashSet<ServiceDto>();

    [MapperIgnore]
    public virtual ICollection<TenantSubscriptionDto> TenantSubscriptions
    {
        get => field;
        set => field = value;
    } = new HashSet<TenantSubscriptionDto>();
}
