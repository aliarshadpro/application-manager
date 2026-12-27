namespace AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Dto;

public class CreateSubscriptionPlanRequest
{
    public string Title
    {
        get => field;
        set => field = value;
    } = null!;

    public List<Guid>? ServiceIds
    {
        get => field;
        set => field = value;
    }
}