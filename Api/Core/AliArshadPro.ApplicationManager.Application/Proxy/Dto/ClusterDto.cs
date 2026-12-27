using AliArshadPro.ApplicationManager.Application.Common.Dto;

namespace AliArshadPro.ApplicationManager.Application.Proxy.Dto;

public sealed class ClusterDto : EntityDto
{
    public string Name
    {
        get => field;
        set => field = value;
    } = string.Empty;

    public string DestinationAddress
    {
        get => field;
        set => field = value;
    } = string.Empty;

    public string? SwaggerPrefixPath
    {
        get => field;
        set => field = value;
    }

    public string? SwaggerMetadataPath
    {
        get => field;
        set => field = value;
    }

    public bool ExposeSwagger
    {
        get => field;
        set => field = value;
    }
}