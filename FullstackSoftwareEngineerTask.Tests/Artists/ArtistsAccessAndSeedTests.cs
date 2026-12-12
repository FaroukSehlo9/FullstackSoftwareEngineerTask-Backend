using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FullstackSoftwareEngineerTask.Tests.Auth;

namespace FullstackSoftwareEngineerTask.Tests.Artists;

public class ArtistsAccessAndSeedTests : IClassFixture<AuthApiFactory>
{
    private readonly HttpClient _client;

    public ArtistsAccessAndSeedTests(AuthApiFactory factory) => _client = factory.CreateClient();

    [Fact]
    public async Task GetArtists_IsAnonymousAndReturnsArtistResults()
    {
        using var response = await _client.GetAsync("/api/artists");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(3, json.RootElement.GetProperty("resource").GetArrayLength());
        Assert.Equal("Amal Al-Kuwari", json.RootElement.GetProperty("resource")[0].GetProperty("name").GetString());
    }

    [Theory]
    [InlineData("en", "Artists retrieved.")]
    [InlineData("ar-EG", "تم استرجاع الفنانين بنجاح.")]
    public async Task GetArtists_LocalizesResponseMessage(string language, string expectedMessage)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/artists");
        request.Headers.AcceptLanguage.ParseAdd(language);

        using var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(expectedMessage, json.RootElement.GetProperty("message").GetString());
    }

    [Fact]
    public async Task PostArtist_RequiresBearerToken()
    {
        using var response = await _client.PostAsync("/api/artists", ArtistRequest());

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("utf-8", response.Content.Headers.ContentType?.CharSet);
        Assert.Equal("Bearer", response.Headers.WwwAuthenticate.Single().Scheme);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.False(json.RootElement.GetProperty("success").GetBoolean());
        Assert.Equal("Login required", json.RootElement.GetProperty("message").GetString());
        Assert.Equal(401, json.RootElement.GetProperty("status").GetInt32());
        Assert.Equal(JsonValueKind.Null, json.RootElement.GetProperty("resource").ValueKind);
        Assert.Equal(0, json.RootElement.GetProperty("resourceCount").GetInt32());
    }

    [Fact]
    public async Task PostArtist_ArabicUnauthorizedResponseIsLocalized()
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/artists") { Content = ArtistRequest() };
        request.Headers.AcceptLanguage.ParseAdd("ar-EG");

        using var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.False(json.RootElement.GetProperty("success").GetBoolean());
        Assert.Equal("مطلوب تسجيل الدخول", json.RootElement.GetProperty("message").GetString());
        Assert.Equal(401, json.RootElement.GetProperty("status").GetInt32());
        Assert.Equal(JsonValueKind.Null, json.RootElement.GetProperty("resource").ValueKind);
        Assert.Equal(0, json.RootElement.GetProperty("resourceCount").GetInt32());
    }

    [Fact]
    public async Task PostArtist_AcceptsValidBearerToken()
    {
        using var loginResponse = await _client.PostAsync("/api/Auth/Login", new StringContent(
            "{\"username\":\"farouk\",\"password\":\"admin\"}", Encoding.UTF8, "application/json"));
        loginResponse.EnsureSuccessStatusCode();
        using var loginJson = JsonDocument.Parse(await loginResponse.Content.ReadAsStringAsync());
        var token = loginJson.RootElement.GetProperty("resource").GetProperty("accessToken").GetString();
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/artists") { Content = ArtistRequest() };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private static StringContent ArtistRequest() => new(
        "{\"name\":\"New Artist\",\"email\":\"new@example.com\",\"country\":\"Lebanon\"}",
        Encoding.UTF8, "application/json");

}
