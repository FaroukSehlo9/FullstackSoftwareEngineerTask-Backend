using System.ComponentModel.DataAnnotations;
using FullstackSoftwareEngineerTask.Domain.Helpers.CommonEnums;

namespace FullstackSoftwareEngineerTask.Application.DTOs.TrackDTO;

public class UpdateTrackStatusInput
{
    [Required, EnumDataType(typeof(TrackStatus))]
    public TrackStatus? Status { get; set; }
}
