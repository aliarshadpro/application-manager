namespace AliArshadPro.ApplicationManager.ApiGateway.Services;

public interface IProxyConfigSynchronizer
{
    Task RefreshAsync(CancellationToken cancellationToken = default);
}