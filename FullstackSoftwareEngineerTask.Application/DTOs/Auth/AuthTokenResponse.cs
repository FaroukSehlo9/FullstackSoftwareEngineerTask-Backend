namespace FullstackSoftwareEngineerTask.Application.DTOs.Auth;

public record AuthTokenResponse(string AccessToken, DateTime ExpiresAtUtc, string TokenType);
