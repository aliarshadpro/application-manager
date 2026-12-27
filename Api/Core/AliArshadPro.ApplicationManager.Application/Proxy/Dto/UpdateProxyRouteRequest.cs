namespace AliArshadPro.ApplicationManager.Application.Proxy.Dto;

public sealed class UpdateProxyRouteRequest
{
    public string RouteKey
    {
        get => field;
        set => field = value;
    } = string.Empty;

    public Guid ServiceId
    {
        get => field;
        set => field = value;
    }

    public Guid ClusterId
    {
        get => field;
        set => field = value;
    }

    public string MatchPath
    {
        get => field;
        set => field = value;
    } = string.Empty;

    public IReadOnlyList<string>? Methods
    {
        get => field;
        set => field = value;
    }

    public string? PathPrefixToRemove
    {
        get => field;
        set => field = value;
    }

    public int Order
    {
        get => field;
        set => field = value;
    } = 0;

    public bool IsPublished
    {
        get => field;
        set => field = value;
    } = true;
}