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
    public async Task<GeneralResponse<List<DspDto>>> GetAll()
    {
        var dsps = await unit.Dsp.GetAllAsync();
        var dtos = mapper.Map<List<DspDto>>(dsps.OrderBy(dsp => dsp.Name));
        return new GeneralResponse<List<DspDto>>(dtos, messages[GeneralMessages.DspListRetrieved], dtos.Count);
    }
}
