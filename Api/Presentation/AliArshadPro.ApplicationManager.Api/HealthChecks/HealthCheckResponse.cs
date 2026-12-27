namespace AliArshadPro.ApplicationManager.Api.HealthChecks;

public class HealthCheckResponse
{
    public string Status { get; set; } = null!;
    public TimeSpan Duration { get; set; }
    public required IEnumerable<HealthCheck> Checks { get; set; }
}