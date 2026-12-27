namespace AliArshadPro.ApplicationManager.ApiGateway.Utilities;

internal static class OpenApiGenerationDetector
{
    internal static bool IsGenerating()
    {
        if (ContainsGetDocument(Environment.ProcessPath))
        {
            return true;
        }

        foreach (var arg in Environment.GetCommandLineArgs())
        {
            if (ContainsGetDocument(arg))
            {
                return true;
            }
        }

        return false;
    }

    private static bool ContainsGetDocument(string? value)
        => !string.IsNullOrWhiteSpace(value)
            && value.Contains("getdocument", StringComparison.OrdinalIgnoreCase);
}
