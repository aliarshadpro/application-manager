using AliArshadPro.ApplicationManager.Application.Accounts.Dto;

namespace AliArshadPro.ApplicationManager.Application.Users.Validators;

public class AuthenticationRequestValidator : AbstractValidator<AuthenticationRequestDto>
{
    public AuthenticationRequestValidator()
    {
        RuleFor(x => x.Username).NotEmpty();
        RuleFor(x => x.Password).NotEmpty();
    }
}