namespace FullstackSoftwareEngineerTask.Domain.Entities.Base;

public interface IAuditable
{
    Guid Id { get; set; }
    Guid? CreatedBy { get; set; }
    DateTime CreatedAtUtc { get; set; }
}
