using System.ComponentModel.DataAnnotations;
using FullstackSoftwareEngineerTask.Domain.Entities.Base;
using FullstackSoftwareEngineerTask.Domain.Helpers.CommonEnums;

namespace FullstackSoftwareEngineerTask.Domain.Entities;

public class TrackDistribution : Auditable
{
    public Guid TrackId { get; set; }
    public Track? Track { get; set; }
    public Guid DspId { get; set; }
    public Dsp? Dsp { get; set; }
    public DateTime SubmittedAt { get; set; }
    public DistributionStatus Status { get; set; } = DistributionStatus.Pending;
}
