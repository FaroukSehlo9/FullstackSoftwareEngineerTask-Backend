using FullstackSoftwareEngineerTask.Application.Communications;
using FullstackSoftwareEngineerTask.Application.DTOs.Artist;

namespace FullstackSoftwareEngineerTask.Application.IService;

public interface IArtistService
{
    Task<GeneralResponse<List<ArtistDto>>> GetAll(int page = 1, int pageSize = 20);
    Task<GeneralResponse<Guid>> Add(ArtistInput input, Guid? userId);
    Task<GeneralResponse<ArtistDto>> GetById(Guid id);
}
