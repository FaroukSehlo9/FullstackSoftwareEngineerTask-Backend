using FullstackSoftwareEngineerTask.API.Utilities;
using Microsoft.Extensions.Configuration;

namespace FullstackSoftwareEngineerTask.Tests.Auth;

public sealed class JwtSettingsValidatorTests
{
    [Fact]
    public void Validate_WithCompleteSettings_DoesNotThrow()
    {
        var configuration = CreateConfiguration();

        var exception = Record.Exception(() => JwtSettingsValidator.Validate(configuration));

        Assert.Null(exception);
    }

    [Theory]
    [InlineData("JwtSettings:Key", "short-key")]
    [InlineData("JwtSettings:Issuer", "")]
    [InlineData("JwtSettings:Audience", "")]
    [InlineData("JwtSettings:DevelopmentUser", "")]
    [InlineData("JwtSettings:DevelopmentPassword", "")]
    public void Validate_WithInvalidRequiredSetting_Throws(string key, string value)
    {
        var configuration = CreateConfiguration(new KeyValuePair<string, string?>(key, value));

        Assert.Throws<InvalidOperationException>(() => JwtSettingsValidator.Validate(configuration));
    }

    private static IConfiguration CreateConfiguration(params KeyValuePair<string, string?>[] overrides)
    {
        var settings = new Dictionary<string, string?>
        {
            ["JwtSettings:Key"] = "0123456789abcdef0123456789abcdef-extra",
            ["JwtSettings:Issuer"] = "Tests.Issuer",
            ["JwtSettings:Audience"] = "Tests.Audience",
            ["JwtSettings:DevelopmentUser"] = "test-user",
            ["JwtSettings:DevelopmentPassword"] = "test-password",
            ["JwtSettings:ExpirationMinutes"] = "30",
            ["JwtSettings:ValidateLifetime"] = "true",
            ["JwtSettings:ValidateIssuerSigningKey"] = "true",
            ["JwtSettings:ValidateIssuer"] = "true",
            ["JwtSettings:ValidateAudience"] = "true"
        };
        foreach (var pair in overrides)
            settings[pair.Key] = pair.Value;
        return new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
    }
}
