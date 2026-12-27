namespace AliArshadPro.ApplicationManager.Application.Proxy.Dto;

public class UpdateClusterRequest : CreateClusterRequest
{
    public Guid Id
    {
        get => field;
        set => field = value;
    }
}