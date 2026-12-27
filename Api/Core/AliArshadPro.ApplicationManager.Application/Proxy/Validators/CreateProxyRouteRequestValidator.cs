using AliArshadPro.ApplicationManager.Application.Proxy.Dto;

namespace AliArshadPro.ApplicationManager.Application.Proxy.Validators;

public sealed class CreateProxyRouteRequestValidator : AbstractValidator<CreateProxyRouteRequest>
{
    public CreateProxyRouteRequestValidator()
    {
        RuleFor(x => x.RouteKey).NotEmpty();
        RuleFor(x => x.ClusterId).NotEmpty();
        RuleFor(x => x.MatchPath).NotEmpty();
    }
}