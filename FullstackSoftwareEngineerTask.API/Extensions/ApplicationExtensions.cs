using FullstackSoftwareEngineerTask.API.ActionFilter;
using FullstackSoftwareEngineerTask.Application.IService;
using FullstackSoftwareEngineerTask.Application.Service;
using FullstackSoftwareEngineerTask.Application.Mapping;
namespace FullstackSoftwareEngineerTask.API.Extensions;
public static class ApplicationExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<BaseActionFilter>();
        services.AddScoped<GeneralResponseFilter>();
        services.AddScoped(typeof(IGenericService<>), typeof(GenericService<>));
        services.AddScoped<IArtistService, ArtistService>();
        services.AddScoped<ITrackService, TrackService>();
        services.AddScoped<IDspService, DspService>();
        services.AddAutoMapper(_ => { }, typeof(TrackProfile).Assembly);
        return services;
    }
}
