using AliArshadPro.ApplicationManager.Common.Configs;
using AliArshadPro.ApplicationManager.Common.Models.Settings;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Common.UnitTests.Models.Settings;

public class SettingsTests
{
    [Fact]
    public void IdentityConfig_AssignsProperties()
    {
        var config = new IdentityConfig
        {
            Authority = "https://auth.local",
            Audience = "aud",
            Issuer = "issuer",
            RequireHttpsMetadata = true,
            SigningKey = "signing",
            EncryptionKey = "encryption"
        };

        config.Authority.Should().Be("https://auth.local");
        config.Audience.Should().Be("aud");
        config.Issuer.Should().Be("issuer");
        config.RequireHttpsMetadata.Should().BeTrue();
        config.SigningKey.Should().Be("signing");
        config.EncryptionKey.Should().Be("encryption");
    }

    [Fact]
    public void JwtSettings_AssignsProperties()
    {
        var settings = new JwtSettings
        {
            Secret = "secret"
        };

        settings.Secret.Should().Be("secret");
    }

    [Fact]
    public void SmsGatewaySettings_AssignsProperties()
    {
        var settings = new SmsGatewaySettings
        {
            UserName = "user",
            Password = "pass",
            Header = "header"
        };

        settings.UserName.Should().Be("user");
        settings.Password.Should().Be("pass");
        settings.Header.Should().Be("header");
    }

    [Fact]
    public void SmtpSettings_AssignsProperties()
    {
        var settings = new SmtpSettings
        {
            From = "no-reply@example.com",
            Host = "smtp.local",
            Port = 25,
            UserName = "user",
            Password = "pass",
            EnableSsl = true,
            UseDefaultCredentials = false,
            IsBodyHtml = true
        };

        settings.From.Should().Be("no-reply@example.com");
        settings.Host.Should().Be("smtp.local");
        settings.Port.Should().Be(25);
        settings.UserName.Should().Be("user");
        settings.Password.Should().Be("pass");
        settings.EnableSsl.Should().BeTrue();
        settings.UseDefaultCredentials.Should().BeFalse();
        settings.IsBodyHtml.Should().BeTrue();
    }
}
