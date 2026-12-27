namespace AliArshadPro.ApplicationManager.Api.Services;

public interface IProxyRefreshNotifier
{
    Task NotifyRefreshAsync(CancellationToken cancellationToken = default);
}