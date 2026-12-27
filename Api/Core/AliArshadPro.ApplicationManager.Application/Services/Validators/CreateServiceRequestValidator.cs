using AliArshadPro.ApplicationManager.Application.Services.Dto;

namespace AliArshadPro.ApplicationManager.Application.Services.Validators;

public class CreateServiceRequestValidator : AbstractValidator<CreateServiceRequest>
{
    public CreateServiceRequestValidator()
    {
        RuleFor(x => x.ApplicationId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty();
    }
}