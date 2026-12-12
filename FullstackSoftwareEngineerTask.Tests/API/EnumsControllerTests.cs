using System.Net;
using System.Text.Json;
using FullstackSoftwareEngineerTask.Tests.Auth;

namespace FullstackSoftwareEngineerTask.Tests.API;

public class EnumsControllerTests : IClassFixture<AuthApiFactory>
{
    private readonly HttpClient _client;

    public EnumsControllerTests(AuthApiFactory factory) => _client = factory.CreateClient();

    [Fact]
    public async Task GetAllEnums_IsAnonymousAndReturnsEnumValues()
    {
        using var response = await _client.GetAsync("/api/enums");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var enums = json.RootElement.GetProperty("resource");
        Assert.Contains(enums.EnumerateArray(), item => item.GetProperty("enumName").GetString() == "TrackStatus");
        Assert.Contains(enums.EnumerateArray(), item => item.GetProperty("enumName").GetString() == "DistributionStatus");
        Assert.Contains(enums.EnumerateArray().SelectMany(item => item.GetProperty("values").EnumerateArray()),
            value => value.GetProperty("name").GetString() == "Draft" && value.GetProperty("value").GetInt32() == 0);
    }

    [Fact]
    public async Task GetEnumByName_IsCaseInsensitiveAndReturnsValues()
    {
        using var response = await _client.GetAsync("/api/enums/tRaCkStAtUs");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var enumDto = json.RootElement.GetProperty("resource");
        Assert.Equal("TrackStatus", enumDto.GetProperty("enumName").GetString());
        Assert.Equal(new[] { "Draft", "Submitted", "Distributed" },
            enumDto.GetProperty("values").EnumerateArray().Select(value => value.GetProperty("name").GetString()));
    }

    [Theory]
    [InlineData("TrackStatus", "Draft")]
    [InlineData("DistributionStatus", "Pending")]
    public async Task GetExplicitEnumEndpoint_ReturnsValues(string enumName, string firstValue)
    {
        using var response = await _client.GetAsync($"/api/enums/{enumName}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(enumName, json.RootElement.GetProperty("resource").GetProperty("enumName").GetString());
        Assert.Equal(firstValue, json.RootElement.GetProperty("resource").GetProperty("values")[0].GetProperty("name").GetString());
    }

    [Theory]
    [InlineData("TrackStatus")]
    [InlineData("DistributionStatus")]
    public async Task SwaggerDocument_ExposesExplicitCommonEnumPaths(string enumName)
    {
        using var response = await _client.GetAsync("/swagger/v1/swagger.json");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var operation = json.RootElement.GetProperty("paths")
            .GetProperty($"/api/Enums/{enumName}")
            .GetProperty("get");
        Assert.Contains(operation.GetProperty("tags").EnumerateArray(), tag => tag.GetString() == "Enums");
        var schema = operation.GetProperty("responses").GetProperty("200")
            .GetProperty("content").GetProperty("application/json").GetProperty("schema");
        Assert.True(schema.TryGetProperty("$ref", out _) ||
            schema.GetProperty("properties").TryGetProperty("resource", out _));
    }

    [Theory]
    [InlineData("en", "Enum not found.")]
    [InlineData("ar", "لم يتم العثور على التعداد.")]
    public async Task GetEnumByName_ReturnsLocalizedNotFound(string language, string message)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/enums/not-an-enum");
        request.Headers.AcceptLanguage.ParseAdd(language);

        using var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.False(json.RootElement.GetProperty("success").GetBoolean());
        Assert.Equal(message, json.RootElement.GetProperty("message").GetString());
        Assert.Equal(404, json.RootElement.GetProperty("status").GetInt32());
        Assert.Equal(JsonValueKind.Null, json.RootElement.GetProperty("resource").ValueKind);
    }
}
