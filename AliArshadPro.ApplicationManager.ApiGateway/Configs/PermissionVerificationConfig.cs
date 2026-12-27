namespace AliArshadPro.ApplicationManager.ApiGateway.Configs;

/// <summary>
/// Configuration options for the Permission Verification Middleware
/// </summary>
public class PermissionVerificationConfig
{
    /// <summary>
    /// Configuration section name
    /// </summary>
    public const string SectionName = "PermissionVerification";

    /// <summary>
    /// Whether permission verification is enabled. Default: true
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Cache duration for permission lookups in minutes. Default: 5 minutes
    /// </summary>
    public int CacheDurationMinutes { get; set; } = 5;

    /// <summary>
    /// Path prefixes (whole segments) that bypass permission verification
    /// </summary>
    public List<string> AdditionalPublicPaths { get; set; } = new();

    /// <summary>
    /// Deny authenticated requests to endpoints with no permission mapping. Default: false
    /// </summary>
    public bool StrictMode { get; set; } = false;

    /// <summary>
    /// Whether to log permission verification attempts. Default: true in Development
    /// </summary>
    public bool LogPermissionAttempts { get; set; } = true;
}