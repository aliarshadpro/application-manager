using AliArshadPro.ApplicationManager.Application.Users.Dto;
using AliArshadPro.ApplicationManager.Domain.Entities;

namespace AliArshadPro.ApplicationManager.Application.Users.Validators;

public class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UpdateUserRequestValidator(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;

        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("User ID is required");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format")
            .MustAsync(BeUniqueEmailForUpdate).WithMessage("Email already exists");

        RuleFor(x => x.UserName)
            .NotEmpty().WithMessage("Username is required")
            .MinimumLength(3).WithMessage("Username must be at least 3 characters")
            .MaximumLength(50).WithMessage("Username cannot exceed 50 characters")
            .MustAsync(BeUniqueUserNameForUpdate).WithMessage("Username already exists");

        RuleFor(x => x.FirstName)
            .MaximumLength(100).WithMessage("First name cannot exceed 100 characters")
            .When(x => !string.IsNullOrEmpty(x.FirstName));

        RuleFor(x => x.LastName)
            .MaximumLength(100).WithMessage("Last name cannot exceed 100 characters")
            .When(x => !string.IsNullOrEmpty(x.LastName));

        RuleFor(x => x.DisplayName)
            .NotEmpty().WithMessage("Display name is required")
            .MaximumLength(100).WithMessage("Display name cannot exceed 100 characters");

        RuleFor(x => x.PhoneNumber)
            .Matches(@"^\+?[1-9]\d{1,14}$").WithMessage("Invalid phone number format")
            .When(x => !string.IsNullOrEmpty(x.PhoneNumber));

        RuleFor(x => x.RolesId)
            .NotEmpty()
            .WithMessage("Roles cannot be empty")
            .Must(roles => roles != null && roles.All(role => role != Guid.Empty))
            .WithMessage("All roles must be valid");

        RuleFor(x => x.PermissionIds)
            .Must(permissions => permissions != null && permissions.All(p => p != Guid.Empty))
            .WithMessage("All permission IDs must be valid")
            .When(x => x.PermissionIds != null && x.PermissionIds.Any());
    }

    private async Task<bool> BeUniqueEmailForUpdate(UpdateUserRequest request, string email, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(email);
        return user == null || user.Id.Equals(request.Id);
    }

    private async Task<bool> BeUniqueUserNameForUpdate(UpdateUserRequest request, string userName, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByNameAsync(userName);
        return user == null || user.Id.Equals(request.Id);
    }
}
