using System.ComponentModel.DataAnnotations;
using FullstackSoftwareEngineerTask.Domain.Entities.Base;
using FullstackSoftwareEngineerTask.Domain.Helpers.CommonEnums;

namespace FullstackSoftwareEngineerTask.Domain.Entities;

public class Track : Auditable
{
    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public Guid ArtistId { get; set; }
    public Artist? Artist { get; set; }

    [Required, StringLength(12)]
    public string Isrc { get; set; } = string.Empty;

    public DateOnly ReleaseDate { get; set; }

    [Required, StringLength(100)]
    public string Genre { get; set; } = string.Empty;

    public TrackStatus Status { get; set; } = TrackStatus.Draft;
}
