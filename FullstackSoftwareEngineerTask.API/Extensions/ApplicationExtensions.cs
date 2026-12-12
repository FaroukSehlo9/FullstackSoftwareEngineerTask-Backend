using FullstackSoftwareEngineerTask.Application.IService;
using FullstackSoftwareEngineerTask.Application.Service;
using FullstackSoftwareEngineerTask.Application.Mapping;
using FullstackSoftwareEngineerTask.API.ActionFilter;
namespace FullstackSoftwareEngineerTask.API.Extensions;
public static class ApplicationExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<GeneralResponseFilter>();
        services.AddScoped<IArtistService, ArtistService>();
        services.AddScoped<ITrackService, TrackService>();
        services.AddScoped<IDspService, DspService>();
        services.AddAutoMapper(_ => { }, typeof(TrackProfile).Assembly);
        return services;
    }
}
