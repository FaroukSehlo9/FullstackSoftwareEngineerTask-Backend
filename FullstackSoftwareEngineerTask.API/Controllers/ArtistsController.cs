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
        var response = await artistService.Add(input, userId);
        return response.Success ? CreatedAtAction(nameof(GetById), new { id = response.Resource }, response) : Result(response);
    }

    [AllowAnonymous, HttpGet]
    public async Task<ActionResult<GeneralResponse<List<ArtistDto>>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20) =>
        Result(await artistService.GetAll(page, pageSize));

    [AllowAnonymous, HttpGet("{id:guid}")]
    public async Task<ActionResult<GeneralResponse<ArtistDto>>> GetById(Guid id) => Result(await artistService.GetById(id));
}
