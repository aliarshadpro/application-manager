using AliArshadPro.ApplicationManager.Common.Helpers;

namespace AliArshadPro.ApplicationManager.Testing;

/// <summary>
/// Signs each request's identity headers the way the API Gateway does, so tests can call the backend directly.
/// </summary>
public sealed class GatewaySignatureHandler(string secret = TestConfiguration.SignatureSecret) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var timestamp = GatewayIdentitySignature.CreateTimestamp(DateTimeOffset.UtcNow);
        request.Headers.Remove(GatewayIdentitySignature.TimestampHeader);
        request.Headers.Remove(GatewayIdentitySignature.SignatureHeader);
        request.Headers.Add(GatewayIdentitySignature.TimestampHeader, timestamp);
        request.Headers.Add(GatewayIdentitySignature.SignatureHeader, GatewayIdentitySignature.Compute(
            secret, timestamp,
            header => request.Headers.TryGetValues(header, out var values) ? string.Join(",", values) : null));
        return base.SendAsync(request, cancellationToken);
    }
}
