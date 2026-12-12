namespace FullstackSoftwareEngineerTask.Application.DTOs.Auth;

public sealed record AuthTokenResponse(string AccessToken, DateTime ExpiresAtUtc, string TokenType);
