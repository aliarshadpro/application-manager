using AliArshadPro.ApplicationManager.Application.Tenants.Dto;

namespace AliArshadPro.ApplicationManager.Application.Tenants.Validators;

public class CreateTenantRequestValidator : AbstractValidator<CreateTenantRequest>
{
    public CreateTenantRequestValidator()
    {
        RuleFor(x => x.OrganizationName).NotEmpty();
        RuleFor(x => x.Url).NotEmpty();
    }
}