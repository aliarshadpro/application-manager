namespace AliArshadPro.ApplicationManager.Testing;

public static class TestConfiguration
{
    public const string SignatureSecret = "test-internal-secret";

    public static Dictionary<string, string?> CreateInMemorySettings()
    {
        const string signingKey = "AQEBAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQE="; // 32 bytes
        const string encryptionKey = "AgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgI="; // 32 bytes

        return new Dictionary<string, string?>
        {
            ["ConnectionStrings:managerdb"] = "Host=localhost;Port=5432;Database=test;Username=test;Password=test",
            ["JwtOptions:Issuer"] = "https://localhost",
            ["JwtOptions:SigningKey"] = signingKey,
            ["JwtOptions:EncryptionKey"] = encryptionKey,
            ["Identity:Authority"] = "https://localhost",
            ["Identity:Audience"] = "resource",
            ["Identity:Issuer"] = "https://localhost",
            ["Identity:RequireHttpsMetadata"] = "false",
            ["Identity:SigningKey"] = signingKey,
            ["Identity:EncryptionKey"] = encryptionKey,
            ["Internal:SignatureSecret"] = SignatureSecret,
            ["Gateway:SignatureSecret"] = SignatureSecret
        };
    }
}
