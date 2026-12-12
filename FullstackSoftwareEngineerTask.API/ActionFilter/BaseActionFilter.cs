using Microsoft.AspNetCore.Mvc.Filters;
namespace FullstackSoftwareEngineerTask.API.ActionFilter;
public class BaseActionFilter : IAsyncActionFilter
{
    public Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next) => next();
}
