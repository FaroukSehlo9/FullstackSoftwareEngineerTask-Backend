using Microsoft.AspNetCore.Mvc.Filters;
namespace FullstackSoftwareEngineerTask.API.ActionFilter;
public sealed class BaseActionFilter : IAsyncActionFilter
{
    public Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next) => next();
}
