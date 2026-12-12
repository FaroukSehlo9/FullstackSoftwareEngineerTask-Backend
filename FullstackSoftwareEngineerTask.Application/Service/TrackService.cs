using System.ComponentModel.DataAnnotations;
using System.Net;
using AutoMapper;
using FullstackSoftwareEngineerTask.Application.Communications;
using FullstackSoftwareEngineerTask.Application.Common.SharedResources;
using FullstackSoftwareEngineerTask.Application.DTOs.TrackDTO;
using FullstackSoftwareEngineerTask.Application.IService;
using FullstackSoftwareEngineerTask.Domain.Entities;
using FullstackSoftwareEngineerTask.Domain.IRepositories;
using FullstackSoftwareEngineerTask.Domain.Helpers.CommonEnums;
using Microsoft.Extensions.Localization;

namespace FullstackSoftwareEngineerTask.Application.Service;

public class TrackService(IUnitOfWork unit, IStringLocalizer<GeneralMessages> messages, IMapper mapper) : ITrackService
{
    public async Task<GeneralResponse<Guid>> Add(TrackInput input, Guid? userId)
    {
        if (input is null)
            return InvalidInput();

        var cleanedInput = new TrackInput
        {
            Title = input.Title?.Trim() ?? string.Empty,
            ArtistId = input.ArtistId,
            Isrc = input.Isrc?.Trim().ToUpperInvariant() ?? string.Empty,
            ReleaseDate = input.ReleaseDate,
            Genre = input.Genre?.Trim() ?? string.Empty,
            Status = input.Status
        };
        if (!Validator.TryValidateObject(cleanedInput, new ValidationContext(cleanedInput), [], true) ||
            !Enum.IsDefined(cleanedInput.Status))
            return InvalidInput();

        if (await unit.Artist.GetByIdAsync(cleanedInput.ArtistId) is null)
            return new GeneralResponse<Guid>(messages[GeneralMessages.TrackArtistNotFound], HttpStatusCode.NotFound);

        if (await unit.Track.IsrcExistsAsync(cleanedInput.Isrc))
            return new GeneralResponse<Guid>(messages[GeneralMessages.TrackIsrcAlreadyExists], HttpStatusCode.Conflict);

        var track = mapper.Map<Track>(cleanedInput);
        track.Id = Guid.NewGuid();
        track.Isrc = cleanedInput.Isrc;
        track.CreatedBy = userId;
        track.CreatedAtUtc = DateTime.UtcNow;
        await unit.Track.AddAsync(track);
        await unit.SaveAsync();
        return new GeneralResponse<Guid>(track.Id, messages[GeneralMessages.TrackCreated]);
    }

    public async Task<GeneralResponse<List<TrackDto>>> GetAll(Guid? artistId = null, string? genre = null, TrackStatus? status = null)
    {
        var tracks = await unit.Track.GetAllAsync(artistId, genre, status);
        var dtos = mapper.Map<List<TrackDto>>(tracks);
        return new GeneralResponse<List<TrackDto>>(dtos, messages[GeneralMessages.TrackListRetrieved], dtos.Count);
    }

    private GeneralResponse<Guid> InvalidInput() =>
        new(messages[GeneralMessages.TrackInputInvalid], HttpStatusCode.BadRequest);
}
