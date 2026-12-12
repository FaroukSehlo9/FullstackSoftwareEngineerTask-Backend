using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FullstackSoftwareEngineerTask.Tests.Auth;

namespace FullstackSoftwareEngineerTask.Tests.Artists;

public class TracksAccessTests : IClassFixture<AuthApiFactory>
{
    private readonly HttpClient _client;

    public TracksAccessTests(AuthApiFactory factory) => _client = factory.CreateClient();

    [Fact]
    public async Task GetTracks_IsAnonymousAndSupportsFilters()
    {
        using var response = await _client.GetAsync("/api/tracks");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.True(json.RootElement.GetProperty("resource").GetArrayLength() >= 9);
        var desertLights = json.RootElement.GetProperty("resource").EnumerateArray()
            .Single(track => track.GetProperty("title").GetString() == "Desert Lights");
        Assert.Equal("Amal Al-Kuwari", desertLights.GetProperty("artistName").GetString());

        using var filtered = await _client.GetAsync("/api/tracks?artistId=10000000-0000-0000-0000-000000000001&genre=pop&status=Distributed");
        using var filteredJson = JsonDocument.Parse(await filtered.Content.ReadAsStringAsync());
        var tracks = filteredJson.RootElement.GetProperty("resource");
        Assert.Contains("Desert Lights", tracks.EnumerateArray().Select(track => track.GetProperty("title").GetString()));

        using var genreResponse = await _client.GetAsync("/api/tracks?genre=Jazz");
        using var genreJson = JsonDocument.Parse(await genreResponse.Content.ReadAsStringAsync());
        Assert.Equal(1, genreJson.RootElement.GetProperty("resource").GetArrayLength());

        using var statusResponse = await _client.GetAsync("/api/tracks?status=Draft");
        using var statusJson = JsonDocument.Parse(await statusResponse.Content.ReadAsStringAsync());
        Assert.True(statusJson.RootElement.GetProperty("resource").GetArrayLength() >= 3);

        using var classicalResponse = await _client.GetAsync("/api/tracks?genre=Classical%20Fusion");
        using var classicalJson = JsonDocument.Parse(await classicalResponse.Content.ReadAsStringAsync());
        Assert.Equal(1, classicalJson.RootElement.GetProperty("resource").GetArrayLength());
    }

    [Theory]
    [InlineData("en", "DSPs retrieved.")]
    [InlineData("ar", "تم استرجاع منصات التوزيع بنجاح.")]
    public async Task GetDsps_IsAnonymousAndLocalizesResponse(string language, string expectedMessage)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/dsps");
        request.Headers.AcceptLanguage.ParseAdd(language);

        using var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(expectedMessage, json.RootElement.GetProperty("message").GetString());
        Assert.Equal(3, json.RootElement.GetProperty("resourceCount").GetInt32());
        Assert.Equal(new[] { "Apple Music", "Spotify", "YouTube" },
            json.RootElement.GetProperty("resource").EnumerateArray().Select(dsp => dsp.GetProperty("name").GetString()));
    }

    [Fact]
    public async Task PostTrack_RequiresBearerToken()
    {
        using var response = await _client.PostAsync("/api/tracks", TrackRequest("QZNEW2600001"));
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task PostTrack_CreatesAndRejectsDuplicateIsrc()
    {
        var token = await GetTokenAsync();
        using var firstRequest = TrackPostRequest(token, TrackRequest("QZNEW2600001"));
        using var firstResponse = await _client.SendAsync(firstRequest);
        Assert.Equal(HttpStatusCode.OK, firstResponse.StatusCode);
        using var firstJson = JsonDocument.Parse(await firstResponse.Content.ReadAsStringAsync());
        Assert.True(firstJson.RootElement.GetProperty("success").GetBoolean());

        using var duplicateRequest = TrackPostRequest(token, TrackRequest("qznew2600001"));
        using var duplicateResponse = await _client.SendAsync(duplicateRequest);
        Assert.Equal(HttpStatusCode.Conflict, duplicateResponse.StatusCode);
        using var duplicateJson = JsonDocument.Parse(await duplicateResponse.Content.ReadAsStringAsync());
        Assert.Equal("A track with this ISRC already exists.", duplicateJson.RootElement.GetProperty("message").GetString());
    }

    [Fact]
    public async Task PostTrack_ReturnsNotFoundForMissingArtist()
    {
        var token = await GetTokenAsync();
        using var request = TrackPostRequest(token, TrackRequest("QZNEW2600002", "ffffffff-ffff-ffff-ffff-ffffffffffff"));
        using var response = await _client.SendAsync(request);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("en", "Tracks retrieved.")]
    [InlineData("ar", "تم استرجاع المقطوعات بنجاح.")]
    public async Task GetTracks_LocalizesResponse(string language, string message)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/tracks");
        request.Headers.AcceptLanguage.ParseAdd(language);
        using var response = await _client.SendAsync(request);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(message, json.RootElement.GetProperty("message").GetString());
    }

    private async Task<string> GetTokenAsync()
    {
        using var response = await _client.PostAsync("/api/Auth/Login", new StringContent(
            "{\"username\":\"farouk\",\"password\":\"admin\"}", Encoding.UTF8, "application/json"));
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return json.RootElement.GetProperty("resource").GetProperty("accessToken").GetString()!;
    }

    private static HttpRequestMessage TrackPostRequest(string token, StringContent content)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/tracks") { Content = content };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return request;
    }

    private static StringContent TrackRequest(string isrc, string artistId = "10000000-0000-0000-0000-000000000001") => new(
        JsonSerializer.Serialize(new { title = "New Track", artistId, isrc, releaseDate = "2026-10-25", genre = "Pop", status = 0 }),
        Encoding.UTF8, "application/json");
}
