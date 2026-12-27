using AliArshadPro.ApplicationManager.Application.Proxy.Dto;

namespace AliArshadPro.ApplicationManager.Application.Proxy.Validators;

public sealed class UpdateProxyRouteRequestValidator : AbstractValidator<UpdateProxyRouteRequest>
{
    public UpdateProxyRouteRequestValidator()
    {
        RuleFor(x => x.RouteKey).NotEmpty();
        RuleFor(x => x.ServiceId).NotEmpty();
        RuleFor(x => x.ClusterId).NotEmpty();
        RuleFor(x => x.MatchPath).NotEmpty();
    }
}