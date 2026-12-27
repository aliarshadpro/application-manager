namespace AliArshadPro.ApplicationManager.Application.Common.Dto;

public sealed class PermissionLookupDto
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

    public string Value
    {
        get => field;
        set => field = value;
    } = string.Empty;

    public string ApiEndpoint
    {
        get => field;
        set => field = value;
    } = string.Empty;

    public int HttpVerb
    {
        get => field;
        set => field = value;
    }

    public bool IsActive
    {
        get => field;
        set => field = value;
    }
}