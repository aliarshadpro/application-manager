using AliArshadPro.ApplicationManager.Common.Enums;

namespace AliArshadPro.ApplicationManager.Application.Permissions.Dto;

public class CreatePermissionRequest
{
    public string Name
    {
        get => field;
        set => field = value;
    } = null!;

    public Guid ServiceId
    {
        get => field;
        set => field = value;
    }

    public string Value
    {
        get => field;
        set => field = value;
    } = null!;

    public string ApiEndpoint
    {
        get => field;
        set => field = value;
    } = null!;

    public HttpVerbs HttpVerb
    {
        get => field;
        set => field = value;
    }
}