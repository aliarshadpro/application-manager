namespace AliArshadPro.ApplicationManager.Api.HealthChecks;

public class HealthCheck
{
    public string Status { get; set; } = null!;
    public string Component { get; set; } = null!;
    public string? Description { get; set; }
}