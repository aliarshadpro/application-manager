using AliArshadPro.ApplicationManager.Application.Applications.Dto;

namespace AliArshadPro.ApplicationManager.Application.Applications.Validators;

public class UpdateApplicationRequestValidator : AbstractValidator<UpdateApplicationRequest>
{
    public UpdateApplicationRequestValidator()
    {
        Include(new CreateApplicationRequestValidator());
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Id is required.");
    }
}