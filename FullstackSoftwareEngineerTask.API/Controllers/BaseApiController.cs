using FullstackSoftwareEngineerTask.API.ActionFilter;
using FullstackSoftwareEngineerTask.Application.Communications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace FullstackSoftwareEngineerTask.API.Controllers;
[ApiController, Route("api/[controller]"), Authorize, ServiceFilter(typeof(BaseActionFilter))]
public abstract class BaseApiController : ControllerBase
{
    protected ActionResult<GeneralResponse<T>> Result<T>(GeneralResponse<T> response) => StatusCode((int)response.Status, response);
}
