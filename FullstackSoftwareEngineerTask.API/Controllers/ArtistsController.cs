using FullstackSoftwareEngineerTask.Application.DTOs.Artist;
using FullstackSoftwareEngineerTask.Application.IService;
using FullstackSoftwareEngineerTask.Application.Communications;
using FullstackSoftwareEngineerTask.API.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FullstackSoftwareEngineerTask.API.Controllers;

public class ArtistsController(IArtistService artistService) : BaseApiController
{
    [HttpPost]
    public async Task<ActionResult<GeneralResponse<Guid>>> Create([FromBody] ArtistInput input)
    {
        Guid? userId = Guid.TryParse(User.GetUserId(), out var parsedUserId) ? parsedUserId : null;
        return Result(await artistService.Add(input, userId));
    }

    [AllowAnonymous, HttpGet]
    public async Task<ActionResult<GeneralResponse<List<ArtistDto>>>> GetAll() =>
        Result(await artistService.GetAll());
}
