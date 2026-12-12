using FullstackSoftwareEngineerTask.API.Configuration;
using Microsoft.Extensions.Options;

namespace FullstackSoftwareEngineerTask.API.Services;

/// <summary>
/// Encapsulates writing, reading, and clearing the refresh-token HttpOnly cookie.
/// The service intentionally does not log or expose the raw token value.
/// </summary>
public sealed class RefreshTokenCookieService
{
    private readonly RefreshTokenCookieOptions _options;

    public RefreshTokenCookieService(IOptions<RefreshTokenCookieOptions> options)
    {
        _options = options.Value;
    }

    /// <summary>Returns true when the cookie flow is enabled in configuration.</summary>
    public bool IsEnabled => _options.Enabled;
    public bool IsNativeRequest(HttpRequest request) => _options.AllowLegacyBody &&
        string.Equals(request.Headers["X-Auth-Transport"], "native", StringComparison.OrdinalIgnoreCase) &&
        string.IsNullOrWhiteSpace(TryReadRefreshTokenCookie(request));
    public bool HasUnsupportedNativeRequest(HttpRequest request) =>
        (request.Headers.ContainsKey("X-Auth-Transport") || !_options.Enabled) && !IsNativeRequest(request);


    /// <summary>
    /// Appends the refresh-token cookie to the response.
    /// The raw token value is written only into the cookie — never into a log or response body.
    /// </summary>
    public void SetRefreshTokenCookie(
        HttpResponse response,
        string rawToken,
        DateTime expiresAtUtc)
    {
        if (!_options.Enabled)
            return;

        var sameSite = _options.ResolveSameSite();

        // SameSite=None requires Secure. Fail loudly rather than silently
        // downgrade to an insecure configuration.
        if (sameSite == SameSiteMode.None && !_options.Secure)
        {
            throw new InvalidOperationException(
                "Auth:Cookie:SameSite is 'None' but Auth:Cookie:Secure is false. " +
                "SameSite=None requires Secure=true. " +
                "Review your deployment topology and cookie configuration.");
        }

        response.Cookies.Append(
            _options.Name,
            rawToken,
            new CookieOptions
            {
                HttpOnly = true,
                Secure   = _options.Secure,
                SameSite = sameSite,
                Path     = _options.Path,
                Expires  = new DateTimeOffset(expiresAtUtc, TimeSpan.Zero),
                MaxAge = expiresAtUtc > DateTime.UtcNow ? expiresAtUtc - DateTime.UtcNow : TimeSpan.Zero,
                IsEssential = true  // GDPR: auth cookie is essential
            });
    }

    /// <summary>
    /// Attempts to read the raw refresh token from the request cookie.
    /// Returns null when the cookie is absent or the flow is disabled.
    /// </summary>
    public string? TryReadRefreshTokenCookie(HttpRequest request)
    {
        if (!_options.Enabled)
            return null;

        request.Cookies.TryGetValue(_options.Name, out var value);
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }

    /// <summary>
    /// Clears the refresh-token cookie (e.g. on logout).
    /// Uses the same path/name/secure/samesite as the original to ensure the browser
    /// matches and deletes the cookie.
    /// </summary>
    public void ClearRefreshTokenCookie(HttpResponse response)
    {
        if (!_options.Enabled)
            return;

        response.Cookies.Delete(
            _options.Name,
            new CookieOptions
            {
                HttpOnly = true,
                Secure   = _options.Secure,
                SameSite = _options.ResolveSameSite(),
                Path     = _options.Path
            });
    }
}


