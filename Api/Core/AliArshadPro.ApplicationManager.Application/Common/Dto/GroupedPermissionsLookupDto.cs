namespace AliArshadPro.ApplicationManager.Application.Common.Dto;

public sealed class GroupedPermissionsLookupDto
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

    public List<ServicePermissionsDto> Services
    {
        get => field;
        set => field = value;
    } = [];
}