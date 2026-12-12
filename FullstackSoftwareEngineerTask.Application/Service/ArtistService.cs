using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Mail;
using FullstackSoftwareEngineerTask.Application.Communications;
using FullstackSoftwareEngineerTask.Application.Common.SharedResources;
using FullstackSoftwareEngineerTask.Application.DTOs.Artist;
using FullstackSoftwareEngineerTask.Application.IService;
using FullstackSoftwareEngineerTask.Domain.Entities;
using FullstackSoftwareEngineerTask.Domain.IRepositories;

namespace FullstackSoftwareEngineerTask.Application.Service;

public class ArtistService(IUnitOfWork unit, Microsoft.Extensions.Localization.IStringLocalizer<GeneralMessages> messages) : IArtistService
{
    public async Task<GeneralResponse<List<ArtistDto>>> GetAll()
    {
        var artists = await unit.Artist.GetAllAsync();
        artists = artists.OrderBy(artist => artist.Name).ToList();
        var artistDtos = artists.Select(artist => new ArtistDto
        {
            Id = artist.Id,
            Name = artist.Name,
            Email = artist.Email,
            Country = artist.Country
        }).ToList();
        var response = new GeneralResponse<List<ArtistDto>>(
            artistDtos, messages[nameof(GeneralMessages.ArtistListRetrieved)], artistDtos.Count);
        return response;
    }

    public async Task<GeneralResponse<Guid>> Add(ArtistInput input, Guid? userId)
    {
        if (input is null)
            return new GeneralResponse<Guid>(messages[nameof(GeneralMessages.ArtistInputInvalid)], HttpStatusCode.BadRequest);

        var cleanedInput = new ArtistInput
        {
            Name = input.Name?.Trim() ?? string.Empty,
            Email = input.Email?.Trim() ?? string.Empty,
            Country = input.Country?.Trim() ?? string.Empty
        };
        if (!Validator.TryValidateObject(cleanedInput, new ValidationContext(cleanedInput), [], validateAllProperties: true))
            return new GeneralResponse<Guid>(messages[nameof(GeneralMessages.ArtistInputInvalid)], HttpStatusCode.BadRequest);

        var email = cleanedInput.Email;
        if (!MailAddress.TryCreate(email, out var address) ||
            !string.Equals(address.Address, email, StringComparison.OrdinalIgnoreCase))
            return new GeneralResponse<Guid>(messages[nameof(GeneralMessages.ArtistInputInvalid)], HttpStatusCode.BadRequest);

        if (await unit.Artist.EmailExistsAsync(email))
            return new GeneralResponse<Guid>(messages[nameof(GeneralMessages.ArtistEmailAlreadyExists)], HttpStatusCode.Conflict);

        var artist = new Artist
        {
            Id = Guid.NewGuid(),
            Name = cleanedInput.Name,
            Email = email,
            Country = cleanedInput.Country,
            CreatedBy = userId,
            CreatedAtUtc = DateTime.UtcNow
        };
        await unit.Artist.AddAsync(artist);
        await unit.SaveAsync();

        return new GeneralResponse<Guid>(artist.Id, messages[nameof(GeneralMessages.ArtistCreated)]);
    }
}
