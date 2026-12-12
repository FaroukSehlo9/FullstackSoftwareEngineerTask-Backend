using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using FullstackSoftwareEngineerTask.Domain.Helpers.CommonEnums;

namespace FullstackSoftwareEngineerTask.Application.DTOs.TrackDTO;

public class TrackInput
{
    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public Guid? ArtistId { get; set; }

    [Required, StringLength(12, MinimumLength = 12), RegularExpression("^[A-Za-z]{2}[A-Za-z0-9]{3}[0-9]{7}$", ErrorMessage = "ISRC must be 12 characters (2-letter country, 3-character registrant, 2-digit year, 5-digit designation); hyphens are not allowed.")]
    [Description("12-character ISRC: 2-letter country, 3-character registrant, 2-digit year, and 5-digit designation. Hyphens are not allowed.")]
    public string Isrc { get; set; } = string.Empty;

    [Required]
    public DateOnly? ReleaseDate { get; set; }

    [Required, StringLength(100)]
    public string Genre { get; set; } = string.Empty;

    public TrackStatus Status { get; set; } = TrackStatus.Draft;
}
