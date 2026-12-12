using FullstackSoftwareEngineerTask.Application.Communications;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
namespace FullstackSoftwareEngineerTask.API.ActionFilter;
public sealed class GeneralResponseFilter : IAsyncResultFilter
{
    public Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        if (context.Result is ObjectResult { Value: not null } result && result.Value.GetType().IsGenericType &&
            result.Value.GetType().GetGenericTypeDefinition() == typeof(GeneralResponse<>))
        {
            var status = result.Value.GetType().GetProperty(nameof(GeneralResponse<object>.Status))?.GetValue(result.Value);
            if (status is System.Net.HttpStatusCode statusCode) result.StatusCode = (int)statusCode;
        }
        return next();
    }
}
