using FullstackSoftwareEngineerTask.Domain.Helpers.CommonEnums;

namespace FullstackSoftwareEngineerTask.Application.DTOs.TrackDTO;

public class TrackDspInfoDto
{
    public Guid DspId { get; set; }
    public string DspName { get; set; } = string.Empty;
    public Guid DistributionId { get; set; }
    public DistributionStatus Status { get; set; }
    public DateTime SubmittedAt { get; set; }
}
