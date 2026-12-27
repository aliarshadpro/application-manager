namespace AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Dto;

public class UpdateSubscriptionPlanRequest : CreateSubscriptionPlanRequest
{
    public Guid Id
    {
        get => field;
        set => field = value;
    }
}