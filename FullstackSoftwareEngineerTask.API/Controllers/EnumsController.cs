using System.Reflection;
using FullstackSoftwareEngineerTask.Application.Communications;
using FullstackSoftwareEngineerTask.Application.Common.SharedResources;
using FullstackSoftwareEngineerTask.Application.DTOs.EnumDTO;
using FullstackSoftwareEngineerTask.Domain.Helpers.CommonEnums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace FullstackSoftwareEngineerTask.API.Controllers;

[ApiController, Route("api/[controller]")]
[Tags("Enums")]
public class EnumsController(IStringLocalizer<GeneralMessages> messages) : ControllerBase
{
    private static readonly Assembly EnumAssembly = typeof(TrackStatus).Assembly;

    [AllowAnonymous, HttpGet]
    public ActionResult<GeneralResponse<List<EnumDto>>> GetAllEnums([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        if (page < 1 || pageSize is < 1 or > 100)
            return BadRequest(new GeneralResponse<List<EnumDto>>(messages[GeneralMessages.InvalidPagination], System.Net.HttpStatusCode.BadRequest));
        var enumTypes = EnumAssembly.GetTypes()
            .Where(type => type.IsEnum && type.Namespace == typeof(TrackStatus).Namespace)
            .OrderBy(type => type.Name)
            .ToList();
        var enums = enumTypes.Skip((page - 1) * pageSize).Take(pageSize).Select(BuildEnumDto).ToList();
        var pagination = new PaginationMetadata { Page = page, PageSize = pageSize, TotalCount = enumTypes.Count, TotalPages = (int)Math.Ceiling(enumTypes.Count / (double)pageSize) };
        return Ok(new GeneralResponse<List<EnumDto>>(enums, messages[GeneralMessages.EnumsRetrieved], enums.Count, pagination: pagination));
    }

    [AllowAnonymous, HttpGet("{enumName}", Name = "GetEnumByName")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public ActionResult<GeneralResponse<EnumDto>> GetEnumByName(string enumName) => GetEnumResponse(enumName);

    [AllowAnonymous, HttpGet("TrackStatus", Name = "GetTrackStatus")]
    public ActionResult<GeneralResponse<EnumDto>> GetTrackStatus() => GetEnumResponse(nameof(TrackStatus));

    [AllowAnonymous, HttpGet("DistributionStatus", Name = "GetDistributionStatus")]
    public ActionResult<GeneralResponse<EnumDto>> GetDistributionStatus() => GetEnumResponse(nameof(DistributionStatus));

    private ActionResult<GeneralResponse<EnumDto>> GetEnumResponse(string enumName)
    {
        var enumType = EnumAssembly.GetTypes().FirstOrDefault(type =>
            type.IsEnum && string.Equals(type.Name, enumName, StringComparison.OrdinalIgnoreCase));
        if (enumType is null)
            return NotFound(new GeneralResponse<EnumDto>(messages[GeneralMessages.EnumNotFound], System.Net.HttpStatusCode.NotFound));

        return Ok(new GeneralResponse<EnumDto>(BuildEnumDto(enumType), messages[GeneralMessages.EnumRetrieved]));
    }

    private static EnumDto BuildEnumDto(Type enumType) => new()
    {
        EnumName = enumType.Name,
        Values = Enum.GetValues(enumType).Cast<Enum>()
            .Select(value => new EnumValueDto
            {
                Name = value.ToString(),
                Value = Convert.ToInt32(value)
            })
            .ToList()
    };
}

