using System.Net;
using System.Text.Json;
namespace FullstackSoftwareEngineerTask.API.Middleware;
public class ErrorHandlerMiddleware(RequestDelegate next, ILogger<ErrorHandlerMiddleware> logger)
{
    public async Task Invoke(HttpContext context)
    {
        try { await next(context); }
        catch (Exception exception)
        {
            try
            {
                logger.LogError(exception, "Unhandled request error {TraceId} at {Path}.", context.TraceIdentifier, context.Request.Path);
            }
            catch
            {
                // Logging must not prevent the error response from being written.
            }
            if (context.Response.HasStarted) throw;
            context.Response.Clear();
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(new { message = "An unexpected server error occurred.", traceId = context.TraceIdentifier }));
        }
    }
}
