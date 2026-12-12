using Microsoft.Extensions.Configuration;
namespace FullstackSoftwareEngineerTask.API.Utilities;
public static class JwtSettingsValidator
{
    public static void Validate(IConfiguration configuration)
    {
        if (configuration.GetValue<int>("JwtSettings:ExpirationMinutes", 60) is <= 0 or > 1440)
            throw new InvalidOperationException("JwtSettings:ExpirationMinutes must be between 1 and 1440.");
    }
}
