using AliArshadPro.ApplicationManager.Application.Proxy.Dto;

namespace AliArshadPro.ApplicationManager.Application.Proxy.Validators;

public sealed class UpdateProxyClusterRequestValidator : AbstractValidator<UpdateClusterRequest>
{
    public UpdateProxyClusterRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.DestinationAddress).NotEmpty();
    }
}