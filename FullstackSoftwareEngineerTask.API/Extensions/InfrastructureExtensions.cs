using Microsoft.EntityFrameworkCore;
using FullstackSoftwareEngineerTask.Domain.IRepositories;
using FullstackSoftwareEngineerTask.Infrastructure.Persistence;
using FullstackSoftwareEngineerTask.Infrastructure.Repositories;
using FullstackSoftwareEngineerTask.Infrastructure.Seeding;
namespace FullstackSoftwareEngineerTask.API.Extensions;
public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<DBContext>(options => options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
        services.AddScoped<IArtistRepository, ArtistRepository>();
        services.AddScoped<ITrackRepository, TrackRepository>();
        services.AddScoped<IDspRepository, DspRepository>();
        services.AddScoped<ITrackDistributionRepository, TrackDistributionRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<DatabaseSeeder>();
        return services;
    }
}
