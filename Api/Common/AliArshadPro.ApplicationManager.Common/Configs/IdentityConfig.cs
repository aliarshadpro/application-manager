namespace AliArshadPro.ApplicationManager.Common.Configs;

public sealed class IdentityConfig
{
    public string Authority { get; set; } = null!;

    public string Audience { get; set; } = null!;

    public string Issuer { get; set; } = null!;

    public bool RequireHttpsMetadata { get; set; }

    public string SigningKey { get; set; } = null!;

    public string EncryptionKey { get; set; } = null!;
}