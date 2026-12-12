using Microsoft.Extensions.Options;
namespace FullstackSoftwareEngineerTask.API.Configuration;

public sealed class RefreshTokenCookieOptions
{
    public string Name { get; set; } = "__Host-refresh_token";
    public string Path { get; set; } = "/";
    public string SameSite { get; set; } = "None";
    public bool Secure { get; set; } = true;
    public bool Enabled { get; set; } = true;
    // Native clients must explicitly request transport via X-Auth-Transport: native.
    public bool AllowLegacyBody { get; set; } = false;
    public SameSiteMode ResolveSameSite() => SameSite?.ToUpperInvariant() switch
    {
        "STRICT" => SameSiteMode.Strict,
        "LAX" => SameSiteMode.Lax,
        "NONE" => SameSiteMode.None,
        _ => throw new InvalidOperationException("Invalid Auth:Cookie:SameSite.")
    };
}

public sealed class RefreshTokenCookieOptionsValidator(IWebHostEnvironment environment) : IValidateOptions<RefreshTokenCookieOptions>
{
    public ValidateOptionsResult Validate(string? name, RefreshTokenCookieOptions o)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(o.Name) || o.Name.Any(c => c <= 32 || c >= 127 || c == (char)92 || "()<>@,;:\"/[]?={}".Contains(c))) errors.Add("Invalid cookie name.");
        if (string.IsNullOrWhiteSpace(o.Path) || !o.Path.StartsWith('/') || o.Path.Any(c => c <= 32 || c == ';')) errors.Add("Invalid cookie path.");
        if (!new[] { "Strict", "Lax", "None" }.Contains(o.SameSite, StringComparer.OrdinalIgnoreCase)) errors.Add("Invalid SameSite value.");
        if ((!environment.IsDevelopment() || string.Equals(o.SameSite, "None", StringComparison.OrdinalIgnoreCase)) && !o.Secure) errors.Add("Secure cookies are required outside Development and with SameSite=None.");
        if (o.Name?.StartsWith("__Host-", StringComparison.OrdinalIgnoreCase) == true && (!o.Secure || o.Path != "/")) errors.Add("__Host- requires Secure=true and Path=/.");
        if (o.Name?.StartsWith("__Secure-", StringComparison.OrdinalIgnoreCase) == true && !o.Secure) errors.Add("__Secure- requires Secure=true.");
        if (!o.Enabled && !o.AllowLegacyBody) errors.Add("At least one refresh transport must be enabled.");
        return errors.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errors);
    }
}

