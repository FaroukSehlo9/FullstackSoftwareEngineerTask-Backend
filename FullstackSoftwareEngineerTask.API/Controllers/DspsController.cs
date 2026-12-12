using FullstackSoftwareEngineerTask.Application.Communications;
using FullstackSoftwareEngineerTask.Application.DTOs.DspDTO;
using FullstackSoftwareEngineerTask.Application.IService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FullstackSoftwareEngineerTask.API.Controllers;

public class DspsController(IDspService dspService) : BaseApiController
{
    [AllowAnonymous, HttpGet]
    public async Task<ActionResult<GeneralResponse<List<DspDto>>>> GetAll() =>
        Result(await dspService.GetAll());
}
