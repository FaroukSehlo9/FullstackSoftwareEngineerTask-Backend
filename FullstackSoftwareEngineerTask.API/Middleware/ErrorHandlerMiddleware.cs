using System.Net;
using FullstackSoftwareEngineerTask.Application.Communications;
using FullstackSoftwareEngineerTask.Application.Common.SharedResources;
using Microsoft.Extensions.Localization;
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
            context.Response.ContentType = "application/json; charset=utf-8";
            var messages = context.RequestServices.GetRequiredService<IStringLocalizer<GeneralMessages>>();
            await context.Response.WriteAsJsonAsync(
                new GeneralResponse<object>(messages[GeneralMessages.UnexpectedError], HttpStatusCode.InternalServerError));
        }
    }
}
