using System.ComponentModel.DataAnnotations;
using FullstackSoftwareEngineerTask.Domain.Entities.Base;

namespace FullstackSoftwareEngineerTask.Domain.Entities;

public class Dsp : Auditable
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;
}
