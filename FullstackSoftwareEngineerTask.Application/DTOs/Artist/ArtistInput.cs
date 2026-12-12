using System.ComponentModel.DataAnnotations;

namespace FullstackSoftwareEngineerTask.Application.DTOs.Artist;

public class ArtistInput
{
    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(320)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Country { get; set; } = string.Empty;
}
