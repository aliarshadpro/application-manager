namespace AliArshadPro.ApplicationManager.Application.Services.Dto;

public class UpdateServiceRequest : CreateServiceRequest
{
    public Guid Id
    {
        get => field;
        set => field = value;
    } = Guid.Empty;
}