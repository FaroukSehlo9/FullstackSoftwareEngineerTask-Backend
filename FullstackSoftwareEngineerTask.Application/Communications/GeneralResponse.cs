using System.Net;
using System.Collections;
using System.Text.Json.Serialization;

namespace FullstackSoftwareEngineerTask.Application.Communications;

public class GeneralResponse<T>
{
    public bool Success { get; init; }
    public string Message { get; init; } = string.Empty;
    public HttpStatusCode Status { get; init; } = HttpStatusCode.OK;
    public T? Resource { get; init; }
    public int ResourceCount { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public PaginationMetadata? Pagination { get; init; }

    public GeneralResponse(T? resource, string message = "", int? resourceCount = null, HttpStatusCode status = HttpStatusCode.OK, PaginationMetadata? pagination = null)
    {
        Success = true;
        Resource = resource;
        Message = message;
        ResourceCount = resourceCount ?? (resource switch
        {
            null => 0,
            ICollection collection => collection.Count,
            _ => 1
        });
        Status = status;
        Pagination = pagination;
    }

    public GeneralResponse(string message, HttpStatusCode status)
    {
        Success = false;
        Message = message;
        Status = status;
        Resource = default(T);
        ResourceCount = 0;
    }
}
