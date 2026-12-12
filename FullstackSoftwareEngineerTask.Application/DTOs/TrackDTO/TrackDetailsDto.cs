namespace FullstackSoftwareEngineerTask.Application.DTOs.TrackDTO;

public class TrackDetailsDto : TrackDto
{
    public List<TrackDistributionDto> Distributions { get; set; } = [];
}
