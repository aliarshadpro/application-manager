using AliArshadPro.ApplicationManager.Application.Services.Dto;
using AliArshadPro.ApplicationManager.Domain.Entities;

namespace AliArshadPro.ApplicationManager.Application.Mappings;

[Mapper(UseDeepCloning = true)]
public partial class ServiceMapper
{
    [UseMapper]
    private readonly PermissionMapper _permissionMapper = new();

    [MapperIgnoreSource(nameof(Service.Application))]
    [MapperIgnoreSource(nameof(Service.Permissions))]
    [MapperIgnoreSource(nameof(Service.SubscriptionPlans))]
    [MapperIgnoreSource(nameof(Service.Routes))]
    [MapperIgnoreSource(nameof(Service.CreatedDate))]
    [MapperIgnoreSource(nameof(Service.CreatedBy))]
    [MapperIgnoreSource(nameof(Service.ModifiedDate))]
    [MapperIgnoreSource(nameof(Service.ModifiedBy))]
    public partial ServiceDto ServiceToServiceDto(Service service);

    [MapperIgnoreTarget(nameof(Service.Application))]
    [MapperIgnoreTarget(nameof(Service.Permissions))]
    [MapperIgnoreTarget(nameof(Service.SubscriptionPlans))]
    [MapperIgnoreTarget(nameof(Service.Routes))]
    [MapperIgnoreTarget(nameof(Service.CreatedDate))]
    [MapperIgnoreTarget(nameof(Service.CreatedBy))]
    [MapperIgnoreTarget(nameof(Service.ModifiedDate))]
    [MapperIgnoreTarget(nameof(Service.ModifiedBy))]
    public partial Service ServiceDtoToService(ServiceDto serviceDto);

    [MapperIgnoreTarget(nameof(Service.Id))]
    [MapperIgnoreTarget(nameof(Service.IsActive))]
    [MapperIgnoreTarget(nameof(Service.IsDeleted))]
    [MapperIgnoreTarget(nameof(Service.Application))]
    [MapperIgnoreTarget(nameof(Service.Routes))]
    [MapperIgnoreTarget(nameof(Service.SubscriptionPlans))]
    [MapperIgnoreTarget(nameof(Service.CreatedDate))]
    [MapperIgnoreTarget(nameof(Service.CreatedBy))]
    [MapperIgnoreTarget(nameof(Service.ModifiedDate))]
    [MapperIgnoreTarget(nameof(Service.ModifiedBy))]
    public partial Service CreateServiceRequestToService(CreateServiceRequest createServiceRequest);

    [MapperIgnoreTarget(nameof(Service.IsActive))]
    [MapperIgnoreTarget(nameof(Service.IsDeleted))]
    [MapperIgnoreTarget(nameof(Service.Application))]
    [MapperIgnoreTarget(nameof(Service.Routes))]
    [MapperIgnoreTarget(nameof(Service.SubscriptionPlans))]
    [MapperIgnoreTarget(nameof(Service.CreatedDate))]
    [MapperIgnoreTarget(nameof(Service.CreatedBy))]
    [MapperIgnoreTarget(nameof(Service.ModifiedDate))]
    [MapperIgnoreTarget(nameof(Service.ModifiedBy))]
    public partial Service UpdateServiceRequestToService(UpdateServiceRequest updateServiceRequest);
}
