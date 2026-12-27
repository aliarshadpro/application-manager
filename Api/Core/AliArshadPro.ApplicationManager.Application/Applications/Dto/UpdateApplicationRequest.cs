namespace AliArshadPro.ApplicationManager.Application.Applications.Dto;

public class UpdateApplicationRequest : CreateApplicationRequest
{
    public Guid Id
    {
        get => field;
        set => field = value;
    }
}