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

    public async Task<GeneralResponse<TrackDetailsDto>> GetById(Guid id)
    {
        var track = await unit.Track.GetByIdWithArtistAsync(id);
        if (track is null)
            return new GeneralResponse<TrackDetailsDto>(messages[GeneralMessages.TrackNotFound], HttpStatusCode.NotFound);

        var details = mapper.Map<TrackDetailsDto>(track);
        var distributions = await unit.TrackDistribution.GetByTrackIdAsync(id);
        details.Distributions = mapper.Map<List<TrackDistributionDto>>(distributions);
        return new GeneralResponse<TrackDetailsDto>(details, messages[GeneralMessages.TrackDetailsRetrieved]);
    }

    public async Task<GeneralResponse<TrackFullDetailsDto>> GetFullDetails(Guid id)
    {
        var track = await unit.Track.GetFullDetailsByIdAsync(id);
        if (track is null)
            return new GeneralResponse<TrackFullDetailsDto>(messages[GeneralMessages.TrackNotFound], HttpStatusCode.NotFound);

        var details = mapper.Map<TrackFullDetailsDto>(track);
        if (track.Artist is not null)
            details.Artists = [mapper.Map<FullstackSoftwareEngineerTask.Application.DTOs.Artist.ArtistDto>(track.Artist)];
        var distributions = await unit.TrackDistribution.GetByTrackIdAsync(id);
        details.Dsps = mapper.Map<List<TrackDspInfoDto>>(distributions);
        return new GeneralResponse<TrackFullDetailsDto>(details, messages[GeneralMessages.TrackDetailsRetrieved]);
    }

    public async Task<GeneralResponse<List<TrackDistributionDto>>> Distribute(Guid trackId, DistributeTrackInput input, Guid? userId)
    {
        if (input is null || !Validator.TryValidateObject(input, new ValidationContext(input), [], true) ||
            input.DspIds.Distinct().Count() != input.DspIds.Count)
            return new GeneralResponse<List<TrackDistributionDto>>(messages[GeneralMessages.TrackDistributionInputInvalid], HttpStatusCode.BadRequest);

        var track = await unit.Track.GetByIdAsync(trackId);
        if (track is null)
            return new GeneralResponse<List<TrackDistributionDto>>(messages[GeneralMessages.TrackNotFound], HttpStatusCode.NotFound);

        var dsps = await unit.Dsp.GetByIdsAsync(input.DspIds);
        if (dsps.Count != input.DspIds.Count)
            return new GeneralResponse<List<TrackDistributionDto>>(messages[GeneralMessages.TrackDistributionInvalidDsps], HttpStatusCode.BadRequest);

        foreach (var dspId in input.DspIds)
        {
            if (await unit.TrackDistribution.ExistsAsync(trackId, dspId))
                return new GeneralResponse<List<TrackDistributionDto>>(messages[GeneralMessages.TrackAlreadyDistributed], HttpStatusCode.Conflict);
        }

        var submittedAt = DateTime.UtcNow;
        var distributions = dsps.Select(dsp => new TrackDistribution
        {
            Id = Guid.NewGuid(),
            TrackId = trackId,
            DspId = dsp.Id,
            SubmittedAt = submittedAt,
            Status = DistributionStatus.Pending,
            CreatedBy = userId,
            CreatedAtUtc = submittedAt
        }).ToList();

        if (track.Status == TrackStatus.Draft)
            track.Status = TrackStatus.Submitted;
        unit.Track.Update(track);
        foreach (var distribution in distributions)
            await unit.TrackDistribution.AddAsync(distribution);
        await unit.SaveAsync();

        var result = mapper.Map<List<TrackDistributionDto>>(distributions);
        foreach (var distributionDto in result)
            distributionDto.DspName = dsps.Single(dsp => dsp.Id == distributionDto.DspId).Name;
        return new GeneralResponse<List<TrackDistributionDto>>(result, messages[GeneralMessages.TrackDistributionSubmitted], result.Count);
    }

    public async Task<GeneralResponse<Guid>> UpdateStatus(Guid trackId, UpdateTrackStatusInput input, Guid? userId)
    {
        if (input is null || !Enum.IsDefined(input.Status))
            return new GeneralResponse<Guid>(messages[GeneralMessages.TrackInputInvalid], HttpStatusCode.BadRequest);

        var track = await unit.Track.GetByIdAsync(trackId);
        if (track is null)
            return new GeneralResponse<Guid>(messages[GeneralMessages.TrackNotFound], HttpStatusCode.NotFound);

        track.Status = input.Status;
        unit.Track.Update(track);
        await unit.SaveAsync();
        return new GeneralResponse<Guid>(track.Id, messages[GeneralMessages.TrackStatusUpdated]);
    }

    private GeneralResponse<Guid> InvalidInput() =>
        new(messages[GeneralMessages.TrackInputInvalid], HttpStatusCode.BadRequest);
}
