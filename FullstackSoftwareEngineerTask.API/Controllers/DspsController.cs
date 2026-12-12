using FullstackSoftwareEngineerTask.Application.Communications;
using FullstackSoftwareEngineerTask.Application.DTOs.DspDTO;
using FullstackSoftwareEngineerTask.Application.IService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FullstackSoftwareEngineerTask.API.Controllers;

public class DspsController(IDspService dspService) : BaseApiController
{
    [AllowAnonymous, HttpGet]
    public async Task<ActionResult<GeneralResponse<List<DspDto>>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20) =>
        Result(await dspService.GetAll(page, pageSize));
}
