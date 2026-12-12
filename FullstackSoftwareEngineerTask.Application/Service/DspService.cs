using AutoMapper;
using FullstackSoftwareEngineerTask.Application.Communications;
using FullstackSoftwareEngineerTask.Application.Common.SharedResources;
using FullstackSoftwareEngineerTask.Application.DTOs.DspDTO;
using FullstackSoftwareEngineerTask.Application.IService;
using FullstackSoftwareEngineerTask.Domain.IRepositories;
using Microsoft.Extensions.Localization;

namespace FullstackSoftwareEngineerTask.Application.Service;

public class DspService(IUnitOfWork unit, IMapper mapper, IStringLocalizer<GeneralMessages> messages) : IDspService
{
    public async Task<GeneralResponse<List<DspDto>>> GetAll(int page = 1, int pageSize = 20)
    {
        if (page < 1 || pageSize is < 1 or > 100)
            return new GeneralResponse<List<DspDto>>(messages[GeneralMessages.InvalidPagination], System.Net.HttpStatusCode.BadRequest);
        var (dsps, totalCount) = await unit.Dsp.GetPageAsync(page, pageSize);
        var dtos = mapper.Map<List<DspDto>>(dsps);
        var pagination = new PaginationMetadata { Page = page, PageSize = pageSize, TotalCount = totalCount, TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize) };
        return new GeneralResponse<List<DspDto>>(dtos, messages[GeneralMessages.DspListRetrieved], dtos.Count, pagination: pagination);
    }
}
