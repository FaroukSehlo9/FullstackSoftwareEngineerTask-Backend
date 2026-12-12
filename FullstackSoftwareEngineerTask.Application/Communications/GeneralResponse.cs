using System.Net;

namespace FullstackSoftwareEngineerTask.Application.Communications;

public sealed class GeneralResponse<T>
{
    public bool Success { get; init; }
    public string Message { get; init; } = string.Empty;
    public HttpStatusCode Status { get; init; } = HttpStatusCode.OK;
    public T? Resource { get; init; }
    public int ResourceCount { get; init; }

    public GeneralResponse(T? resource, string message = "", int resourceCount = 0)
    {
        Success = true;
        Resource = resource;
        Message = message;
        ResourceCount = resourceCount;
    }

    public GeneralResponse(string message, HttpStatusCode status)
    {
        Success = false;
        Message = message;
        Status = status;
    }
}
