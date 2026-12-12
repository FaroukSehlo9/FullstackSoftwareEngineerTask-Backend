using AutoMapper;
using FullstackSoftwareEngineerTask.Application.DTOs.TrackDTO;
using FullstackSoftwareEngineerTask.Domain.Entities;

namespace FullstackSoftwareEngineerTask.Application.Mapping;

public class TrackProfile : Profile
{
    public TrackProfile()
    {
        CreateMap<TrackInput, Track>()
            .ForMember(track => track.Id, options => options.Ignore())
            .ForMember(track => track.Artist, options => options.Ignore())
            .ForMember(track => track.CreatedBy, options => options.Ignore())
            .ForMember(track => track.CreatedAtUtc, options => options.Ignore());
        CreateMap<Track, TrackDto>();
    }
}
