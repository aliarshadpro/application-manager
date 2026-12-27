using AliArshadPro.ApplicationManager.Application.Roles.Dto;

namespace AliArshadPro.ApplicationManager.Application.Roles.Validators;

public class UpdateRoleRequestValidator : AbstractValidator<UpdateRoleRequest>
{
    public UpdateRoleRequestValidator()
    {
        Include(new CreateRoleRequestValidator());
        RuleFor(x => x.Id).NotEmpty();
    }
}