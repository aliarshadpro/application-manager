namespace AliArshadPro.ApplicationManager.Application.Common.Dto;

public sealed class ServicePermissionsDto
{
    public Guid ServiceId
    {
        get => field;
        set => field = value;
    }

    public string ServiceName
    {
        get => field;
        set => field = value;
    } = string.Empty;

    public List<PermissionLookupDto> Permissions
    {
        get => field;
        set => field = value;
    } = [];
}