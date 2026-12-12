using AutoMapper;
using FullstackSoftwareEngineerTask.Application.DTOs.Artist;
using FullstackSoftwareEngineerTask.Domain.Entities;

namespace FullstackSoftwareEngineerTask.Application.Mapping;

public class ArtistProfile : Profile
{
    public ArtistProfile()
    {
        CreateMap<ArtistInput, Artist>()
            .ForMember(destination => destination.Id, options => options.Ignore())
            .ForMember(destination => destination.CreatedAtUtc, options => options.Ignore());
        CreateMap<Artist, ArtistDto>();
    }
}
