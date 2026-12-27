using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace AliArshadPro.ApplicationManager.Common.Helpers;

/// <summary>
/// HMAC over the identity headers the gateway forwards, so the backend can trust them.
/// </summary>
public static class GatewayIdentitySignature
{
    public const string SignatureHeader = "X-Internal-Signature";
    public const string TimestampHeader = "X-Internal-Timestamp";

    /// <summary>Every header the backend turns into claims must be listed here.</summary>
    public static readonly string[] SignedHeaders =
        ["X-User-Id", "X-User-Name", "X-Tenant-Id", "X-User-Roles", "X-User-Permissions", "X-User-Permissions-List"];

    public static readonly TimeSpan MaxAge = TimeSpan.FromMinutes(5);

    public static string CreateTimestamp(DateTimeOffset now) =>
        now.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);

    public static string Compute(string secret, string timestamp, Func<string, string?> getHeader)
    {
        // Header values cannot contain newlines, so the joined payload is unambiguous
        var payload = string.Join('\n', SignedHeaders.Select(h => getHeader(h) ?? string.Empty).Prepend(timestamp));
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        return Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(payload)));
    }

    public static bool IsValid(string secret, string? timestamp, string? signature,
        Func<string, string?> getHeader, DateTimeOffset now)
    {
        if (string.IsNullOrEmpty(signature) ||
            !long.TryParse(timestamp, NumberStyles.None, CultureInfo.InvariantCulture, out var signedAt))
            return false;

        var nowSeconds = now.ToUnixTimeSeconds();
        var maxAgeSeconds = (long)MaxAge.TotalSeconds;
        if (signedAt < nowSeconds - maxAgeSeconds || signedAt > nowSeconds + maxAgeSeconds)
            return false;

        var expected = Compute(secret, timestamp!, getHeader);
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(signature));
    }
}
