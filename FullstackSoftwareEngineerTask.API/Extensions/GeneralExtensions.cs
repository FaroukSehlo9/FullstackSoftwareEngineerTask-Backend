using System.Security.Claims;
namespace FullstackSoftwareEngineerTask.API.Extensions;
public static class GeneralExtensions
{
    public static string? GetUserId(this ClaimsPrincipal principal) => principal.FindFirstValue(ClaimTypes.NameIdentifier) ?? principal.FindFirstValue("sub");
}
