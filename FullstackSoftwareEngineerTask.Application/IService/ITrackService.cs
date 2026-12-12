using FullstackSoftwareEngineerTask.Application.Communications;
using FullstackSoftwareEngineerTask.Application.DTOs.TrackDTO;
using FullstackSoftwareEngineerTask.Domain.Helpers.CommonEnums;

namespace FullstackSoftwareEngineerTask.Application.IService;

public interface ITrackService
{
    Task<GeneralResponse<Guid>> Add(TrackInput input, Guid? userId);
    Task<GeneralResponse<List<TrackDto>>> GetAll(Guid? artistId = null, string? genre = null, TrackStatus? status = null, int page = 1, int pageSize = 20);
    Task<GeneralResponse<TrackDetailsDto>> GetById(Guid id);
    Task<GeneralResponse<TrackFullDetailsDto>> GetFullDetails(Guid id);
    Task<GeneralResponse<List<TrackDistributionDto>>> Distribute(Guid trackId, DistributeTrackInput input, Guid? userId);
    Task<GeneralResponse<Guid>> UpdateStatus(Guid trackId, UpdateTrackStatusInput input, Guid? userId);
}
