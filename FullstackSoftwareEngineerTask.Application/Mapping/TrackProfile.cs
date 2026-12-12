using AutoMapper;
using FullstackSoftwareEngineerTask.Domain.Entities;
using FullstackSoftwareEngineerTask.Application.DTOs.TrackDTO;
using FullstackSoftwareEngineerTask.Application.DTOs.DspDTO;
using FullstackSoftwareEngineerTask.Application.DTOs.Artist;

namespace FullstackSoftwareEngineerTask.Application.Mapping;

public class TrackProfile : Profile
{
    public TrackProfile()
    {
        CreateMap<TrackInput, Track>()
            .ForMember(track => track.ArtistId, options => options.MapFrom(input => input.ArtistId!.Value))
            .ForMember(track => track.ReleaseDate, options => options.MapFrom(input => input.ReleaseDate!.Value))
            .ForMember(track => track.Id, options => options.Ignore())
            .ForMember(track => track.Artist, options => options.Ignore())
            .ForMember(track => track.CreatedBy, options => options.Ignore())
            .ForMember(track => track.CreatedAtUtc, options => options.Ignore());
        CreateMap<Track, TrackDto>()
            .ForMember(dto => dto.ArtistName, options => options.MapFrom(track => track.Artist!.Name));
        CreateMap<Track, TrackDetailsDto>()
            .ForMember(details => details.ArtistName, options => options.MapFrom(track => track.Artist!.Name))
            .ForMember(details => details.Distributions, options => options.Ignore());
        CreateMap<TrackDistribution, TrackDistributionDto>()
            .ForMember(dto => dto.SubmittedAt, options => options.MapFrom(distribution => DateTime.SpecifyKind(distribution.SubmittedAt, DateTimeKind.Utc)))
            .ForMember(dto => dto.DspName, options => options.MapFrom(distribution => distribution.Dsp!.Name));
        CreateMap<FullstackSoftwareEngineerTask.Domain.Entities.Dsp, DspDto>();
        CreateMap<Artist, ArtistDto>();
        CreateMap<Track, TrackFullDetailsDto>();
        CreateMap<TrackDistribution, TrackDspInfoDto>()
            .ForMember(dto => dto.DistributionId, options => options.MapFrom(distribution => distribution.Id))
            .ForMember(dto => dto.SubmittedAt, options => options.MapFrom(distribution => DateTime.SpecifyKind(distribution.SubmittedAt, DateTimeKind.Utc)))
            .ForMember(dto => dto.DspName, options => options.MapFrom(distribution => distribution.Dsp!.Name));
    }
}
