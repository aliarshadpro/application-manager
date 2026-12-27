using AliArshadPro.ApplicationManager.Application.Proxy.Dto;

namespace AliArshadPro.ApplicationManager.Application.Proxy.Validators;

public sealed class CreateProxyClusterRequestValidator : AbstractValidator<CreateClusterRequest>
{
    public CreateProxyClusterRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.DestinationAddress).NotEmpty();
    }
}