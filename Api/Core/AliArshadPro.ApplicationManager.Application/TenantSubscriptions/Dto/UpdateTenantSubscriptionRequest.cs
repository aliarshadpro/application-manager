namespace AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Dto;

public class UpdateTenantSubscriptionRequest
{
    public Guid Id
    {
        get => field;
        set => field = value;
    }

    public DateTime? StartsAt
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
}
