using FullstackSoftwareEngineerTask.API.Extensions;
using FullstackSoftwareEngineerTask.Application.Communications;
using FullstackSoftwareEngineerTask.Application.DTOs.TrackDTO;
using FullstackSoftwareEngineerTask.Application.IService;
using FullstackSoftwareEngineerTask.Domain.Helpers.CommonEnums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FullstackSoftwareEngineerTask.API.Controllers;

public class TracksController(ITrackService trackService) : BaseApiController
{
    [HttpPost]
    public async Task<ActionResult<GeneralResponse<Guid>>> Create([FromBody] TrackInput input)
    {
        Guid? userId = Guid.TryParse(User.GetUserId(), out var parsedUserId) ? parsedUserId : null;
        return Result(await trackService.Add(input, userId));
    }

    [AllowAnonymous, HttpGet]
    public async Task<ActionResult<GeneralResponse<List<TrackDto>>>> GetAll(
        [FromQuery] Guid? artistId,
        [FromQuery] string? genre,
        [FromQuery] TrackStatus? status) =>
        Result(await trackService.GetAll(artistId, genre, status));
}
