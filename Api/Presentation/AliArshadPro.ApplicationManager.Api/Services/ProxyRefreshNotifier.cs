using System.Net.Http.Headers;
using AliArshadPro.ApplicationManager.Api.Options;
using AliArshadPro.ApplicationManager.Common.Helpers;
using Microsoft.Extensions.Options;

namespace AliArshadPro.ApplicationManager.Api.Services;

public sealed class ProxyRefreshNotifier : IProxyRefreshNotifier
{
    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<ProxyRefreshNotifier> _logger;
    private readonly string _refreshPath = "/api/v1/proxy/refresh";
    private readonly GatewayOptions _options;

    public ProxyRefreshNotifier(
        HttpClient httpClient,
        IOptions<GatewayOptions> options,
        IHttpContextAccessor httpContextAccessor,
        ILogger<ProxyRefreshNotifier> logger)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
        _options = options.Value;

        var baseUrl = _options.BaseUrl;
        if (!string.IsNullOrWhiteSpace(baseUrl))
        {
            _httpClient.BaseAddress = new Uri(baseUrl, UriKind.Absolute);
        }
    }

    public async Task NotifyRefreshAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, _refreshPath);

            // Prefer internal signature auth; still forward Authorization if present (defense-in-depth)
            AddInternalSignatureHeaders(request);

            var authHeader = _httpContextAccessor.HttpContext?.Request.Headers["Authorization"].ToString();
            if (!string.IsNullOrWhiteSpace(authHeader))
            {
                if (AuthenticationHeaderValue.TryParse(authHeader, out var parsed))
                {
                    request.Headers.Authorization = parsed;
                }
                else
                {
                    request.Headers.TryAddWithoutValidation("Authorization", authHeader);
                }
            }

            var response = await _httpClient.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Gateway refresh returned status {Status}", (int)response.StatusCode);
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Failed to notify API Gateway for proxy refresh");
        }
    }

    private void AddInternalSignatureHeaders(HttpRequestMessage request)
    {
        var secret = _options.SignatureSecret is { Length: > 0 } configuredSecret
            ? configuredSecret
            : throw new InvalidOperationException("Gateway:SignatureSecret is not configured.");

        // Signed with no identity headers: the backend trusts the same secret, so a replayed
        // refresh signature must not carry a user identity
        var timestamp = GatewayIdentitySignature.CreateTimestamp(DateTimeOffset.UtcNow);
        request.Headers.TryAddWithoutValidation(GatewayIdentitySignature.TimestampHeader, timestamp);
        request.Headers.TryAddWithoutValidation(GatewayIdentitySignature.SignatureHeader,
            GatewayIdentitySignature.Compute(secret, timestamp, _ => null));
    }
}
