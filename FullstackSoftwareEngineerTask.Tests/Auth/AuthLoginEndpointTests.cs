using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace FullstackSoftwareEngineerTask.Tests.Auth;

public sealed class AuthLoginEndpointTests : IClassFixture<AuthApiFactory>
{
    private readonly HttpClient _client;

    public AuthLoginEndpointTests(AuthApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Login_WithConfiguredCredentials_ReturnsBearerTokenAndExpiration()
    {
        using var response = await PostLoginAsync("CONFIGURED-USER", AuthApiFactory.Password);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.True(json.RootElement.GetProperty("success").GetBoolean());
        var resource = json.RootElement.GetProperty("resource");
        Assert.False(string.IsNullOrWhiteSpace(resource.GetProperty("accessToken").GetString()));
        Assert.Equal("Bearer", resource.GetProperty("tokenType").GetString());
        Assert.True(resource.GetProperty("expiresAtUtc").GetDateTime() > DateTime.UtcNow);
    }

    [Theory]
    [InlineData("someone-else", AuthApiFactory.Password)]
    [InlineData(AuthApiFactory.Username, "incorrect-password")]
    public async Task Login_WithInvalidCredentials_ReturnsUnauthorizedWithoutToken(string username, string password)
    {
        using var response = await PostLoginAsync(username, password);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.False(json.RootElement.GetProperty("success").GetBoolean());
        Assert.Contains("Invalid username or password", json.RootElement.GetProperty("message").GetString());
        Assert.Equal(JsonValueKind.Null, json.RootElement.GetProperty("resource").ValueKind);
    }

    [Theory]
    [InlineData("{\"username\":\"\",\"password\":\"secret\"}")]
    [InlineData("{\"username\":\"tester\",\"password\":\" \"}")]
    [InlineData("{\"password\":\"secret\"}")]
    [InlineData("{\"username\":\"tester\"}")]
    [InlineData("null")]
    public async Task Login_WithMissingOrBlankCredentials_ReturnsValidationResponse(string body)
    {
        using var response = await _client.PostAsync("/api/Auth/Login", JsonContent(body));

        await AssertValidationFailureAsync(response);
    }

    [Fact]
    public async Task Login_WithEmptyRequestBody_ReturnsValidationResponse()
    {
        using var response = await _client.PostAsync("/api/Auth/Login", new StringContent(string.Empty, Encoding.UTF8, "application/json"));

        await AssertValidationFailureAsync(response);
    }

    [Fact]
    public async Task Me_RequiresBearerTokenAndAcceptsTokenFromLogin()
    {
        using var anonymousResponse = await _client.GetAsync("/api/Auth/Me");
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousResponse.StatusCode);

        using var loginResponse = await PostLoginAsync(AuthApiFactory.Username, AuthApiFactory.Password);
        loginResponse.EnsureSuccessStatusCode();
        using var loginJson = JsonDocument.Parse(await loginResponse.Content.ReadAsStringAsync());
        var token = loginJson.RootElement.GetProperty("resource").GetProperty("accessToken").GetString();
        Assert.False(string.IsNullOrWhiteSpace(token));

        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/Auth/Me");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var authorizedResponse = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, authorizedResponse.StatusCode);
        using var meJson = JsonDocument.Parse(await authorizedResponse.Content.ReadAsStringAsync());
        Assert.Equal(AuthApiFactory.Username, meJson.RootElement.GetProperty("name").GetString());
    }

    private Task<HttpResponseMessage> PostLoginAsync(string username, string password) =>
        _client.PostAsync("/api/Auth/Login", JsonContent(JsonSerializer.Serialize(new { username, password })));

    private static StringContent JsonContent(string json) => new(json, Encoding.UTF8, "application/json");

    private static async Task AssertValidationFailureAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.False(json.RootElement.GetProperty("success").GetBoolean());
        Assert.Contains("Username and password are required", json.RootElement.GetProperty("message").GetString());
        Assert.Equal(JsonValueKind.Null, json.RootElement.GetProperty("resource").ValueKind);
    }
}

public sealed class AuthApiFactory : WebApplicationFactory<Program>
{
    public const string Username = "configured-user";
    public const string Password = "a-test-password-with-enough-entropy";
    private const string SigningKey = "0123456789abcdef0123456789abcdef-test-key";

    public AuthApiFactory()
    {
        Environment.SetEnvironmentVariable("JwtSettings__Key", SigningKey);
        Environment.SetEnvironmentVariable("JwtSettings__Issuer", "JwtEndpointTests.Issuer");
        Environment.SetEnvironmentVariable("JwtSettings__Audience", "JwtEndpointTests.Audience");
        Environment.SetEnvironmentVariable("JwtSettings__ExpirationMinutes", "10");
        Environment.SetEnvironmentVariable("JwtSettings__DevelopmentUser", Username);
        Environment.SetEnvironmentVariable("JwtSettings__DevelopmentPassword", Password);
    }
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(
            new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = "Server=(localdb)\\MSSQLLocalDB;Database=JwtEndpointTests;Trusted_Connection=True;TrustServerCertificate=True",
                ["JwtSettings:Key"] = SigningKey,
                ["JwtSettings:Issuer"] = "JwtEndpointTests.Issuer",
                ["JwtSettings:Audience"] = "JwtEndpointTests.Audience",
                ["JwtSettings:ExpirationMinutes"] = "10",
                ["JwtSettings:DevelopmentUser"] = Username,
                ["JwtSettings:DevelopmentPassword"] = Password,
                ["Swagger:Enabled"] = "false"
            }));
    }
}



