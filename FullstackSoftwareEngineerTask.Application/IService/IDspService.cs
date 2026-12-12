using FullstackSoftwareEngineerTask.Application.Communications;
using FullstackSoftwareEngineerTask.Application.DTOs.DspDTO;

namespace FullstackSoftwareEngineerTask.Application.IService;

public interface IDspService
{
    Task<GeneralResponse<List<DspDto>>> GetAll(int page = 1, int pageSize = 20);
}
