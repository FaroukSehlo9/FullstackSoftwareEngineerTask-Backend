using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using Microsoft.AspNetCore.DataProtection;
using FullstackSoftwareEngineerTask.Domain.IRepositories;
using FullstackSoftwareEngineerTask.Infrastructure.Persistence;
using FullstackSoftwareEngineerTask.Infrastructure.Seeding;

namespace FullstackSoftwareEngineerTask.Tests.Auth;

public class AuthLoginEndpointTests : IClassFixture<AuthApiFactory>
{
    private readonly HttpClient _client;

    public AuthLoginEndpointTests(AuthApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Login_WithConfiguredCredentials_ReturnsBearerTokenAndExpiration()
    {
        using var response = await PostLoginAsync(AuthApiFactory.Username.ToUpperInvariant(), AuthApiFactory.Password);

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
    public async Task Me_RequiresTokenAndReturnsClaimsForAuthenticatedUser()
    {
        using var anonymousResponse = await _client.GetAsync("/api/Auth/Me");
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousResponse.StatusCode);
        using (var anonymousJson = JsonDocument.Parse(await anonymousResponse.Content.ReadAsStringAsync()))
        {
            Assert.False(anonymousJson.RootElement.GetProperty("success").GetBoolean());
            Assert.Equal(JsonValueKind.Null, anonymousJson.RootElement.GetProperty("resource").ValueKind);
        }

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

    [Fact]
    public async Task Cors_PreflightAllowsConfiguredFrontendOrigin()
    {
        using var request = new HttpRequestMessage(HttpMethod.Options, "/api/tracks")
        {
            Headers = { { "Origin", "http://localhost:4200" }, { "Access-Control-Request-Method", "POST" } }
        };

        using var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal("http://localhost:4200", response.Headers.GetValues("Access-Control-Allow-Origin").Single());
        Assert.Contains("POST", response.Headers.GetValues("Access-Control-Allow-Methods").Single());
    }

    [Theory]
    [InlineData("/api/unknown-route")]
    [InlineData("/api/tracks/not-a-guid/details")]
    public async Task UnknownRoutes_ReturnLocalizedGeneralResponse404(string path)
    {
        using var response = await _client.GetAsync(path);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.False(json.RootElement.GetProperty("success").GetBoolean());
        Assert.Equal(404, json.RootElement.GetProperty("status").GetInt32());
        Assert.Equal(JsonValueKind.Null, json.RootElement.GetProperty("resource").ValueKind);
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

public class AuthApiFactory : WebApplicationFactory<Program>
{
    public const string Username = "api-test-user";
    public const string Password = "test-only-password";
    private const string SigningKey = "0123456789abcdef0123456789abcdef-test-key";
    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private readonly Dictionary<string, string?> _originalEnvironment = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(
            new Dictionary<string, string?>
            {
                ["JwtSettings:Key"] = SigningKey,
                ["JwtSettings:Issuer"] = "JwtEndpointTests.Issuer",
                ["JwtSettings:Audience"] = "JwtEndpointTests.Audience",
                ["JwtSettings:ExpirationMinutes"] = "10",
                ["Auth:Username"] = Username,
                ["Auth:Password"] = Password
            }));
        builder.ConfigureTestServices(services =>
        {
            services.AddDataProtection().UseEphemeralDataProtectionProvider();
            services.RemoveAll<DbContextOptions<DBContext>>();
            services.RemoveAll<DBContext>();
            services.RemoveAll<Microsoft.EntityFrameworkCore.Infrastructure.IDbContextOptionsConfiguration<DBContext>>();
            services.AddDbContext<DBContext>(options => options.UseSqlite(_connection));
        });
    }

    public AuthApiFactory()
    {
        SetTestEnvironmentVariable("JwtSettings__Key", SigningKey);
        SetTestEnvironmentVariable("JwtSettings__Issuer", "JwtEndpointTests.Issuer");
        SetTestEnvironmentVariable("JwtSettings__Audience", "JwtEndpointTests.Audience");
        SetTestEnvironmentVariable("JwtSettings__ExpirationMinutes", "10");
        SetTestEnvironmentVariable("Auth__Username", Username);
        SetTestEnvironmentVariable("Auth__Password", Password);
        _connection.Open();
        EnsureTestDatabaseAsync().GetAwaiter().GetResult();
    }

    private void SetTestEnvironmentVariable(string name, string value)
    {
        _originalEnvironment[name] = Environment.GetEnvironmentVariable(name);
        Environment.SetEnvironmentVariable(name, value);
    }

    private async Task EnsureTestDatabaseAsync()
    {
        var options = new DbContextOptionsBuilder<DBContext>().UseSqlite(_connection).Options;
        await using var context = new DBContext(options);
        await context.Database.EnsureCreatedAsync();
        var unitOfWork = new FullstackSoftwareEngineerTask.Infrastructure.Repositories.UnitOfWork(
            context,
            new FullstackSoftwareEngineerTask.Infrastructure.Repositories.ArtistRepository(context),
            new FullstackSoftwareEngineerTask.Infrastructure.Repositories.TrackRepository(context),
            new FullstackSoftwareEngineerTask.Infrastructure.Repositories.DspRepository(context),
            new FullstackSoftwareEngineerTask.Infrastructure.Repositories.TrackDistributionRepository(context));
        await new DatabaseSeeder(unitOfWork).SeedAsync();
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _connection.Dispose();
            foreach (var (name, value) in _originalEnvironment)
                Environment.SetEnvironmentVariable(name, value);
        }
    }
}



