using FullstackSoftwareEngineerTask.Application.Communications;
using FullstackSoftwareEngineerTask.Application.DTOs.TrackDTO;
using FullstackSoftwareEngineerTask.Domain.Helpers.CommonEnums;

namespace FullstackSoftwareEngineerTask.Application.IService;

public interface ITrackService
{
    Task<GeneralResponse<Guid>> Add(TrackInput input, Guid? userId);
    Task<GeneralResponse<List<TrackDto>>> GetAll(Guid? artistId = null, string? genre = null, TrackStatus? status = null);
}
