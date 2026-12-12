using FullstackSoftwareEngineerTask.Domain.Entities.Base;
using System.ComponentModel.DataAnnotations;

namespace FullstackSoftwareEngineerTask.Domain.Entities;

public  class Artist : Auditable
{
    [Required]

    public string Name { get; set; } = string.Empty;
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required]

    public string Country { get; set; } = string.Empty;
}
