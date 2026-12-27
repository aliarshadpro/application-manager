using AliArshadPro.ApplicationManager.Application.Tenants.Dto;

namespace AliArshadPro.ApplicationManager.Application.Tenants.Validators;

public class UpdateTenantRequestValidator : AbstractValidator<UpdateTenantRequest>
{
    public UpdateTenantRequestValidator()
    {
        Include(new CreateTenantRequestValidator());
        RuleFor(x => x.Id).NotEmpty();
    }
}