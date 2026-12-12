using System.Text;
using Microsoft.Extensions.Configuration;
namespace FullstackSoftwareEngineerTask.API.Utilities;
public static class JwtSettingsValidator
{
    public static void Validate(IConfiguration configuration)
    {
        var signingKey = configuration["JwtSettings:Key"];
        if (string.IsNullOrWhiteSpace(signingKey) || Encoding.UTF8.GetByteCount(signingKey) < 32)
            throw new InvalidOperationException("JwtSettings:Key must contain at least 32 UTF-8 bytes.");
        if (string.IsNullOrWhiteSpace(configuration["JwtSettings:Issuer"]))
            throw new InvalidOperationException("JwtSettings:Issuer is required.");
        if (string.IsNullOrWhiteSpace(configuration["JwtSettings:Audience"]))
            throw new InvalidOperationException("JwtSettings:Audience is required.");
        if (string.IsNullOrWhiteSpace(configuration["Auth:Username"]))
            throw new InvalidOperationException("Auth:Username must be configured by the deployment environment.");
        if (string.IsNullOrWhiteSpace(configuration["Auth:Password"]))
            throw new InvalidOperationException("Auth:Password must be configured by the deployment environment.");
        foreach (var option in new[] { "ValidateLifetime", "ValidateIssuerSigningKey", "ValidateIssuer", "ValidateAudience" })
        {
            if (!configuration.GetValue("JwtSettings:" + option, true))
                throw new InvalidOperationException($"JwtSettings:{option} must remain enabled.");
        }
        if (configuration.GetValue<int>("JwtSettings:ExpirationMinutes", 60) is <= 0 or > 1440)
            throw new InvalidOperationException("JwtSettings:ExpirationMinutes must be between 1 and 1440.");
    }
}

