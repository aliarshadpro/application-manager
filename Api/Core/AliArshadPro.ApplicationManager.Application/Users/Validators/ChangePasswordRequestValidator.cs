using AliArshadPro.ApplicationManager.Application.Users.Dto;

namespace AliArshadPro.ApplicationManager.Application.Users.Validators;

public class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
{
    public ChangePasswordRequestValidator()
    {
        RuleFor(p => p.OldPassword).NotEmpty().WithMessage("Your old password cannot be empty")
            .MinimumLength(4).WithMessage("Your old password length must be at least 4.")
            .MaximumLength(15).WithMessage("Your old password length must not exceed 15.");

        RuleFor(p => p.NewPassword).NotEmpty().WithMessage("Your new password cannot be empty")
            .NotEqual(p => p.OldPassword).WithMessage("New password cannot be equal to your old password")
            .MinimumLength(4).WithMessage("Your new password length must be at least 4.")
            .MaximumLength(15).WithMessage("Your new password length must not exceed 15.")
            .Matches(@"[0-9]+").WithMessage("Your new password must contain at least one digit.");

        RuleFor(p => p.ConfirmPassword).NotEmpty().WithMessage("Your confirm password cannot be empty")
            .Equal(p => p.NewPassword).WithMessage("Your confirm password must match your new password.");
    }
}