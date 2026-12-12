namespace FullstackSoftwareEngineerTask.Domain.Entities.Base;

public interface IAuditable
{
    Guid Id { get; set; }
    DateTime CreatedAtUtc { get; set; }
    DateTime? UpdatedAtUtc { get; set; }
}
