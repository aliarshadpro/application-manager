using AliArshadPro.ApplicationManager.Application.Services.Dto;

namespace AliArshadPro.ApplicationManager.Application.Services.Validators;

public class UpdateServiceRequestValidator : AbstractValidator<UpdateServiceRequest>
{
    public UpdateServiceRequestValidator()
    {
        Include(new CreateServiceRequestValidator());
        RuleFor(x => x.Id).NotEmpty().WithMessage("Service request ID is required.");
    }
}