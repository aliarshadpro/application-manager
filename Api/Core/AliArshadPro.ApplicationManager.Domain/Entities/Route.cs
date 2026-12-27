namespace AliArshadPro.ApplicationManager.Domain.Entities;

public class Route : BaseEntity
{
    public string RouteKey
    {
        get => field;
        set => field = value;
    } = null!;

    public string MatchPath
    {
        get => field;
        set => field = value;
    } = null!;

    public string? AllowedMethods
    {
        get => field;
        set => field = value;
    }

    public string? PathPrefixToRemove
    {
        get => field;
        set => field = string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }

    public int Order
    {
        get => field;
        set => field = value;
    }

    public Guid ClusterId
    {
        get => field;
        set => field = value;
    }

    public Cluster Cluster
    {
        get => field;
        set => field = value;
    } = null!;

    public bool IsPublished
    {
        get => field;
        set => field = value;
    } = true;


    private static string? NormalizeMethods(IReadOnlyList<string>? methods)
    {
        if (methods is null || methods.Count == 0) return null;
        var normalized = methods
            .Where(m => !string.IsNullOrWhiteSpace(m))
            .Select(m => m.Trim().ToUpperInvariant())
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        return normalized.Length == 0 ? null : string.Join(',', normalized);
    }
}
