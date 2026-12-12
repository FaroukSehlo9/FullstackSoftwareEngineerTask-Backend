using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using FullstackSoftwareEngineerTask.Application.Communications;

namespace FullstackSoftwareEngineerTask.API.Serialization;

public class GeneralResponseJsonConverterFactory : JsonConverterFactory
{
    public override bool CanConvert(Type typeToConvert) => typeToConvert.IsGenericType &&
        typeToConvert.GetGenericTypeDefinition() == typeof(GeneralResponse<>);

    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        var resourceType = typeToConvert.GetGenericArguments()[0];
        return (JsonConverter)Activator.CreateInstance(
            typeof(GeneralResponseJsonConverter<>).MakeGenericType(resourceType), nonPublic: true)!;
    }

    private class GeneralResponseJsonConverter<T> : JsonConverter<GeneralResponse<T>>
    {
        public override GeneralResponse<T> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var document = JsonDocument.ParseValue(ref reader);
            var root = document.RootElement;
            var success = root.GetProperty("success").GetBoolean();
            var message = root.GetProperty("message").GetString() ?? string.Empty;
            var status = (HttpStatusCode)root.GetProperty("status").GetInt32();
            var resourceElement = root.GetProperty("resource");
            var resource = resourceElement.ValueKind == JsonValueKind.Null ? default : resourceElement.Deserialize<T>(options);
            var resourceCount = root.GetProperty("resourceCount").GetInt32();
            var pagination = root.TryGetProperty("pagination", out var paginationElement)
                ? paginationElement.Deserialize<PaginationMetadata>(options)
                : null;
            return success
                ? new GeneralResponse<T>(resource, message, resourceCount, status, pagination)
                : new GeneralResponse<T>(message, status);
        }

        public override void Write(Utf8JsonWriter writer, GeneralResponse<T> value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteBoolean("success", value.Success);
            writer.WriteString("message", value.Message);
            writer.WriteNumber("status", (int)value.Status);
            writer.WritePropertyName("resource");
            if (value.Success && value.Resource is not null)
                JsonSerializer.Serialize(writer, value.Resource, options);
            else
                writer.WriteNullValue();
            writer.WriteNumber("resourceCount", value.ResourceCount);
            if (value.Pagination is not null)
            {
                writer.WritePropertyName("pagination");
                JsonSerializer.Serialize(writer, value.Pagination, options);
            }
            writer.WriteEndObject();
        }
    }
}
