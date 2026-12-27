using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Application.Services.Dto;

namespace AliArshadPro.ApplicationManager.Application.Applications.Dto;

public class ApplicationDto : EntityDto
{
    public string Title
    {
        get => field;
        set => field = value;
    } = null!;

    public virtual ICollection<ServiceDto> Services
    {
        get => field;
        set => field = value;
    } = new HashSet<ServiceDto>();
}