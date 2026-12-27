using AliArshadPro.ApplicationManager.Api.Services;

namespace AliArshadPro.ApplicationManager.Api.IntegrationTests;

public sealed class TestProxyRefreshNotifier : IProxyRefreshNotifier
{
    private int _callCount;

    public int CallCount => Volatile.Read(ref _callCount);

    public Task NotifyRefreshAsync(CancellationToken cancellationToken = default)
    {
        Interlocked.Increment(ref _callCount);
        return Task.CompletedTask;
    }

    public void Reset()
    {
        Interlocked.Exchange(ref _callCount, 0);
    }
}
