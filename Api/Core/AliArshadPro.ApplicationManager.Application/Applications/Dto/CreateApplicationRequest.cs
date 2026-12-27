using AliArshadPro.ApplicationManager.Application.Services.Dto;

namespace AliArshadPro.ApplicationManager.Application.Applications.Dto;

public class CreateApplicationRequest
{
    public string Title
    {
        get => field;
        set => field = value;
    } = null!;

    public ICollection<CreateServiceRequest> Services
    {
        get => field;
        set => field = value;
    } = new HashSet<CreateServiceRequest>();
}