using AliArshadPro.ApplicationManager.Application.Permissions.Dto;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Permissions.Validators;

public class CreatePermissionRequestValidator : AbstractValidator<CreatePermissionRequest>
{
    public CreatePermissionRequestValidator(ApplicationDbContext context)
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Permission name is required.")
            .MaximumLength(100).WithMessage("Permission name cannot exceed 100 characters.");

        RuleFor(x => x.Value)
            .NotEmpty().WithMessage("Permission value is required.")
            .MaximumLength(100).WithMessage("Permission value cannot exceed 100 characters.");

        RuleFor(x => x.ApiEndpoint)
            .NotEmpty().WithMessage("API endpoint is required.")
            .MaximumLength(200).WithMessage("API endpoint cannot exceed 200 characters.");

        RuleFor(x => x.ServiceId)
            .NotEmpty().WithMessage("Service ID is required.")
            .MustAsync(async (serviceId, cancellation) =>
            {
                return await context.Services.AnyAsync(s => s.Id == serviceId, cancellation);
            }).WithMessage("The specified service does not exist.");

        RuleFor(x => x.HttpVerb)
            .IsInEnum().WithMessage("Invalid HTTP verb.");
    }
}