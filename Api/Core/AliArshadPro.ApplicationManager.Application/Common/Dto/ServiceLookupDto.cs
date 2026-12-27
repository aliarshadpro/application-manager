namespace AliArshadPro.ApplicationManager.Application.Common.Dto;

public sealed class ServiceLookupDto
{
    public Guid Id
    {
        get => field;
        set => field = value;
    }

    public string Name
    {
        get => field;
        set => field = value;
    } = string.Empty;

    public bool IsActive
    {
        get => field;
        set => field = value;
    }

    public DateTime CreatedDate
    {
        get => field;
        set => field = value;
    }

    public Guid? CreatedBy
    {
        get => field;
        set => field = value;
    }

    public int PermissionsCount
    {
        get => field;
        set => field = value;
    }

    public int SubscriptionPlansCount
    {
        get => field;
        set => field = value;
    }
}