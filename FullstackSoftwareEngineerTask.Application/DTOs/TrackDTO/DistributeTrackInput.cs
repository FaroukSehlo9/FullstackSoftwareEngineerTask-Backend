using System.ComponentModel.DataAnnotations;

namespace FullstackSoftwareEngineerTask.Application.DTOs.TrackDTO;

public class DistributeTrackInput
{
    [Required, MinLength(1)]
    public List<Guid> DspIds { get; set; } = [];
}
