using AliArshadPro.ApplicationManager.Application.Applications.Dto;

namespace AliArshadPro.ApplicationManager.Application.Mappings;

using Application = Domain.Entities.Application;

[Mapper(UseDeepCloning = true)]
public partial class ApplicationMapper
{
    [UseMapper]
    private readonly ServiceMapper _serviceMapper = new();

    [MapperIgnoreSource(nameof(Application.CreatedDate))]
    [MapperIgnoreSource(nameof(Application.CreatedBy))]
    [MapperIgnoreSource(nameof(Application.ModifiedDate))]
    [MapperIgnoreSource(nameof(Application.ModifiedBy))]
    public partial ApplicationDto ApplicationToApplicationDto(Application application);

    [MapperIgnoreTarget(nameof(Application.CreatedDate))]
    [MapperIgnoreTarget(nameof(Application.CreatedBy))]
    [MapperIgnoreTarget(nameof(Application.ModifiedDate))]
    [MapperIgnoreTarget(nameof(Application.ModifiedBy))]
    public partial Application ApplicationDtoToApplication(ApplicationDto applicationDto);

    [MapperIgnoreTarget(nameof(Application.Id))]
    [MapperIgnoreTarget(nameof(Application.IsActive))]
    [MapperIgnoreTarget(nameof(Application.IsDeleted))]
    [MapperIgnoreTarget(nameof(Application.CreatedDate))]
    [MapperIgnoreTarget(nameof(Application.CreatedBy))]
    [MapperIgnoreTarget(nameof(Application.ModifiedDate))]
    [MapperIgnoreTarget(nameof(Application.ModifiedBy))]
    public partial Application CreateApplicationRequestToApplication(CreateApplicationRequest createApplicationRequest);

    [MapperIgnoreTarget(nameof(Application.IsActive))]
    [MapperIgnoreTarget(nameof(Application.IsDeleted))]
    [MapperIgnoreTarget(nameof(Application.CreatedDate))]
    [MapperIgnoreTarget(nameof(Application.CreatedBy))]
    [MapperIgnoreTarget(nameof(Application.ModifiedDate))]
    [MapperIgnoreTarget(nameof(Application.ModifiedBy))]
    public partial Application UpdateApplicationRequestToApplication(UpdateApplicationRequest updateApplicationRequest);
}
