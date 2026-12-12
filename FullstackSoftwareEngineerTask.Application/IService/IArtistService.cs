using FullstackSoftwareEngineerTask.Application.Communications;
using FullstackSoftwareEngineerTask.Application.DTOs.Artist;

namespace FullstackSoftwareEngineerTask.Application.IService;

public interface IArtistService
{
    Task<GeneralResponse<List<ArtistDto>>> GetAll();
    Task<GeneralResponse<Guid>> Add(ArtistInput input, Guid? userId);
}
