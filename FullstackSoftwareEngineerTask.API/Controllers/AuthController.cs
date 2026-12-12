using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
namespace FullstackSoftwareEngineerTask.API.Controllers;
[ApiController, Route("api/[controller]")]
public sealed class AuthController(IConfiguration configuration) : ControllerBase
{
    [AllowAnonymous, HttpPost("Login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var user = configuration["JwtSettings:DevelopmentUser"] ?? "admin";
        var password = configuration["JwtSettings:DevelopmentPassword"] ?? "change-me";
        if (!string.Equals(request.Username, user, StringComparison.Ordinal) || !string.Equals(request.Password, password, StringComparison.Ordinal)) return Unauthorized();
        var key = configuration["JwtSettings:Key"]!;
        var expires = DateTime.UtcNow.AddMinutes(configuration.GetValue("JwtSettings:ExpirationMinutes", 60));
        var token = new JwtSecurityToken(configuration["JwtSettings:Issuer"], configuration["JwtSettings:Audience"], [new Claim(ClaimTypes.Name, request.Username)], expires: expires,
            signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), SecurityAlgorithms.HmacSha256));
        return Ok(new { accessToken = new JwtSecurityTokenHandler().WriteToken(token), expiresAtUtc = expires });
    }
    [Authorize, HttpGet("Me")]
    public IActionResult Me() => Ok(new { name = User.Identity?.Name });
}
public sealed record LoginRequest(string Username, string Password);
