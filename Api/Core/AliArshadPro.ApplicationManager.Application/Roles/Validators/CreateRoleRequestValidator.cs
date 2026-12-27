using AliArshadPro.ApplicationManager.Application.Roles.Dto;

namespace AliArshadPro.ApplicationManager.Application.Roles.Validators;

public class CreateRoleRequestValidator : AbstractValidator<CreateRoleRequest>
{
    public CreateRoleRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(2);
        RuleFor(x => x.TenantId).NotEmpty();
    }
}