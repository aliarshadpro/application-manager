
namespace AliArshadPro.ApplicationManager.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public abstract class BaseController<T> : ControllerBase where T : BaseController<T>
{
    private ILogger<T>? _logger;
    protected ILogger<T> Logger => _logger ??= HttpContext.RequestServices.GetService<ILogger<T>>()!;

    private IMediator? _mediator;
    protected IMediator Mediator => _mediator ??= HttpContext.RequestServices.GetService<IMediator>()!;
}