namespace AliArshadPro.ApplicationManager.Application.Common.Dto;

public sealed class GroupedServicesLookupDto
{
    public Guid ApplicationId
    {
        get => field;
        set => field = value;
    }

    public string ApplicationName
    {
        get => field;
        set => field = value;
    } = string.Empty;

    public bool ApplicationIsActive
    {
        get => field;
        set => field = value;
    }

    public DateTime ApplicationCreatedDate
    {
        get => field;
        set => field = value;
    }

    public List<ServiceLookupDto> Services
    {
        get => field;
        set => field = value;
    } = [];
}