using AliArshadPro.ApplicationManager.Application.Applications.Dto;
using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Application.Permissions.Dto;
using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Dto;

namespace AliArshadPro.ApplicationManager.Application.Services.Dto;

public class ServiceDto : EntityDto
{
    public Guid ApplicationId
    {
        get => field;
        set => field = value;
    }

    [MapperIgnore]
    public ApplicationDto Application
    {
        get => field;
        set => field = value;
    } = null!;

    public string Title
    {
        get => field;
        set => field = value;
    } = null!;

    [MapperIgnore]
    public virtual ICollection<PermissionDto> Permissions
    {
        get => field;
        set => field = value;
    } = new HashSet<PermissionDto>();

    [MapperIgnore]
    public virtual ICollection<SubscriptionPlanDto> SubscriptionPlans
    {
        get => field;
        set => field = value;
    } = new HashSet<SubscriptionPlanDto>();
}
