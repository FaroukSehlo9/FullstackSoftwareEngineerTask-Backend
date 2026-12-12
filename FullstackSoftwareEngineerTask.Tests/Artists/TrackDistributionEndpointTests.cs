using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FullstackSoftwareEngineerTask.Tests.Auth;

namespace FullstackSoftwareEngineerTask.Tests.Artists;

public class TrackDistributionEndpointTests : IClassFixture<AuthApiFactory>
{
    private static int _isrcSequence;
    private static readonly Guid FirstDspId = Guid.Parse("30000000-0000-0000-0000-000000000001");
    private static readonly Guid SecondDspId = Guid.Parse("30000000-0000-0000-0000-000000000002");
    private readonly HttpClient _client;

    public TrackDistributionEndpointTests(AuthApiFactory factory) => _client = factory.CreateClient();

    [Fact]
    public async Task GetTrack_IsAnonymousAndReturnsDspDistributionStatuses()
    {
        var token = await GetTokenAsync();
        var trackId = await CreateTrackAsync(token);
        using var distribute = AuthorizedRequest(HttpMethod.Post, $"/api/tracks/{trackId}/distribute", new { dspIds = new[] { FirstDspId, SecondDspId } }, token);
        using var distributed = await _client.SendAsync(distribute);
        Assert.Equal(HttpStatusCode.Created, distributed.StatusCode);

        using var response = await _client.GetAsync($"/api/tracks/{trackId}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("New Track", json.RootElement.GetProperty("resource").GetProperty("title").GetString());
        Assert.Equal("Amal Al-Kuwari", json.RootElement.GetProperty("resource").GetProperty("artistName").GetString());
        var distributions = json.RootElement.GetProperty("resource").GetProperty("distributions");
        Assert.Equal(2, distributions.GetArrayLength());
        Assert.All(distributions.EnumerateArray(), distribution => Assert.Equal("Pending", distribution.GetProperty("status").GetString()));
    }

    [Fact]
    public async Task GetTrackFullDetails_IsAnonymousAndReturnsTrackArtistAndDspDetails()
    {
        var token = await GetTokenAsync();
        var trackId = await CreateTrackAsync(token);
        using var distribute = AuthorizedRequest(HttpMethod.Post, $"/api/tracks/{trackId}/distribute",
            new { dspIds = new[] { FirstDspId, SecondDspId } }, token);
        using var distributed = await _client.SendAsync(distribute);
        Assert.Equal(HttpStatusCode.Created, distributed.StatusCode);
        using var distributionJson = JsonDocument.Parse(await distributed.Content.ReadAsStringAsync());
        var distributionIds = distributionJson.RootElement.GetProperty("resource").EnumerateArray()
            .Select(item => item.GetProperty("id").GetGuid()).ToArray();

        using var response = await _client.GetAsync($"/api/tracks/{trackId}/details");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var resource = json.RootElement.GetProperty("resource");
        Assert.Equal(trackId, resource.GetProperty("id").GetGuid());
        Assert.Equal("New Track", resource.GetProperty("title").GetString());
        Assert.StartsWith("QZ", resource.GetProperty("isrc").GetString());
        Assert.Equal("Pop", resource.GetProperty("genre").GetString());
        Assert.Equal("Submitted", resource.GetProperty("status").GetString());

        var artist = Assert.Single(resource.GetProperty("artists").EnumerateArray());
        Assert.Equal("Amal Al-Kuwari", artist.GetProperty("name").GetString());
        Assert.Equal("amal.alkuwari@example.com", artist.GetProperty("email").GetString());
        Assert.Equal("Qatar", artist.GetProperty("country").GetString());

        var dsps = resource.GetProperty("dsps").EnumerateArray().ToArray();
        Assert.Equal(2, dsps.Length);
        Assert.All(dsps, dsp =>
        {
            Assert.Contains(dsp.GetProperty("dspName").GetString(), new[] { "Spotify", "Apple Music" });
            Assert.Contains(dsp.GetProperty("distributionId").GetGuid(), distributionIds);
            Assert.Equal("Pending", dsp.GetProperty("status").GetString());
            Assert.True(dsp.GetProperty("submittedAt").GetDateTime() <= DateTime.UtcNow);
        });
    }

    [Theory]
    [InlineData("en", "Track not found.")]
    [InlineData("ar", "لم يتم العثور على المقطوعة.")]
    public async Task GetTrackFullDetails_ReturnsLocalizedNotFound(string language, string expectedMessage)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"/api/tracks/{Guid.NewGuid()}/details");
        request.Headers.AcceptLanguage.ParseAdd(language);

        using var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(expectedMessage, json.RootElement.GetProperty("message").GetString());
    }

    [Theory]
    [InlineData("en", "Track not found.")]
    [InlineData("ar", "لم يتم العثور على المقطوعة.")]
    public async Task GetTrack_MissingTrackReturnsLocalizedNotFound(string language, string expectedMessage)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"/api/tracks/{Guid.NewGuid()}");
        request.Headers.AcceptLanguage.ParseAdd(language);
        using var response = await _client.SendAsync(request);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(expectedMessage, json.RootElement.GetProperty("message").GetString());
    }

    [Fact]
    public async Task DistributionEndpoints_RequireAuthenticationAndReturnStructuredUnauthorized()
    {
        var trackId = await CreateTrackAsync(await GetTokenAsync());
        using var distribute = await _client.PostAsync($"/api/tracks/{trackId}/distribute", Json(new { dspIds = new[] { FirstDspId } }));
        using var update = await _client.PatchAsync($"/api/tracks/{trackId}/status", Json(new { status = 1 }));

        await AssertUnauthorizedEnvelopeAsync(distribute);
        await AssertUnauthorizedEnvelopeAsync(update);
    }

    [Theory]
    [InlineData("en", "Track distribution submitted.")]
    [InlineData("ar", "تم إرسال المقطوعة للتوزيع.")]
    public async Task Distribute_AcceptsMultipleDspsAndLocalizesResponse(string language, string expectedMessage)
    {
        var trackId = await CreateTrackAsync(await GetTokenAsync());
        var token = await GetTokenAsync();
        using var request = AuthorizedRequest(HttpMethod.Post, $"/api/tracks/{trackId}/distribute", new { dspIds = new[] { FirstDspId, SecondDspId } }, token);
        request.Headers.AcceptLanguage.ParseAdd(language);
        using var response = await _client.SendAsync(request);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(expectedMessage, json.RootElement.GetProperty("message").GetString());
        Assert.Equal(2, json.RootElement.GetProperty("resource").GetArrayLength());
        Assert.All(json.RootElement.GetProperty("resource").EnumerateArray(), item =>
        {
            Assert.Equal("Pending", item.GetProperty("status").GetString());
            Assert.EndsWith("Z", item.GetProperty("submittedAt").GetString());
            Assert.True(item.GetProperty("submittedAt").GetDateTime() <= DateTime.UtcNow);
        });
    }

    [Fact]
    public async Task Distribute_RejectsMissingTrackInvalidDspAndDuplicateSubmission()
    {
        var token = await GetTokenAsync();
        using var missingTrack = AuthorizedRequest(HttpMethod.Post, $"/api/tracks/{Guid.NewGuid()}/distribute", new { dspIds = new[] { FirstDspId } }, token);
        using var missingTrackResponse = await _client.SendAsync(missingTrack);
        Assert.Equal(HttpStatusCode.NotFound, missingTrackResponse.StatusCode);

        var trackId = await CreateTrackAsync(token);
        using var invalidDsp = AuthorizedRequest(HttpMethod.Post, $"/api/tracks/{trackId}/distribute", new { dspIds = new[] { Guid.NewGuid() } }, token);
        using var invalidDspResponse = await _client.SendAsync(invalidDsp);
        Assert.Equal(HttpStatusCode.BadRequest, invalidDspResponse.StatusCode);

        using var first = AuthorizedRequest(HttpMethod.Post, $"/api/tracks/{trackId}/distribute", new { dspIds = new[] { FirstDspId } }, token);
        using var firstResponse = await _client.SendAsync(first);
        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);
        using var repeated = AuthorizedRequest(HttpMethod.Post, $"/api/tracks/{trackId}/distribute", new { dspIds = new[] { FirstDspId } }, token);
        using var repeatedResponse = await _client.SendAsync(repeated);
        Assert.Equal(HttpStatusCode.Conflict, repeatedResponse.StatusCode);
    }

    [Fact]
    public async Task Distribute_ValidatesEmptyAndDuplicateDspIdsWithGeneralResponse()
    {
        var token = await GetTokenAsync();
        var trackId = await CreateTrackAsync(token);
        using var duplicate = AuthorizedRequest(HttpMethod.Post, $"/api/tracks/{trackId}/distribute",
            new { dspIds = new[] { FirstDspId, FirstDspId } }, token);
        using var duplicateResponse = await _client.SendAsync(duplicate);
        Assert.Equal(HttpStatusCode.BadRequest, duplicateResponse.StatusCode);
        using var duplicateJson = JsonDocument.Parse(await duplicateResponse.Content.ReadAsStringAsync());
        Assert.Contains("DSP IDs must not be duplicated", duplicateJson.RootElement.GetProperty("message").GetString());
        Assert.Equal(JsonValueKind.Null, duplicateJson.RootElement.GetProperty("resource").ValueKind);

        using var empty = AuthorizedRequest(HttpMethod.Post, $"/api/tracks/{trackId}/distribute", new { dspIds = Array.Empty<Guid>() }, token);
        using var emptyResponse = await _client.SendAsync(empty);
        Assert.Equal(HttpStatusCode.BadRequest, emptyResponse.StatusCode);
        using var emptyJson = JsonDocument.Parse(await emptyResponse.Content.ReadAsStringAsync());
        Assert.False(emptyJson.RootElement.GetProperty("success").GetBoolean());
        Assert.Equal(JsonValueKind.Null, emptyJson.RootElement.GetProperty("resource").ValueKind);
    }

    [Fact]
    public async Task UpdateStatus_ChangesTrackStatusAndHandlesInvalidTrackOrStatus()
    {
        var token = await GetTokenAsync();
        var trackId = await CreateTrackAsync(token);
        using var invalidJump = AuthorizedRequest(HttpMethod.Patch, $"/api/tracks/{trackId}/status", new { status = 2 }, token);
        using var invalidJumpResponse = await _client.SendAsync(invalidJump);
        Assert.Equal(HttpStatusCode.BadRequest, invalidJumpResponse.StatusCode);
        using var submit = AuthorizedRequest(HttpMethod.Patch, $"/api/tracks/{trackId}/status", new { status = 1 }, token);
        using var submitResponse = await _client.SendAsync(submit);
        Assert.Equal(HttpStatusCode.OK, submitResponse.StatusCode);
        using var update = AuthorizedRequest(HttpMethod.Patch, $"/api/tracks/{trackId}/status", new { status = 2 }, token);
        using var updateResponse = await _client.SendAsync(update);
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
        using var details = await _client.GetAsync($"/api/tracks/{trackId}");
        using var detailsJson = JsonDocument.Parse(await details.Content.ReadAsStringAsync());
        Assert.Equal("Distributed", detailsJson.RootElement.GetProperty("resource").GetProperty("status").GetString());

        using var missing = AuthorizedRequest(HttpMethod.Patch, $"/api/tracks/{Guid.NewGuid()}/status", new { status = 2 }, token);
        using var missingResponse = await _client.SendAsync(missing);
        Assert.Equal(HttpStatusCode.NotFound, missingResponse.StatusCode);
        using var invalid = AuthorizedRequest(HttpMethod.Patch, $"/api/tracks/{trackId}/status", new { status = 99 }, token);
        using var invalidResponse = await _client.SendAsync(invalid);
        Assert.Equal(HttpStatusCode.BadRequest, invalidResponse.StatusCode);
        using var reverseJump = AuthorizedRequest(HttpMethod.Patch, $"/api/tracks/{trackId}/status", new { status = 0 }, token);
        using var reverseJumpResponse = await _client.SendAsync(reverseJump);
        Assert.Equal(HttpStatusCode.BadRequest, reverseJumpResponse.StatusCode);
        using var missingStatus = AuthorizedRequest(HttpMethod.Patch, $"/api/tracks/{trackId}/status", new { }, token);
        using var missingStatusResponse = await _client.SendAsync(missingStatus);
        Assert.Equal(HttpStatusCode.BadRequest, missingStatusResponse.StatusCode);
        using var missingStatusJson = JsonDocument.Parse(await missingStatusResponse.Content.ReadAsStringAsync());
        Assert.False(missingStatusJson.RootElement.GetProperty("success").GetBoolean());
        Assert.Equal(JsonValueKind.Null, missingStatusJson.RootElement.GetProperty("resource").ValueKind);
    }

    private async Task<Guid> CreateTrackAsync(string token)
    {
        var isrc = $"QZABC26{Interlocked.Increment(ref _isrcSequence) + 10000:D5}";
        using var request = AuthorizedRequest(HttpMethod.Post, "/api/tracks", new
        {
            title = "New Track", artistId = "10000000-0000-0000-0000-000000000001", isrc,
            releaseDate = "2026-10-25", genre = "Pop", status = 0
        }, token);
        using var response = await _client.SendAsync(request);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(response.Headers.Location?.ToString()));
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return json.RootElement.GetProperty("resource").GetGuid();
    }

    private async Task<string> GetTokenAsync()
    {
        using var response = await _client.PostAsync("/api/Auth/Login", Json(new { username = AuthApiFactory.Username, password = AuthApiFactory.Password }));
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return json.RootElement.GetProperty("resource").GetProperty("accessToken").GetString()!;
    }

    private static HttpRequestMessage AuthorizedRequest(HttpMethod method, string uri, object body, string token)
    {
        var request = new HttpRequestMessage(method, uri) { Content = Json(body) };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return request;
    }

    private static StringContent Json(object value) => new(JsonSerializer.Serialize(value), Encoding.UTF8, "application/json");

    private static async Task AssertUnauthorizedEnvelopeAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.False(json.RootElement.GetProperty("success").GetBoolean());
        Assert.Equal(401, json.RootElement.GetProperty("status").GetInt32());
        Assert.Equal(JsonValueKind.Null, json.RootElement.GetProperty("resource").ValueKind);
    }
}
