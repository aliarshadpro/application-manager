using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Dto;

namespace AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Dto;

public class TenantSubscriptionDto : EntityDto
{
    public Guid TenantId
    {
        get => field;
        set => field = value;
    }

    public Guid SubscriptionPlanId
    {
        get => field;
        set => field = value;
    }

    [MapperIgnore]
    public SubscriptionPlanDto SubscriptionPlan
    {
        get => field;
        set => field = value;
    } = null!;

    public DateTime StartsAt
    {
        get => field;
        set => field = value;
    }

    public DateTime? ExpiresAt
    {
        get => field;
        set => field = value;
    }

    public int? MaxSeats
    {
        get => field;
        set => field = value;
    }

    public int AssignedSeats
    {
        get => field;
        set => field = value;
    }

    public int? RemainingSeats
    {
        get => field;
        set => field = value;
    }
}
