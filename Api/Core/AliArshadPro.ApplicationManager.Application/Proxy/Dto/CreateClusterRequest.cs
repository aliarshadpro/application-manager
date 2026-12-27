namespace AliArshadPro.ApplicationManager.Application.Proxy.Dto;

public class CreateClusterRequest
{
    public string Name
    {
        get => field;
        set => field = value;
    }

    public string DestinationAddress
    {
        get => field;
        set => field = value;
    }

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
    } = true;
}