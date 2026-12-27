using AliArshadPro.ApplicationManager.Application.Permissions.Dto;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Permissions.Validators;

public class UpdatePermissionRequestValidator : AbstractValidator<UpdatePermissionRequest>
{
    public UpdatePermissionRequestValidator(ApplicationDbContext context)
    {
        Include(new CreatePermissionRequestValidator(context));
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Permission ID is required.");
    }
}