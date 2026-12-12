using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using FullstackSoftwareEngineerTask.Application.Communications;
using FullstackSoftwareEngineerTask.Application.Common.SharedResources;
using FullstackSoftwareEngineerTask.Application.DTOs.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.IdentityModel.Tokens;
namespace FullstackSoftwareEngineerTask.API.Controllers;

[ApiController, Route("api/[controller]")]
public class AuthController(
    IConfiguration configuration,
    Microsoft.Extensions.Localization.IStringLocalizer<GeneralMessages> messages) : ControllerBase
{
    [AllowAnonymous, HttpPost("Login")]
    public ActionResult<GeneralResponse<AuthTokenResponse>> Login(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] LoginRequest? request)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            var validationError = new GeneralResponse<AuthTokenResponse>(
                messages[nameof(GeneralMessages.UsernamePasswordRequired)], HttpStatusCode.BadRequest);
            return BadRequest(validationError);
        }

        var configuredUser = configuration["JwtSettings:DevelopmentUser"];
        var configuredPassword = configuration["JwtSettings:DevelopmentPassword"];
        var usernameMatches = !string.IsNullOrWhiteSpace(configuredUser) &&
            string.Equals(request.Username.Trim(), configuredUser.Trim(), StringComparison.OrdinalIgnoreCase);
        var passwordMatches = !string.IsNullOrEmpty(configuredPassword) &&
            CryptographicOperations.FixedTimeEquals(
                SHA256.HashData(Encoding.UTF8.GetBytes(request.Password)),
                SHA256.HashData(Encoding.UTF8.GetBytes(configuredPassword)));

        if (!usernameMatches || !passwordMatches)
        {
            var unauthorized = new GeneralResponse<AuthTokenResponse>(
                messages[nameof(GeneralMessages.InvalidUsernameOrPassword)], HttpStatusCode.Unauthorized);
            return Unauthorized(unauthorized);
        }

        var key = configuration["JwtSettings:Key"]!;
        var issuer = configuration["JwtSettings:Issuer"]!;
        var audience = configuration["JwtSettings:Audience"]!;
        var expiresAtUtc = DateTime.UtcNow.AddMinutes(configuration.GetValue("JwtSettings:ExpirationMinutes", 60));
        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims:
            [
                new Claim(ClaimTypes.Name, configuredUser!.Trim()),
                new Claim(JwtRegisteredClaimNames.Sub, configuredUser.Trim()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            ],
            expires: expiresAtUtc,
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                SecurityAlgorithms.HmacSha256));

        var tokenResponse = new AuthTokenResponse(
            new JwtSecurityTokenHandler().WriteToken(token), expiresAtUtc, "Bearer");
        return Ok(new GeneralResponse<AuthTokenResponse>(tokenResponse, messages[nameof(GeneralMessages.LoginSuccessful)]));
    }

    [AllowAnonymous, HttpGet("Me")]
    public ActionResult<CurrentUserResponse> Me() => Ok(new CurrentUserResponse(User.Identity?.Name));
}
