namespace AliArshadPro.ApplicationManager.Api.Options;

public class JwtOptions
{
    public string Issuer { get; set; } = null!;
    public string SigningKey { get; set; } = null!;
    public string EncryptionKey { get; set; } = null!;
}